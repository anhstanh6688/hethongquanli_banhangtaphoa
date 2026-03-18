namespace GroceryStore.DTO
{
    public class StockCheckDetail
    {
        public int Id { get; set; }
        public int CheckId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } // Joined field
        public string ProductName { get; set; } // Joined field
        public string Unit { get; set; } // Joined field
        public decimal SystemQuantity { get; set; }
        public decimal ActualQuantity { get; set; }
        public decimal Difference { get; set; }
        public string Notes { get; set; }
    }
}
