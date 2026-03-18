using System;

namespace GroceryStore.DTO
{
    public class CustomerDebtLog
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string ReferenceType { get; set; } // SALE, PAYMENT
        public int ReferenceId { get; set; }
        public DateTime Date { get; set; }
        public decimal AmountChanged { get; set; }
        public decimal RemainingDebt { get; set; }
        public string Notes { get; set; }
    }

    public class CustomerDebtPayment
    {
        public int Id { get; set; }
        public string ReceiptCode { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } // Joined field
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public string Notes { get; set; }
    }
}
