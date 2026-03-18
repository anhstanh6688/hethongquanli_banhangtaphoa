using System;
using System.Data;
using GroceryStore.DAL.Repositories;

namespace GroceryStore.BLL.Services
{
    public class ReportService
    {
        private ReportRepository _repo;

        public ReportService()
        {
            _repo = new ReportRepository();
        }

        public DataTable GetRevenueReport(DateTime fromDate, DateTime toDate)
        {
            return _repo.GetRevenueByDateRange(fromDate, toDate);
        }

        public DataTable GetTopSellingProducts()
        {
            return _repo.GetTopSellingProducts(10);
        }
    }
}
