using System;

namespace GroceryStore.DTO
{
    public class SupplierDebtLog
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string ReferenceType { get; set; } // PURCHASE, PAYMENT
        public int ReferenceId { get; set; }
        public DateTime Date { get; set; }
        public decimal AmountChanged { get; set; }
        public decimal RemainingDebt { get; set; }
        public string Notes { get; set; }
    }

    public class SupplierDebtPayment
    {
        public int Id { get; set; }
        public string PaymentCode { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } // Joined field
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } // Joined field
        public string Notes { get; set; }
    }
}
