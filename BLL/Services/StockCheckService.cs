using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class StockCheckService
    {
        private StockCheckRepository _repo;

        public StockCheckService()
        {
            _repo = new StockCheckRepository();
        }

        public List<StockCheck> Search(DateTime fromDate, DateTime toDate, string keyword)
        {
            return _repo.Search(fromDate, toDate, keyword);
        }

        public List<StockCheckDetail> GetDetails(int checkId)
        {
            return _repo.GetDetails(checkId);
        }

        public bool CreateStockCheck(int userId, string notes, List<StockCheckDetail> details, out string checkCode)
        {
            if (details == null || details.Count == 0)
                throw new Exception("Phiếu kiểm kê phải có ít nhất 1 sản phẩm.");
            
            return _repo.CreateStockCheck(userId, notes, details, out checkCode);
        }
    }
}
