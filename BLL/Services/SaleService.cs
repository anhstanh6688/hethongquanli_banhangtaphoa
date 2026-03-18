using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class SaleService
    {
        private SalesRepository _salesRepo;
        
        public SaleService()
        {
            _salesRepo = new SalesRepository();
        }

        public bool Checkout(int userId, decimal totalAmount, decimal discount, decimal paidAmount, string paymentMethod, List<CartItem> cartItems, out string invoiceCode)
        {
            if (cartItems == null || cartItems.Count == 0)
            {
                throw new Exception("Giỏ hàng đang trống.");
            }

            if (paidAmount < totalAmount - discount && paymentMethod == "CASH")
            {
                // Note: Real logic might allow partial payment, but for simplicity
                // If payment method is CASH, usually we expect full payment or handle as Debt.
                // Let's assume user accepts creating debt if not fully paid.
            }

            return _salesRepo.CreateSale(userId, totalAmount, discount, paidAmount, paymentMethod, cartItems, out invoiceCode);
        }

        public List<SalesInvoice> SearchInvoices(DateTime fromDate, DateTime toDate, string keyword)
        {
            return _salesRepo.SearchInvoices(fromDate, toDate, keyword);
        }

        public List<SalesInvoiceDetail> GetInvoiceDetails(int invoiceId)
        {
            return _salesRepo.GetInvoiceDetails(invoiceId);
        }

        public bool CancelInvoice(int invoiceId, int currentUserId)
        {
            return _salesRepo.CancelInvoice(invoiceId, currentUserId);
        }
    }
}
