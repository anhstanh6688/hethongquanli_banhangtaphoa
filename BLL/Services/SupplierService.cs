using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class SupplierService
    {
        private SupplierRepository _repo;

        public SupplierService()
        {
            _repo = new SupplierRepository();
        }

        public List<Supplier> GetAll()
        {
            return _repo.GetAllActive();
        }

        public List<Supplier> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _repo.GetAllActive();
            return _repo.Search(keyword.Trim());
        }

        public bool AddSupplier(Supplier supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier.Name))
                throw new System.Exception("Tên nhà cung cấp không được để trống.");
            if (string.IsNullOrWhiteSpace(supplier.Code)) supplier.Code = "NCC" + System.DateTime.Now.Ticks.ToString().Substring(10);
            return _repo.Insert(supplier);
        }

        public bool UpdateSupplier(Supplier supplier)
        {
            if (supplier.Id <= 0) throw new System.Exception("ID nhà cung cấp không hợp lệ.");
            if (string.IsNullOrWhiteSpace(supplier.Name)) throw new System.Exception("Tên nhà cung cấp không được để trống.");
            return _repo.Update(supplier);
        }

        public bool DeleteSupplier(int id)
        {
             return _repo.Delete(id);
        }

        public List<SupplierDebtLog> GetDebtLogs(int supplierId)
        {
            return _repo.GetDebtLogs(supplierId);
        }

        public List<SupplierDebtPayment> SearchDebtPayments(DateTime fromDate, DateTime toDate, string keyword)
        {
            return _repo.SearchDebtPayments(fromDate, toDate, keyword);
        }

        public bool CreateDebtPayment(int supplierId, decimal amount, int userId, string notes)
        {
            return _repo.CreateDebtPayment(supplierId, amount, userId, notes);
        }
    }
}
