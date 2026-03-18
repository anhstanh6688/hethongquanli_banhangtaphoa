using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;
using GroceryStore.DTO;

namespace GroceryStore.DAL.Repositories
{
    public class StockCheckRepository
    {
        public List<StockCheck> Search(DateTime fromDate, DateTime toDate, string keyword)
        {
            List<StockCheck> list = new List<StockCheck>();
            string query = @"
                SELECT s.*, u.full_name as user_name
                FROM stock_checks s
                JOIN users u ON s.user_id = u.id
                WHERE s.check_date BETWEEN @from AND @to
            ";
            
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND s.code LIKE @kw";
            }
            query += " ORDER BY s.check_date DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@from", fromDate.Date),
                new MySqlParameter("@to", toDate.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new StockCheck
                {
                    Id = Convert.ToInt32(row["id"]),
                    Code = row["code"].ToString(),
                    CheckDate = Convert.ToDateTime(row["check_date"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    Notes = row["notes"].ToString(),
                    Status = row["status"].ToString()
                });
            }
            return list;
        }

        public List<StockCheckDetail> GetDetails(int checkId)
        {
            List<StockCheckDetail> list = new List<StockCheckDetail>();
            string query = @"
                SELECT d.*, p.code as product_code, p.name as product_name, p.unit
                FROM stock_check_details d
                JOIN products p ON d.product_id = p.id
                WHERE d.check_id = @id
            ";
            
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", checkId));
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new StockCheckDetail
                {
                    Id = Convert.ToInt32(row["id"]),
                    CheckId = Convert.ToInt32(row["check_id"]),
                    ProductId = Convert.ToInt32(row["product_id"]),
                    ProductCode = row["product_code"].ToString(),
                    ProductName = row["product_name"].ToString(),
                    Unit = row["unit"].ToString(),
                    SystemQuantity = Convert.ToDecimal(row["system_quantity"]),
                    ActualQuantity = Convert.ToDecimal(row["actual_quantity"]),
                    Difference = Convert.ToDecimal(row["difference"]),
                    Notes = row["notes"].ToString()
                });
            }
            return list;
        }

        public bool CreateStockCheck(int userId, string notes, List<StockCheckDetail> details, out string checkCode)
        {
            checkCode = "KK" + DateTime.Now.ToString("yyMMddHHmmss");

            using (var connection = DbHelper.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Insert into stock_checks
                        string insertCheck = @"
                            INSERT INTO stock_checks (code, check_date, user_id, notes, status)
                            VALUES (@code, NOW(), @uid, @notes, 'COMPLETED');
                            SELECT LAST_INSERT_ID();";
                        
                        int checkId = 0;
                        using (var cmd = new MySqlCommand(insertCheck, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@code", checkCode);
                            cmd.Parameters.AddWithValue("@uid", userId);
                            cmd.Parameters.AddWithValue("@notes", notes);
                            checkId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Insert details and update stock
                        string insertDetail = @"
                            INSERT INTO stock_check_details (check_id, product_id, system_quantity, actual_quantity, difference, notes)
                            VALUES (@cid, @pid, @sqty, @aqty, @diff, @dnotes)";
                        
                        string updateStock = "UPDATE products SET stock_quantity = @aqty WHERE id = @pid";
                        
                        string insertTrans = @"
                            INSERT INTO inventory_transactions (product_id, transaction_type, reference_id, quantity_changed, remaining_quantity, created_by)
                            VALUES (@pid, @type, @ref, @diff, @aqty, @uid)";

                        foreach (var item in details)
                        {
                            // Detail
                            using (var cmd = new MySqlCommand(insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@cid", checkId);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.Parameters.AddWithValue("@sqty", item.SystemQuantity);
                                cmd.Parameters.AddWithValue("@aqty", item.ActualQuantity);
                                cmd.Parameters.AddWithValue("@diff", item.Difference);
                                cmd.Parameters.AddWithValue("@dnotes", item.Notes);
                                cmd.ExecuteNonQuery();
                            }

                            if (item.Difference != 0)
                            {
                                // Update Stock
                                using (var cmd = new MySqlCommand(updateStock, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@aqty", item.ActualQuantity);
                                    cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmd.ExecuteNonQuery();
                                }

                                // Inventory Transaction
                                using (var cmd = new MySqlCommand(insertTrans, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                    cmd.Parameters.AddWithValue("@type", item.Difference > 0 ? "ADJUST_UP" : "ADJUST_DOWN");
                                    cmd.Parameters.AddWithValue("@ref", checkId);
                                    cmd.Parameters.AddWithValue("@diff", item.Difference);
                                    cmd.Parameters.AddWithValue("@aqty", item.ActualQuantity);
                                    cmd.Parameters.AddWithValue("@uid", userId);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Lỗi lưu phiếu kiểm kê: " + ex.Message);
                    }
                }
            }
        }
    }
}
