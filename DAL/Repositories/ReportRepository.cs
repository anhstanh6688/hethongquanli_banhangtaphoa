using System;
using System.Data;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class ReportRepository
    {
        public DataTable GetRevenueByDateRange(DateTime fromDate, DateTime toDate)
        {
            string query = @"
                SELECT DATE(invoice_date) AS `Ngày`, 
                       COUNT(id) AS `Số Hóa Đơn`, 
                       SUM(total_amount) AS `Tổng GT Hàng`, 
                       SUM(discount) AS `Tổng Giảm Giá`, 
                       SUM(paid_amount) AS `Thực Thu`, 
                       SUM(debt_amount) AS `Khách Nợ`
                FROM sales_invoices
                WHERE status = 'COMPLETED' AND DATE(invoice_date) >= DATE(@fromDate) AND DATE(invoice_date) <= DATE(@toDate)
                GROUP BY DATE(invoice_date)
                ORDER BY DATE(invoice_date) DESC";

            MySqlParameter[] parameters = {
                new MySqlParameter("@fromDate", fromDate),
                new MySqlParameter("@toDate", toDate)
            };

            return DbHelper.ExecuteQuery(query, parameters);
        }

        public DataTable GetTopSellingProducts(int top = 10)
        {
            string query = $@"
                SELECT p.code AS `Mã SP`, 
                       p.name AS `Tên Sản Phẩm`, 
                       SUM(d.quantity) AS `Số Lượng Bán`, 
                       SUM(d.total_price) AS `Doanh Thu`
                FROM sales_invoice_details d
                JOIN sales_invoices i ON d.invoice_id = i.id
                JOIN products p ON d.product_id = p.id
                WHERE i.status = 'COMPLETED'
                GROUP BY p.code, p.name
                ORDER BY `Số Lượng Bán` DESC
                LIMIT {top}";

            return DbHelper.ExecuteQuery(query);
        }
    }
}
