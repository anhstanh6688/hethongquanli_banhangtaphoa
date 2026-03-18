using System.Collections.Generic;
using GroceryStore.DTO;
using GroceryStore.DAL.Repositories;

namespace GroceryStore.BLL.Services
{
    public class ProductService
    {
        private ProductRepository _productRepo;
        
        public ProductService()
        {
            _productRepo = new ProductRepository();
        }

        public List<Product> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return _productRepo.GetAll();
            }
            return _productRepo.SearchProducts(keyword.Trim());
        }

        public Product GetProductByCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return null;
            return _productRepo.GetByCodeOrBarcode(code.Trim());
        }

        public bool AddProduct(Product product)
        {
            if (string.IsNullOrWhiteSpace(product.Code) || string.IsNullOrWhiteSpace(product.Name))
                throw new System.Exception("Mã và Tên sản phẩm không được để trống.");
            
            var exist = _productRepo.GetByCodeOrBarcode(product.Code);
            if (exist != null) throw new System.Exception("Mã sản phẩm đã tồn tại.");

            return _productRepo.Insert(product);
        }

        public bool UpdateProduct(Product product)
        {
            if (product.Id <= 0) throw new System.Exception("ID sản phẩm không hợp lệ.");
            if (string.IsNullOrWhiteSpace(product.Code) || string.IsNullOrWhiteSpace(product.Name))
                throw new System.Exception("Mã và Tên sản phẩm không được để trống.");
            
            return _productRepo.Update(product);
        }

        public bool DeleteProduct(int id)
        {
             if (id <= 0) throw new System.Exception("ID sản phẩm không hợp lệ.");
             return _productRepo.Delete(id);
        }

        public bool CheckStockAvailable(int productId, decimal requestQuantity, bool allowNegativeStock = false)
        {
            if (allowNegativeStock) return true;
            
            var product = _productRepo.GetById(productId);
            if (product != null && product.StockQuantity >= requestQuantity)
            {
                return true;
            }
            return false;
        }
    }
}
