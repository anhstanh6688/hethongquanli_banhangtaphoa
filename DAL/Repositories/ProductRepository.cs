using System;
using System.Collections.Generic;
using System.Data;
using GroceryStore.DTO;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class ProductRepository
    {
        public List<Product> SearchProducts(string keyword)
        {
            List<Product> list = new List<Product>();
            string query = @"SELECT * FROM products 
                             WHERE status = 'ACTIVE' 
                             AND (code LIKE @kw OR barcode LIKE @kw OR name LIKE @kw)";
            
            MySqlParameter[] parameters = {
                new MySqlParameter("@kw", $"%{keyword}%")
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToProduct(row));
            }
            return list;
        }

        public List<Product> GetAll()
        {
            List<Product> list = new List<Product>();
            string query = "SELECT * FROM products WHERE status = 'ACTIVE'";
            DataTable dt = DbHelper.ExecuteQuery(query);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapToProduct(row));
            }
            return list;
        }

        public Product GetById(int id)
        {
            string query = "SELECT * FROM products WHERE id = @id";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@id", id));
            if (dt.Rows.Count > 0)
            {
                return MapToProduct(dt.Rows[0]);
            }
            return null;
        }

        public Product GetByCodeOrBarcode(string code)
        {
            string query = "SELECT * FROM products WHERE code = @code OR barcode = @code LIMIT 1";
            DataTable dt = DbHelper.ExecuteQuery(query, new MySqlParameter("@code", code));
            if (dt.Rows.Count > 0)
            {
                return MapToProduct(dt.Rows[0]);
            }
            return null;
        }

        public bool UpdateStock(int productId, decimal quantityChange)
        {
            string query = "UPDATE products SET stock_quantity = stock_quantity + @qty, updated_at = NOW() WHERE id = @id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@qty", quantityChange),
                new MySqlParameter("@id", productId)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool Insert(Product product)
        {
            string query = @"INSERT INTO products 
                (code, barcode, name, short_name, category_id, unit, import_price, retail_price, wholesale_price, stock_quantity, min_stock, expiry_date, location, status, notes) 
                VALUES 
                (@code, @barcode, @name, @sname, @cat, @unit, @iprice, @rprice, @wprice, @stock, @min, @exp, @loc, @status, @notes)";
            
            MySqlParameter[] objParams = GetProductParameters(product);
            return DbHelper.ExecuteNonQuery(query, objParams) > 0;
        }

        public bool Update(Product product)
        {
            string query = @"UPDATE products SET 
                code = @code, barcode = @barcode, name = @name, short_name = @sname, category_id = @cat, 
                unit = @unit, import_price = @iprice, retail_price = @rprice, wholesale_price = @wprice, 
                stock_quantity = @stock, min_stock = @min, expiry_date = @exp, location = @loc, status = @status, 
                notes = @notes, updated_at = NOW() 
                WHERE id = @id";
            
            MySqlParameter[] objParams = GetProductParameters(product);
            // Must manually append id for update
            Array.Resize(ref objParams, objParams.Length + 1);
            objParams[objParams.Length - 1] = new MySqlParameter("@id", product.Id);
            
            return DbHelper.ExecuteNonQuery(query, objParams) > 0;
        }

        public bool Delete(int id)
        {
            string query = "UPDATE products SET status = 'INACTIVE' WHERE id = @id";
            return DbHelper.ExecuteNonQuery(query, new MySqlParameter[] { new MySqlParameter("@id", id) }) > 0;
        }

        private MySqlParameter[] GetProductParameters(Product product)
        {
            return new MySqlParameter[] {
                new MySqlParameter("@code", product.Code),
                new MySqlParameter("@barcode", string.IsNullOrEmpty(product.Barcode) ? (object)DBNull.Value : product.Barcode),
                new MySqlParameter("@name", product.Name),
                new MySqlParameter("@sname", string.IsNullOrEmpty(product.ShortName) ? (object)DBNull.Value : product.ShortName),
                new MySqlParameter("@cat", product.CategoryId),
                new MySqlParameter("@unit", product.Unit),
                new MySqlParameter("@iprice", product.ImportPrice),
                new MySqlParameter("@rprice", product.RetailPrice),
                new MySqlParameter("@wprice", product.WholesalePrice),
                new MySqlParameter("@stock", product.StockQuantity),
                new MySqlParameter("@min", product.MinStock),
                new MySqlParameter("@exp", product.ExpiryDate.HasValue ? product.ExpiryDate.Value : (object)DBNull.Value),
                new MySqlParameter("@loc", string.IsNullOrEmpty(product.Location) ? (object)DBNull.Value : product.Location),
                new MySqlParameter("@status", string.IsNullOrEmpty(product.Status) ? "ACTIVE" : product.Status),
                new MySqlParameter("@notes", string.IsNullOrEmpty(product.Notes) ? (object)DBNull.Value : product.Notes)
            };
        }

        private Product MapToProduct(DataRow row)
        {
            return new Product
            {
                Id = Convert.ToInt32(row["id"]),
                Code = row["code"].ToString(),
                Barcode = row["barcode"].ToString(),
                Name = row["name"].ToString(),
                ShortName = row["short_name"].ToString(),
                CategoryId = Convert.ToInt32(row["category_id"]),
                Unit = row["unit"].ToString(),
                ImportPrice = Convert.ToDecimal(row["import_price"]),
                RetailPrice = Convert.ToDecimal(row["retail_price"]),
                WholesalePrice = row["wholesale_price"] != DBNull.Value ? Convert.ToDecimal(row["wholesale_price"]) : 0,
                StockQuantity = Convert.ToDecimal(row["stock_quantity"]),
                MinStock = Convert.ToDecimal(row["min_stock"]),
                ExpiryDate = row["expiry_date"] != DBNull.Value ? Convert.ToDateTime(row["expiry_date"]) : (DateTime?)null,
                Location = row["location"].ToString(),
                Status = row["status"].ToString(),
                Notes = row["notes"].ToString()
            };
        }
    }
}
