using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using GroceryStore.DAL.Helper;
using GroceryStore.DTO;

namespace GroceryStore.DAL.Repositories
{
    public class ExpenseRepository
    {
        public List<ExpenseTransaction> Search(DateTime fromDate, DateTime toDate, string typeFilter, string keyword)
        {
            List<ExpenseTransaction> list = new List<ExpenseTransaction>();
            string query = @"
                SELECT e.*, u.full_name as user_name
                FROM expense_transactions e
                JOIN users u ON e.user_id = u.id
                WHERE e.transaction_date BETWEEN @from AND @to
            ";
            
            if (!string.IsNullOrEmpty(typeFilter) && typeFilter != "ALL")
            {
                query += " AND e.type = @type";
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query += " AND e.description LIKE @kw";
            }
            query += " ORDER BY e.transaction_date DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@from", fromDate.Date),
                new MySqlParameter("@to", toDate.Date.AddDays(1).AddTicks(-1)),
                new MySqlParameter("@type", typeFilter),
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ExpenseTransaction
                {
                    Id = Convert.ToInt32(row["id"]),
                    TransactionDate = Convert.ToDateTime(row["transaction_date"]),
                    UserId = Convert.ToInt32(row["user_id"]),
                    UserName = row["user_name"].ToString(),
                    Type = row["type"].ToString(),
                    Amount = Convert.ToDecimal(row["amount"]),
                    Description = row["description"].ToString()
                });
            }
            return list;
        }

        public bool CreateExpense(int userId, string type, decimal amount, string description)
        {
            string query = @"
                INSERT INTO expense_transactions (transaction_date, user_id, type, amount, description)
                VALUES (NOW(), @uid, @type, @amount, @desc)";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@uid", userId),
                new MySqlParameter("@type", type),
                new MySqlParameter("@amount", amount),
                new MySqlParameter("@desc", description ?? (object)DBNull.Value)
            };

            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteExpense(int id)
        {
            string query = "DELETE FROM expense_transactions WHERE id = @id";
            return DbHelper.ExecuteNonQuery(query, new MySqlParameter[] { new MySqlParameter("@id", id) }) > 0;
        }
    }
}
