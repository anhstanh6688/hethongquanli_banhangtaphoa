using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;

namespace GroceryStore.BLL.Services
{
    public class CategoryService
    {
        private CategoryRepository _repo;

        public CategoryService()
        {
            _repo = new CategoryRepository();
        }

        public List<Category> GetAllActive()
        {
            return _repo.GetAllActive();
        }

        public bool AddCategory(Category category)
        {
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new Exception("Tên nhóm hàng không được để trống.");
            return _repo.Insert(category);
        }

        public bool UpdateCategory(Category category)
        {
            if (category.Id <= 0)
                throw new Exception("ID nhóm hàng không hợp lệ.");
            if (string.IsNullOrWhiteSpace(category.Name))
                throw new Exception("Tên nhóm hàng không được để trống.");
            return _repo.Update(category);
        }

        public bool DeleteCategory(int id)
        {
            if (id <= 0)
                throw new Exception("ID nhóm hàng không hợp lệ.");
            return _repo.Delete(id);
        }
    }
}
