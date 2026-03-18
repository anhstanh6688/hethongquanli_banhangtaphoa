using System.Data;
using GroceryStore.DAL.Repositories;

namespace GroceryStore.BLL.Services
{
    public class InventoryService
    {
        private InventoryRepository _repo;

        public InventoryService()
        {
            _repo = new InventoryRepository();
        }

        public DataTable GetCurrentStock()
        {
            return _repo.GetCurrentStock();
        }

        public DataTable GetTransactionHistory()
        {
            return _repo.GetTransactionHistory();
        }
    }
}
