using System;

namespace GroceryStore.DTO
{
    public class ExpenseTransaction
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public string Type { get; set; } // INCOME, EXPENSE
        public decimal Amount { get; set; }
        public string Description { get; set; }
    }
}
