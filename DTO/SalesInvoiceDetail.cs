namespace GroceryStore.DTO
{
    public class SalesInvoiceDetail
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } // Joined field
        public string ProductName { get; set; } // Joined field
        public string Unit { get; set; } // Joined field
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
