using System;
using System.Collections.Generic;
using System.Data;
using GroceryStore.DAL.Helper;

namespace GroceryStore.DAL.Repositories
{
    public class InventoryRepository
    {
        public DataTable GetCurrentStock()
        {
            string query = @"
                SELECT p.code AS `Mã SP`, 
                       p.name AS `Tên Sản Phẩm`, 
                       c.name AS `Nhóm Hàng`, 
                       p.unit AS `ĐVT`, 
                       p.stock_quantity AS `Tồn Hiện Tại`, 
                       p.min_stock AS `Tồn Tối Thiểu`,
                       CASE WHEN p.stock_quantity <= p.min_stock THEN 'Cảnh Báo' ELSE 'Bình Thường' END AS `Trạng Thái`
                FROM products p
                JOIN categories c ON p.category_id = c.id
                WHERE p.status = 'ACTIVE'
                ORDER BY p.stock_quantity ASC";
            return DbHelper.ExecuteQuery(query);
        }

        public DataTable GetTransactionHistory(int limit = 100)
        {
            string query = $@"
                SELECT t.id, 
                       p.name AS `Sản Phẩm`, 
                       t.transaction_type AS `Loại GD`, 
                       t.quantity_changed AS `SL Biến Động`, 
                       t.remaining_quantity AS `Tồn Cuối`, 
                       t.created_at AS `Ngày Giao Dịch`,
                       u.full_name AS `Người Thực Hiện`
                FROM inventory_transactions t
                JOIN products p ON t.product_id = p.id
                LEFT JOIN users u ON t.created_by = u.id
                ORDER BY t.created_at DESC LIMIT {limit}";
            return DbHelper.ExecuteQuery(query);
        }
    }
}
