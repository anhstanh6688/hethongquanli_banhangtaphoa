using System;

namespace GroceryStore.DTO
{
    public class StockCheck
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public DateTime CheckDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public string Notes { get; set; }
        public string Status { get; set; }
    }
}
