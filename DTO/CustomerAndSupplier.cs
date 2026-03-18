using System;

namespace GroceryStore.DTO
{
    public class Customer
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Type { get; set; }
        public int Points { get; set; }
        public decimal TotalDebt { get; set; }
        public decimal TotalSpent { get; set; }
        public DateTime? LastPurchaseDate { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
    }

    public class Supplier
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string ContactPerson { get; set; }
        public decimal TotalDebt { get; set; }
        public string Notes { get; set; }
        public bool IsActive { get; set; }
    }
}
