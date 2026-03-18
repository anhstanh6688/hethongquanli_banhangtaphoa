using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;
using GroceryStore.DTO;

namespace GroceryStore.DAL.Repositories
{
    public class PurchaseRepository
    {
        public bool CreatePurchase(int userId, int supplierId, decimal totalAmount, decimal paidAmount, List<PurchaseItem> items, string notes, out string orderCode)
        {
            orderCode = "PN" + DateTime.Now.ToString("yyMMddHHmmss");
            decimal debtAmount = paidAmount < totalAmount ? totalAmount - paidAmount : 0;

            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert purchase_orders
                        string insertOrder = @"
                            INSERT INTO purchase_orders (code, order_date, supplier_id, user_id, total_amount, paid_amount, debt_amount, notes)
                            VALUES (@code, NOW(), @sId, @uId, @total, @paid, @debt, @notes);
                            SELECT LAST_INSERT_ID();";

                        int orderId = 0;
                        using (var cmd = new MySqlCommand(insertOrder, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@code", orderCode);
                            cmd.Parameters.AddWithValue("@sId", supplierId);
                            cmd.Parameters.AddWithValue("@uId", userId);
                            cmd.Parameters.AddWithValue("@total", totalAmount);
                            cmd.Parameters.AddWithValue("@paid", paidAmount);
                            cmd.Parameters.AddWithValue("@debt", debtAmount);
                            cmd.Parameters.AddWithValue("@notes", notes);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert details, update stock & price
                        string insertDetail = "INSERT INTO purchase_order_details (purchase_order_id, product_id, quantity, import_price, total_price) VALUES (@oId, @pId, @qty, @price, @tPrice)";
                        string updateStock = "UPDATE products SET stock_quantity = stock_quantity + @qty, import_price = @price, updated_at = NOW() WHERE id = @pId";
                        string insertTrans = @"
                            INSERT INTO inventory_transactions (product_id, transaction_type, reference_id, quantity_changed, remaining_quantity, created_by)
                            SELECT @pId, 'IMPORT', @oId, @qty, stock_quantity, @uId FROM products WHERE id = @pId";

                        foreach (var item in items)
                        {
                            // insert detail
                            using (var cmd = new MySqlCommand(insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@oId", orderId);
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.ImportPrice);
                                cmd.Parameters.AddWithValue("@tPrice", item.Total);
                                cmd.ExecuteNonQuery();
                            }

                            // update stock and price
                            using (var cmd = new MySqlCommand(updateStock, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.ImportPrice);
                                cmd.ExecuteNonQuery();
                            }

                            // insert inventory trans
                            using (var cmd = new MySqlCommand(insertTrans, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@pId", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@oId", orderId);
                                cmd.Parameters.AddWithValue("@uId", userId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 3. Update supplier debt if any
                        if (debtAmount > 0)
                        {
                            string updateDebt = "UPDATE suppliers SET total_debt = total_debt + @debt WHERE id = @sId";
                            using (var cmd = new MySqlCommand(updateDebt, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@debt", debtAmount);
                                cmd.Parameters.AddWithValue("@sId", supplierId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Lỗi lưu phiếu nhập: " + ex.Message);
                    }
                }
            }
        }

        public List<PurchaseOrder> SearchOrders(DateTime fromDate, DateTime toDate, string keyword)
        {
            List<PurchaseOrder> list = new List<PurchaseOrder>();
            string query = @"
                SELECT p.*, s.name as supplier_name, u.full_name as user_name 
                FROM purchase_orders p
                JOIN suppliers s ON p.supplier_id = s.id
                JOIN users u ON p.user_id = u.id
                WHERE p.order_date BETWEEN @from AND @to
            ";

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.code LIKE @kw OR s.name LIKE @kw OR s.phone LIKE @kw)";
            }
            query += " ORDER BY p.order_date DESC";

            MySqlParameter[] parameters = new MySqlParameter[] {
                new MySqlParameter("@from", fromDate.Date),
                new MySqlParameter("@to", toDate.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new PurchaseOrder
                {
                    Id = Convert.ToInt32(row["id"]),
                    Code = row["code"].ToString(),
                    OrderDate = Convert.ToDateTime(row["order_date"]),
                    SupplierId = Convert.ToInt32(row["supplier_id"]),
                    SupplierName = row["supplier_name"].ToString(),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    TotalAmount = Convert.ToDecimal(row["total_amount"]),
                    Discount = Convert.ToDecimal(row["discount"]),
                    PaidAmount = Convert.ToDecimal(row["paid_amount"]),
                    DebtAmount = Convert.ToDecimal(row["debt_amount"]),
                    Notes = row["notes"].ToString(),
                    Status = row["status"].ToString()
                });
            }
            return list;
        }

        public List<PurchaseOrderDetail> GetOrderDetails(int orderId)
        {
            List<PurchaseOrderDetail> list = new List<PurchaseOrderDetail>();
            string query = @"
                SELECT d.*, p.code as product_code, p.name as product_name, p.unit
                FROM purchase_order_details d
                JOIN products p ON d.product_id = p.id
                WHERE d.purchase_order_id = @id
            ";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", orderId));
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new PurchaseOrderDetail
                {
                    Id = Convert.ToInt32(row["id"]),
                    PurchaseOrderId = Convert.ToInt32(row["purchase_order_id"]),
                    ProductId = Convert.ToInt32(row["product_id"]),
                    ProductCode = row["product_code"].ToString(),
                    ProductName = row["product_name"].ToString(),
                    Unit = row["unit"].ToString(),
                    Quantity = Convert.ToDecimal(row["quantity"]),
                    ImportPrice = Convert.ToDecimal(row["import_price"]),
                    TotalPrice = Convert.ToDecimal(row["total_price"])
                });
            }
            return list;
        }

