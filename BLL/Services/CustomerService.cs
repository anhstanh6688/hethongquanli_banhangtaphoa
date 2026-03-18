using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class CustomerService
    {
        private CustomerRepository _repo;

        public CustomerService()
        {
            _repo = new CustomerRepository();
        }

        public List<Customer> GetAll()
        {
            return _repo.GetAllActive();
        }

        public List<Customer> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _repo.GetAllActive();
            return _repo.Search(keyword.Trim());
        }

        public bool AddCustomer(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new System.Exception("Tên khách hàng không được để trống.");
            if (string.IsNullOrWhiteSpace(customer.Code)) customer.Code = "KH" + System.DateTime.Now.Ticks.ToString().Substring(10);
            return _repo.Insert(customer);
        }

        public bool UpdateCustomer(Customer customer)
        {
            if (customer.Id <= 0) throw new System.Exception("ID khách hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(customer.Name)) throw new System.Exception("Tên khách hàng không được để trống.");
            return _repo.Update(customer);
        }

        public bool DeleteCustomer(int id)
        {
             return _repo.Delete(id);
        }

        public List<CustomerDebtLog> GetDebtLogs(int customerId)
        {
            return _repo.GetDebtLogs(customerId);
        }

        public List<CustomerDebtPayment> SearchDebtPayments(DateTime fromDate, DateTime toDate, string keyword)
        {
            return _repo.SearchDebtPayments(fromDate, toDate, keyword);
        }

        public bool CreateDebtPayment(int customerId, decimal amount, int userId, string notes)
        {
            return _repo.CreateDebtPayment(customerId, amount, userId, notes);
        }
    }
}
