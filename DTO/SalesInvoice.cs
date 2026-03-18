using System;

namespace GroceryStore.DTO
{
    public class SalesInvoice
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; } // Joined field
        public decimal TotalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }
        public decimal DebtAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public string Notes { get; set; }
    }
}
