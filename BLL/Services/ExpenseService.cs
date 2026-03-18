using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class ExpenseService
    {
        private ExpenseRepository _repo;

        public ExpenseService()
        {
            _repo = new ExpenseRepository();
        }

        public List<ExpenseTransaction> Search(DateTime fromDate, DateTime toDate, string typeFilter, string keyword)
        {
            return _repo.Search(fromDate, toDate, typeFilter, keyword);
        }

        public bool CreateExpense(int userId, string type, decimal amount, string description)
        {
            if (amount <= 0) throw new Exception("Số tiền phải lớn hơn 0.");
            if (string.IsNullOrWhiteSpace(description)) throw new Exception("Vui lòng nhập lý do/mô tả thu chi.");
            return _repo.CreateExpense(userId, type, amount, description);
        }

        public bool DeleteExpense(int id)
        {
            return _repo.DeleteExpense(id);
        }
    }
}
