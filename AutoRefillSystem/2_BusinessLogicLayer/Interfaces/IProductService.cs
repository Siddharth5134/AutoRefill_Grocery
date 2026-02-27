using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;
using System.Collections.Generic;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IProductService
    {
        // READ
        Result<List<Product>> GetAllProducts();
        Result<Product> GetProductById(int productId);
        Result<List<Product>> SearchProducts(string searchTerm);
        Result<List<Product>> GetProductsByCategory(int categoryId);
        Result<List<Category>> GetAllCategories();
        Result<Category> GetCategoryById(int categoryId);

        // WRITE
        Result<int> CreateCategory(string categoryName, int userId);
        Result<int> CreateProduct(string productName, int? categoryId, decimal defaultPrice, int userId);
        Result<bool> UpdateProduct(int productId, string productName, int? categoryId, decimal defaultPrice, int userId);
        Result<bool> DeleteProduct(int productId);
    }
}