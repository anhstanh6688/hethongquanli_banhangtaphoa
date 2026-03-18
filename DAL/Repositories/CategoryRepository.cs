using System;
using System.Collections.Generic;
using System.Data;
using GroceryStore.DTO;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class CategoryRepository
    {
        public List<Category> GetAllActive()
        {
            List<Category> list = new List<Category>();
            string query = "SELECT * FROM categories WHERE is_active = 1";
            DataTable dt = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Category
                {
                    Id = Convert.ToInt32(row["id"]),
                    Name = row["name"].ToString(),
                    Description = row["description"].ToString(),
                    IsActive = Convert.ToBoolean(row["is_active"])
                });
            }
            return list;
        }

        public bool Insert(Category category)
        {
            string query = "INSERT INTO categories (name, description, is_active) VALUES (@name, @desc, 1)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@name", category.Name),
                new MySqlParameter("@desc", category.Description ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Update(Category category)
        {
            string query = "UPDATE categories SET name = @name, description = @desc WHERE id = @id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", category.Id),
                new MySqlParameter("@name", category.Name),
                new MySqlParameter("@desc", category.Description ?? (object)DBNull.Value)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Delete(int id)
        {
            string query = "UPDATE categories SET is_active = 0 WHERE id = @id";
            return DbHelper.ExecuteNonQuery(query, new MySqlParameter[] { new MySqlParameter("@id", id) }) > 0;
        }
    }
}
