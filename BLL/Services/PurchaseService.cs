using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class PurchaseService
    {
        private PurchaseRepository _purchaseRepo;
        
        public PurchaseService()
        {
            _purchaseRepo = new PurchaseRepository();
        }

        public bool CreatePurchase(int userId, int supplierId, decimal totalAmount, decimal paidAmount, List<PurchaseItem> items, string notes, out string orderCode)
        {
            if (items == null || items.Count == 0)
                throw new Exception("Chưa có sản phẩm nào để nhập.");
            
            if (supplierId <= 0)
                throw new Exception("Vui lòng chọn nhà cung cấp.");

            return _purchaseRepo.CreatePurchase(userId, supplierId, totalAmount, paidAmount, items, notes, out orderCode);
        }

        public List<PurchaseOrder> SearchOrders(DateTime fromDate, DateTime toDate, string keyword)
        {
            return _purchaseRepo.SearchOrders(fromDate, toDate, keyword);
        }

        public List<PurchaseOrderDetail> GetOrderDetails(int orderId)
        {
            return _purchaseRepo.GetOrderDetails(orderId);
        }

        public bool CancelOrder(int orderId, int currentUserId)
        {
            return _purchaseRepo.CancelOrder(orderId, currentUserId);
        }
    }
}
