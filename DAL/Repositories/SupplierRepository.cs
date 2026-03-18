using System;
using System.Collections.Generic;
using System.Data;
using GroceryStore.DTO;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class SupplierRepository
    {
        public List<Supplier> GetAllActive()
        {
            List<Supplier> list = new List<Supplier>();
            string query = "SELECT * FROM suppliers WHERE is_active = 1";
            DataTable dt = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToSupplier(row));
            }
            return list;
        }

        public List<Supplier> Search(string keyword)
        {
            List<Supplier> list = new List<Supplier>();
            string query = "SELECT * FROM suppliers WHERE is_active = 1 AND (code LIKE @kw OR name LIKE @kw OR phone LIKE @kw)";
            MySqlParameter[] parameters = { new MySqlParameter("@kw", $"%{keyword}%") };
            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToSupplier(row));
            }
            return list;
        }

        private Supplier MapToSupplier(DataRow row)
        {
            return new Supplier
            {
                Id = Convert.ToInt32(row["id"]),
                Code = row["code"].ToString(),
                Name = row["name"].ToString(),
                Phone = row["phone"].ToString(),
                Address = row["address"].ToString(),
                ContactPerson = row["contact_person"].ToString(),
                TotalDebt = Convert.ToDecimal(row["total_debt"]),
                Notes = row["notes"].ToString(),
                IsActive = Convert.ToBoolean(row["is_active"])
            };
        }

        public bool Insert(Supplier supplier)
        {
            string query = @"INSERT INTO suppliers 
                (code, name, phone, address, contact_person, total_debt, notes, is_active) 
                VALUES 
                (@code, @name, @phone, @address, @contact, @debt, @notes, 1)";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@code", supplier.Code),
                new MySqlParameter("@name", supplier.Name),
                new MySqlParameter("@phone", supplier.Phone ?? (object)DBNull.Value),
                new MySqlParameter("@address", supplier.Address ?? (object)DBNull.Value),
                new MySqlParameter("@contact", supplier.ContactPerson ?? (object)DBNull.Value),
                new MySqlParameter("@debt", supplier.TotalDebt),
                new MySqlParameter("@notes", supplier.Notes ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Update(Supplier supplier)
        {
            string query = @"UPDATE suppliers SET 
                code = @code, name = @name, phone = @phone, address = @address, contact_person = @contact, 
                notes = @notes, updated_at = NOW() 
                WHERE id = @id";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", supplier.Id),
                new MySqlParameter("@code", supplier.Code),
                new MySqlParameter("@name", supplier.Name),
                new MySqlParameter("@phone", supplier.Phone ?? (object)DBNull.Value),
                new MySqlParameter("@address", supplier.Address ?? (object)DBNull.Value),
                new MySqlParameter("@contact", supplier.ContactPerson ?? (object)DBNull.Value),
                new MySqlParameter("@notes", supplier.Notes ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "UPDATE suppliers SET is_active = 0 WHERE id = @id";
            return DbHelper.ExecuteNonQuery(query, new MySqlParameter[] { new MySqlParameter("@id", id) }) > 0;
        }

        public List<SupplierDebtLog> GetDebtLogs(int supplierId)
        {
            List<SupplierDebtLog> list = new List<SupplierDebtLog>();
            string query = "SELECT * FROM supplier_debts WHERE supplier_id = @id ORDER BY date DESC";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", supplierId));
            
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SupplierDebtLog
                {
                    Id = Convert.ToInt32(row["id"]),
                    SupplierId = Convert.ToInt32(row["supplier_id"]),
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

        public List<SupplierDebtPayment> SearchDebtPayments(DateTime fromDate, DateTime toDate, string keyword)
        {
            List<SupplierDebtPayment> list = new List<SupplierDebtPayment>();
            string query = @"
                SELECT p.*, s.name as supplier_name, u.full_name as user_name
                FROM supplier_debt_payments p
                JOIN suppliers s ON p.supplier_id = s.id
                JOIN users u ON p.user_id = u.id
                WHERE p.date BETWEEN @from AND @to
            ";
            
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND (p.payment_code LIKE @kw OR s.name LIKE @kw)";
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
                list.Add(new SupplierDebtPayment
                {
                    Id = Convert.ToInt32(row["id"]),
                    PaymentCode = row["payment_code"].ToString(),
                    SupplierId = Convert.ToInt32(row["supplier_id"]),
                    SupplierName = row["supplier_name"].ToString(),
                    Date = Convert.ToDateTime(row["date"]),
                    Amount = Convert.ToDecimal(row["amount"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    Notes = row["notes"].ToString()
                });
            }
            return list;
        }

        public bool CreateDebtPayment(int supplierId, decimal amount, int userId, string notes)
        {
            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string paymentCode = "PCC" + DateTime.Now.ToString("yyMMddHHmmss");

                        // 1. Check current debt
                        string checkDebt = "SELECT total_debt FROM suppliers WHERE id = @id";
                        decimal currentDebt = 0;
                        using (var cmd = new MySqlCommand(checkDebt, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", supplierId);
                            object res = cmd.ExecuteScalar();
                            if (res == null) throw new Exception("Không tìm thấy nhà cung cấp.");
                            currentDebt = Convert.ToDecimal(res);
                        }

                        if (amount <= 0) throw new Exception("Số tiền trả nợ phải lớn hơn 0.");
                        if (amount > currentDebt) throw new Exception("Số tiền trả nợ không được vượt quá số nợ hiện tại.");

                        // 2. Insert into supplier_debt_payments
                        string insertPayment = @"
                            INSERT INTO supplier_debt_payments (payment_code, supplier_id, date, amount, user_id, notes)
                            VALUES (@code, @sid, NOW(), @amount, @uid, @notes);
                            SELECT LAST_INSERT_ID();";
                        
                        int paymentId = 0;
                        using (var cmd = new MySqlCommand(insertPayment, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@code", paymentCode);
                            cmd.Parameters.AddWithValue("@sid", supplierId);
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.Parameters.AddWithValue("@notes", notes);
                            paymentId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Update supplier's total_debt
                        string updateDebt = "UPDATE suppliers SET total_debt = total_debt - @amount WHERE id = @sid";
                        using (var cmd = new MySqlCommand(updateDebt, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@amount", amount);
                            cmd.Parameters.AddWithValue("@sid", supplierId);
                            cmd.ExecuteNonQuery();
                        }

                        // 4. Insert into supplier_debts log
                        string insertLog = @"
                            INSERT INTO supplier_debts (supplier_id, reference_type, reference_id, date, amount_changed, remaining_debt, notes)
                            VALUES (@sid, 'PAYMENT', @refId, NOW(), -@amount, @newDebt, @notes)";
                        using (var cmd = new MySqlCommand(insertLog, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@sid", supplierId);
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
                        throw new Exception("Lỗi khi trả nợ NCC: " + ex.Message);
                    }
                }
            }
        }
    }
}
