using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IProductRepository
    {
        // READ
        Product GetProductById(int productId);
        List<Product> GetAllProducts();
        List<Product> SearchByName(string searchTerm);
        List<Product> GetByCategory(int categoryId);
        List<Category> GetAllCategories();
        Category GetCategoryById(int categoryId);
        int CreateCategory(string categoryName);

        // WRITE
        int CreateProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(int productId);
        bool ProductExists(string productName, int? categoryId);
    }
}