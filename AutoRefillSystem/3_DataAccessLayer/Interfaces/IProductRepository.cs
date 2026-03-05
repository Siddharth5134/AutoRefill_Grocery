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
        PagedResult<Product> GetProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId);
        List<Category> GetAllCategories();
        Category GetCategoryById(int categoryId);
        int CreateCategory(string categoryName);

        List<SubCategory> GetAllSubCategories();
        List<SubCategory> GetSubCategoriesByCategory(int categoryId);
        SubCategory GetSubCategoryById(int subCategoryId);

        // WRITE
        int CreateProduct(Product product);
        bool UpdateProduct(Product product);
        bool DeleteProduct(int productId);
        bool ProductExists(string productName, int? categoryId);
    }
}