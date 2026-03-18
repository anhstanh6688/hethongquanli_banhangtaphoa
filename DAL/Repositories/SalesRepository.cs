using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;
using GroceryStore.DTO;

namespace GroceryStore.DAL.Repositories
{
    public class SalesRepository
    {
        public bool CreateSale(int userId, decimal totalAmount, decimal discount, decimal paidAmount, string paymentMethod, List<CartItem> cartItems, out string invoiceCode)
        {
            invoiceCode = "HD" + DateTime.Now.ToString("yyMMddHHmmss");
            decimal debtAmount = paidAmount < (totalAmount - discount) ? (totalAmount - discount) - paidAmount : 0;

            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert sales_invoices
                        string insertInvoice = @"
                            INSERT INTO sales_invoices (code, invoice_date, user_id, total_amount, discount, paid_amount, debt_amount, payment_method)
                            VALUES (@code, NOW(), @uId, @total, @disc, @paid, @debt, @method);
                            SELECT LAST_INSERT_ID();";

                        int invoiceId = 0;
                        using (var cmd = new MySqlCommand(insertInvoice, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@code", invoiceCode);
                            cmd.Parameters.AddWithValue("@uId", userId);
                            cmd.Parameters.AddWithValue("@total", totalAmount);
                            cmd.Parameters.AddWithValue("@disc", discount);
                            cmd.Parameters.AddWithValue("@paid", paidAmount);
                            cmd.Parameters.AddWithValue("@debt", debtAmount);
                            cmd.Parameters.AddWithValue("@method", paymentMethod);
                            invoiceId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert details & update stock & insert transactions
                        string insertDetail = "INSERT INTO sales_invoice_details (invoice_id, product_id, quantity, unit_price, discount, total_price) VALUES (@iId, @pId, @qty, @price, 0, @tPrice)";
                        string updateStock = "UPDATE products SET stock_quantity = stock_quantity - @qty WHERE id = @pId";
                        string insertTrans = @"
                            INSERT INTO inventory_transactions (product_id, transaction_type, reference_id, quantity_changed, remaining_quantity, created_by)
                            SELECT @pId, 'SALE', @iId, -@qty, stock_quantity, @uId FROM products WHERE id = @pId";

                        foreach (var item in cartItems)
                        {
                            // insert detail
                            using (var cmd = new MySqlCommand(insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@iId", invoiceId);
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.Price);
                                cmd.Parameters.AddWithValue("@tPrice", item.Total);
                                cmd.ExecuteNonQuery();
                            }

                            // insert inventory trans
                            using (var cmd = new MySqlCommand(insertTrans, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@iId", invoiceId);
                                cmd.Parameters.AddWithValue("@uId", userId);
                                cmd.ExecuteNonQuery();
                            }

                            // update stock
                            using (var cmd = new MySqlCommand(updateStock, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Lỗi khi lưu hóa đơn: " + ex.Message);
                    }
                }
            }
        }

        public List<SalesInvoice> SearchInvoices(DateTime fromDate, DateTime toDate, string keyword)
        {
            List<SalesInvoice> list = new List<SalesInvoice>();
            string query = @"
                SELECT i.*, u.full_name as user_name, c.name as customer_name 
                FROM sales_invoices i
                LEFT JOIN users u ON i.user_id = u.id
                LEFT JOIN customers c ON i.customer_id = c.id
                WHERE i.invoice_date BETWEEN @from AND @to
            ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (i.code LIKE @kw OR c.name LIKE @kw OR c.phone LIKE @kw)";
            }
            query += " ORDER BY i.invoice_date DESC";

            MySqlParameter[] parameters = new MySqlParameter[] {
                new MySqlParameter("@from", fromDate.Date),
                new MySqlParameter("@to", toDate.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SalesInvoice
                {
                    Id = Convert.ToInt32(row["id"]),
                    Code = row["code"].ToString(),
                    InvoiceDate = Convert.ToDateTime(row["invoice_date"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    CustomerId = row["customer_id"] != DBNull.Value ? Convert.ToInt32(row["customer_id"]) : (int?)null,
                    CustomerName = row["customer_name"].ToString(),
                    TotalAmount = Convert.ToDecimal(row["total_amount"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    PaidAmount = Convert.ToDecimal(row["paid_amount"]),
                    DebtAmount = Convert.ToDecimal(row["debt_amount"]),
                    PaymentMethod = row["payment_method"].ToString(),
                    Status = row["status"].ToString(),
                    Notes = row["notes"].ToString()
                });
            }
            return list;
        }

        public List<SalesInvoiceDetail> GetInvoiceDetails(int invoiceId)
        {
            List<SalesInvoiceDetail> list = new List<SalesInvoiceDetail>();
            string query = @"
                SELECT d.*, p.code as product_code, p.name as product_name, p.unit
                FROM sales_invoice_details d
                JOIN products p ON d.product_id = p.id
                WHERE d.invoice_id = @id
            ";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", invoiceId));
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SalesInvoiceDetail
                {
                    Id = Convert.ToInt32(row["id"]),
                    InvoiceId = Convert.ToInt32(row["invoice_id"]),
                    ProductId = Convert.ToInt32(row["product_id"]),
                    ProductCode = row["product_code"].ToString(),
                    ProductName = row["product_name"].ToString(),
                    Unit = row["unit"].ToString(),
                    Quantity = Convert.ToDecimal(row["quantity"]),
                    UnitPrice = Convert.ToDecimal(row["unit_price"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    TotalPrice = Convert.ToDecimal(row["total_price"])
                });
            }
            return list;
        }

        public bool CancelInvoice(int invoiceId, int currentUserId)
        {
            string checkQuery = "SELECT status, customer_id, debt_amount FROM sales_invoices WHERE id = @id";
            DataTable dt = DbHelper.ExecuteQuery(checkQuery, new MySqlParameter("@id", invoiceId));
            if (dt.Rows.Count == 0) throw new Exception("Không tìm thấy hóa đơn.");
            
            string status = dt.Rows[0]["status"].ToString();
            if (status == "CANCELLED") throw new Exception("Hóa đơn này đã bị hủy trước đó.");

            int? customerId = dt.Rows[0]["customer_id"] != DBNull.Value ? Convert.ToInt32(dt.Rows[0]["customer_id"]) : (int?)null;
            decimal debtAmount = Convert.ToDecimal(dt.Rows[0]["debt_amount"]);

            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Update status to CANCELLED
                        string updateInvoice = "UPDATE sales_invoices SET status = 'CANCELLED', notes = CONCAT(IFNULL(notes,''), '\nHủy bởi user ', @uid, ' lúc ', NOW()) WHERE id = @id";
                        using (var cmd = new MySqlCommand(updateInvoice, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", invoiceId);
                            cmd.Parameters.AddWithValue("@uid", currentUserId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Get details and return stock
                        List<SalesInvoiceDetail> details = GetInvoiceDetails(invoiceId); // using connection-less is fine if inside same process, but transaction is better. 
                        // To be safe inside transaction:
                        string getDetailsSql = "SELECT product_id, quantity FROM sales_invoice_details WHERE invoice_id = @id";
                        using (var cmdGet = new MySqlCommand(getDetailsSql, connection, transaction))
                        {
                            cmdGet.Parameters.AddWithValue("@id", invoiceId);
                            using (var reader = cmdGet.ExecuteReader())
                            {
                                List<Tuple<int, decimal>> items = new List<Tuple<int, decimal>>();
                                while (reader.Read())
                                    items.Add(new Tuple<int, decimal>(reader.GetInt32(0), reader.GetDecimal(1)));
                                
                                reader.Close();

                                string updateStock = "UPDATE products SET stock_quantity = stock_quantity + @qty WHERE id = @pId";
                                string insertTrans = @"
                                    INSERT INTO inventory_transactions (product_id, transaction_type, reference_id, quantity_changed, remaining_quantity, created_by)
                                    SELECT @pId, 'RETURN', @iId, @qty, stock_quantity, @uId FROM products WHERE id = @pId";

                                foreach (var item in items)
                                {
                                    using (var cmdStock = new MySqlCommand(updateStock, connection, transaction))
                                    {
                                        cmdStock.Parameters.AddWithValue("@pId", item.Item1);
                                        cmdStock.Parameters.AddWithValue("@qty", item.Item2);
                                        cmdStock.ExecuteNonQuery();
                                    }
                                    using (var cmdTrans = new MySqlCommand(insertTrans, connection, transaction))
                                    {
                                        cmdTrans.Parameters.AddWithValue("@pId", item.Item1);
                                        cmdTrans.Parameters.AddWithValue("@qty", item.Item2);
                                        cmdTrans.Parameters.AddWithValue("@iId", invoiceId);
                                        cmdTrans.Parameters.AddWithValue("@uId", currentUserId);
                                        cmdTrans.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // 3. Reverse customer debt if any
                        if (customerId.HasValue && debtAmount > 0)
                        {
                            // Reduce customer's total_debt
                            string updateDebt = "UPDATE customers SET total_debt = total_debt - @debt WHERE id = @cId";
                            using (var cmdUpdateDebt = new MySqlCommand(updateDebt, connection, transaction))
                            {
                                cmdUpdateDebt.Parameters.AddWithValue("@debt", debtAmount);
                                cmdUpdateDebt.Parameters.AddWithValue("@cId", customerId.Value);
                                cmdUpdateDebt.ExecuteNonQuery();
                            }
                            // Insert customer_debts log
                            string insertDebtLog = @"
                                INSERT INTO customer_debts (customer_id, reference_type, reference_id, date, amount_changed, remaining_debt, notes)
                                SELECT @cId, 'PAYMENT', @iId, NOW(), -@debt, total_debt, 'Hủy hóa đơn, hoàn lại nợ' FROM customers WHERE id = @cId";
                            using (var cmdLog = new MySqlCommand(insertDebtLog, connection, transaction))
                            {
                                cmdLog.Parameters.AddWithValue("@cId", customerId.Value);
                                cmdLog.Parameters.AddWithValue("@iId", invoiceId);
                                cmdLog.Parameters.AddWithValue("@debt", debtAmount);
                                cmdLog.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Lỗi khi hủy hóa đơn: " + ex.Message);
                    }
                }
            }
        }
    }

    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public string Unit { get; set; }
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total => Price * Quantity;
    }
}
