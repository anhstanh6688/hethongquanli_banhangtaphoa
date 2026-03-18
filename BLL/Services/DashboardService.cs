using System;
using System.Data;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.BLL.Services
{
    public class DashboardService
    {
        public decimal GetTodayRevenue()
        {
            try
            {
                string query = "SELECT SUM(total_amount) FROM sales_invoices WHERE DATE(invoice_date) = CURDATE() AND status = 'COMPLETED'";
                object result = DbHelper.ExecuteScalar(query);
                return result != DBNull.Value && result != null ? Convert.ToDecimal(result) : 0;
            }
            catch { return 0; }
        }

        public int GetTodayOrderCount()
        {
            try
            {
                string query = "SELECT COUNT(id) FROM sales_invoices WHERE DATE(invoice_date) = CURDATE() AND status = 'COMPLETED'";
                object result = DbHelper.ExecuteScalar(query);
                return result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0;
            }
            catch { return 0; }
        }

        public int GetLowStockProductCount()
        {
            try
            {
                string query = "SELECT COUNT(id) FROM products WHERE stock_quantity <= min_stock AND status = 'ACTIVE'";
                object result = DbHelper.ExecuteScalar(query);
                return result != DBNull.Value && result != null ? Convert.ToInt32(result) : 0;
            }
            catch { return 0; }
        }

        public decimal GetTotalCustomerDebt()
        {
            try
            {
                string query = "SELECT SUM(total_debt) FROM customers";
                object result = DbHelper.ExecuteScalar(query);
                return result != DBNull.Value && result != null ? Convert.ToDecimal(result) : 0;
            }
            catch { return 0; }
        }

        public DataTable GetTop5ProductsCurrentMonth()
        {
            string query = @"
                SELECT p.name AS `Sản Phẩm`, SUM(d.quantity) AS `SL Bán`
                FROM sales_invoice_details d
                JOIN sales_invoices i ON d.invoice_id = i.id
                JOIN products p ON d.product_id = p.id
                WHERE i.status = 'COMPLETED' AND MONTH(i.invoice_date) = MONTH(CURDATE()) AND YEAR(i.invoice_date) = YEAR(CURDATE())
                GROUP BY p.id, p.name
                ORDER BY `SL Bán` DESC
                LIMIT 5";
            return DbHelper.ExecuteQuery(query);
        }

        public DataTable GetRecentTransactions()
        {
            string query = @"
                SELECT invoice_date AS `Thời Gian`, code AS `Mã Giao Dịch`, total_amount AS `Giá Trị`, 'Bán Hàng' AS `Loại` 
                FROM sales_invoices 
                ORDER BY invoice_date DESC LIMIT 5";
            return DbHelper.ExecuteQuery(query);
        }
    }
}
