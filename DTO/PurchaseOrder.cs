using System;

namespace GroceryStore.DTO
{
    public class PurchaseOrder
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime OrderDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } // Joined field
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DebtAmount { get; set; }
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}
