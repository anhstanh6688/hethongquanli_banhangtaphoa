using System;
using System.Collections.Generic;
using System.Data;
using GroceryStore.DTO;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class CustomerRepository
    {
        public List<Customer> GetAllActive()
        {
            List<Customer> list = new List<Customer>();
            string query = "SELECT * FROM customers WHERE is_active = 1";
            DataTable dt = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToCustomer(row));
            }
            return list;
        }

        public List<Customer> Search(string keyword)
        {
            List<Customer> list = new List<Customer>();
            string query = "SELECT * FROM customers WHERE is_active = 1 AND (code LIKE @kw OR name LIKE @kw OR phone LIKE @kw)";
            MySqlParameter[] parameters = { new MySqlParameter("@kw", $"%{keyword}%") };
            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToCustomer(row));
            }
            return list;
        }

        private Customer MapToCustomer(DataRow row)
        {
            return new Customer
            {
                Id = Convert.ToInt32(row["id"]),
                Code = row["code"].ToString(),
                Name = row["name"].ToString(),
                Phone = row["phone"].ToString(),
                Address = row["address"].ToString(),
                Type = row["type"].ToString(),
                Points = Convert.ToInt32(row["points"]),
                TotalDebt = Convert.ToDecimal(row["total_debt"]),
                TotalSpent = Convert.ToDecimal(row["total_spent"]),
                LastPurchaseDate = row["last_purchase_date"] != DBNull.Value ? Convert.ToDateTime(row["last_purchase_date"]) : (DateTime?)null,
                Notes = row["notes"].ToString(),
                IsActive = Convert.ToBoolean(row["is_active"])
            };
        }

        public bool Insert(Customer customer)
        {
            string query = @"INSERT INTO customers 
                (code, name, phone, address, type, points, total_debt, total_spent, notes, is_active) 
                VALUES 
                (@code, @name, @phone, @address, @type, @points, @debt, @spent, @notes, 1)";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@code", customer.Code),
                new MySqlParameter("@name", customer.Name),
                new MySqlParameter("@phone", customer.Phone ?? (object)DBNull.Value),
                new MySqlParameter("@address", customer.Address ?? (object)DBNull.Value),
                new MySqlParameter("@type", string.IsNullOrEmpty(customer.Type) ? "Thường" : customer.Type),
                new MySqlParameter("@points", customer.Points),
                new MySqlParameter("@debt", customer.TotalDebt),
                new MySqlParameter("@spent", customer.TotalSpent),
                new MySqlParameter("@notes", customer.Notes ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Update(Customer customer)
        {
            string query = @"UPDATE customers SET 
                code = @code, name = @name, phone = @phone, address = @address, type = @type, 
                notes = @notes, updated_at = NOW() 
                WHERE id = @id";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", customer.Id),
                new MySqlParameter("@code", customer.Code),
                new MySqlParameter("@name", customer.Name),
                new MySqlParameter("@phone", customer.Phone ?? (object)DBNull.Value),
                new MySqlParameter("@address", customer.Address ?? (object)DBNull.Value),
                new MySqlParameter("@type", string.IsNullOrEmpty(customer.Type) ? "Thường" : customer.Type),
                new MySqlParameter("@notes", customer.Notes ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "UPDATE customers SET is_active = 0 WHERE id = @id";
            return DbHelper.ExecuteNonQuery(query, new MySqlParameter[] { new MySqlParameter("@id", id) }) > 0;
        }

        public List<CustomerDebtLog> GetDebtLogs(int customerId)
        {
            List<CustomerDebtLog> list = new List<CustomerDebtLog>();
            string query = "SELECT * FROM customer_debts WHERE customer_id = @id ORDER BY date DESC";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", customerId));
            
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CustomerDebtLog
                {
                    Id = Convert.ToInt32(row["id"]),
                    CustomerId = Convert.ToInt32(row["customer_id"]),
                    ReferenceType = row["reference_type"].ToString(),
                    ReferenceId = Convert.ToInt32(row["reference_id"]),
                    Date = Convert.ToDateTime(row["date"]),
                    AmountChanged = Convert.ToDecimal(row["amount_changed"]),
                    RemainingDebt = Convert.ToDecimal(row["remaining_debt"]),
                    Notes = row["notes"].ToString()
                });
            }
            return list;
        }

        public List<CustomerDebtPayment> SearchDebtPayments(DateTime fromDate, DateTime toDate, string keyword)
        {
            List<CustomerDebtPayment> list = new List<CustomerDebtPayment>();
            string query = @"
                SELECT p.*, c.name as customer_name, u.full_name as user_name
                FROM customer_debt_payments p
                JOIN customers c ON p.customer_id = c.id
                JOIN users u ON p.user_id = u.id
                WHERE p.date BETWEEN @from AND @to
            ";
            
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.receipt_code LIKE @kw OR c.name LIKE @kw)";
            }
            query += " ORDER BY p.date DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@from", fromDate.Date),
                new MySqlParameter("@to", toDate.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new CustomerDebtPayment
                {
                    Id = Convert.ToInt32(row["id"]),
                    ReceiptCode = row["receipt_code"].ToString(),
                    CustomerId = Convert.ToInt32(row["customer_id"]),
                    CustomerName = row["customer_name"].ToString(),
                    Date = Convert.ToDateTime(row["date"]),
                    Amount = Convert.ToDecimal(row["amount"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    Notes = row["notes"].ToString()
                });
            }
            return list;
        }

        public bool CreateDebtPayment(int customerId, decimal amount, int userId, string notes)
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string receiptCode = "PTN" + DateTime.Now.ToString("yyMMddHHmmss");

                        // 1. Check current debt
                        string checkDebt = "SELECT total_debt FROM customers WHERE id = @id";
                        decimal currentDebt = 0;
                        using (var cmd = new MySqlCommand(checkDebt, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", customerId);
                            object res = cmd.ExecuteScalar();
                            if (res == null) throw new Exception("Không tìm thấy khách hàng.");
                            currentDebt = Convert.ToDecimal(res);
                        }

                        if (amount <= 0) throw new Exception("Số tiền thu nợ phải lớn hơn 0.");
                        if (amount > currentDebt) throw new Exception("Số tiền thu nợ không được vượt quá số nợ hiện tại.");

                        // 2. Insert into customer_debt_payments
                        string insertPayment = @"
                            INSERT INTO customer_debt_payments (receipt_code, customer_id, date, amount, user_id, notes)
                            VALUES (@code, @cid, NOW(), @amount, @uid, @notes);
                            SELECT LAST_INSERT_ID();";
                        
                        int paymentId = 0;
                        using (var cmd = new MySqlCommand(insertPayment, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@code", receiptCode);
                            cmd.Parameters.AddWithValue("@cid", customerId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.Parameters.AddWithValue("@notes", notes);
                            paymentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Update customer's total_debt
                        string updateDebt = "UPDATE customers SET total_debt = total_debt - @amount WHERE id = @cid";
                        using (var cmd = new MySqlCommand(updateDebt, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@cid", customerId);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Insert into customer_debts log
                        string insertLog = @"
                            INSERT INTO customer_debts (customer_id, reference_type, reference_id, date, amount_changed, remaining_debt, notes)
                            VALUES (@cid, 'PAYMENT', @refId, NOW(), -@amount, @newDebt, @notes)";
                        using (var cmd = new MySqlCommand(insertLog, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@cid", customerId);
                            cmd.Parameters.AddWithValue("@refId", paymentId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@newDebt", currentDebt - amount);
                            cmd.Parameters.AddWithValue("@notes", notes);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Lỗi khi thu nợ: " + ex.Message);
                    }
                }
            }
        }
    }
}
