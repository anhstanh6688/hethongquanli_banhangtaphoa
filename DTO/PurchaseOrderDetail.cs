namespace GroceryStore.DTO
{
    public class PurchaseOrderDetail
    {
        public int Id { get; set; }
        public int PurchaseOrderId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } // Joined field
        public string ProductName { get; set; } // Joined field
        public string Unit { get; set; } // Joined field
        public decimal Quantity { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
