using System;

namespace GroceryStore.DTO
{
    public class Product
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Barcode { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public int CategoryId { get; set; }
        public string Unit { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal RetailPrice { get; set; }
        public decimal WholesalePrice { get; set; }
        public decimal StockQuantity { get; set; }
        public decimal MinStock { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Location { get; set; }
        public string Status { get; set; }
        public string ImagePath { get; set; }
        public string Notes { get; set; }
    }
}