        public bool CancelOrder(int orderId, int currentUserId)
        {
            string checkQuery = "SELECT status, supplier_id, debt_amount FROM purchase_orders WHERE id = @id";
            DataTable dt = DbHelper.ExecuteQuery(checkQuery, new MySqlParameter("@id", orderId));
            if (dt.Rows.Count == 0) throw new Exception("Không tìm thấy phiếu nhập.");
            
            string status = dt.Rows[0]["status"].ToString();
            if (status == "CANCELLED") throw new Exception("Phiếu nhập này đã bị hủy trước đó.");

            int supplierId = Convert.ToInt32(dt.Rows[0]["supplier_id"]);
            decimal debtAmount = Convert.ToDecimal(dt.Rows[0]["debt_amount"]);

            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Update status to CANCELLED
                        string updateOrder = "UPDATE purchase_orders SET status = 'CANCELLED', notes = CONCAT(IFNULL(notes,''), '\nHủy bởi user ', @uid, ' lúc ', NOW()) WHERE id = @id";
                        using (var cmd = new MySqlCommand(updateOrder, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", orderId);
                            cmd.Parameters.AddWithValue("@uid", currentUserId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Get details and deduct stock
                        string getDetailsSql = "SELECT product_id, quantity FROM purchase_order_details WHERE purchase_order_id = @id";
                        using (var cmdGet = new MySqlCommand(getDetailsSql, connection, transaction))
                        {
                            cmdGet.Parameters.AddWithValue("@id", orderId);
                            using (var reader = cmdGet.ExecuteReader())
                            {
                                List<Tuple<int, decimal>> items = new List<Tuple<int, decimal>>();
                                while (reader.Read())
                                    items.Add(new Tuple<int, decimal>(reader.GetInt32(0), reader.GetDecimal(1)));
                                
                                reader.Close();

                                string updateStock = "UPDATE products SET stock_quantity = stock_quantity - @qty WHERE id = @pId";
                                string insertTrans = @"
                                    INSERT INTO inventory_transactions (product_id, transaction_type, reference_id, quantity_changed, remaining_quantity, created_by)
                                    SELECT @pId, 'RETURN', @oId, -@qty, stock_quantity, @uId FROM products WHERE id = @pId";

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
                                        cmdTrans.Parameters.AddWithValue("@oId", orderId);
                                        cmdTrans.Parameters.AddWithValue("@uId", currentUserId);
                                        cmdTrans.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // 3. Reverse supplier debt if any
                        if (debtAmount > 0)
                        {
                            string updateDebt = "UPDATE suppliers SET total_debt = total_debt - @debt WHERE id = @sId";
                            using (var cmdUpdateDebt = new MySqlCommand(updateDebt, connection, transaction))
                            {
                                cmdUpdateDebt.Parameters.AddWithValue("@debt", debtAmount);
                                cmdUpdateDebt.Parameters.AddWithValue("@sId", supplierId);
                                cmdUpdateDebt.ExecuteNonQuery();
                            }
                            // Insert supplier_debts log
                            string insertDebtLog = @"
                                INSERT INTO supplier_debts (supplier_id, reference_type, reference_id, date, amount_changed, remaining_debt, notes)
                                SELECT @sId, 'PAYMENT', @oId, NOW(), -@debt, total_debt, 'Hủy phiếu nhập, hoàn lại nợ' FROM suppliers WHERE id = @sId";
                            using (var cmdLog = new MySqlCommand(insertDebtLog, connection, transaction))
                            {
                                cmdLog.Parameters.AddWithValue("@sId", supplierId);
                                cmdLog.Parameters.AddWithValue("@oId", orderId);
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
                        throw new Exception("Lỗi khi hủy phiếu nhập: " + ex.Message);
                    }
                }
            }
        }
    }

    public class PurchaseItem
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal Quantity { get; set; }
        public decimal Total => ImportPrice * Quantity;
    }
}
