using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;
using AutoRefillSystem.ViewModels;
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
        Result<PagedResult<Product>> GetProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId = null);
        Result<PagedResult<ProductRowViewModel>> GetGroupedProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId = null);
        Result<List<Category>> GetAllCategories();
        Result<Category> GetCategoryById(int categoryId);
        Result<List<SubCategory>> GetSubCategoriesByCategory(int categoryId);

        // WRITE
        Result<int> CreateCategory(string categoryName, int userId);
        Result<int> CreateProduct(string productName, int? categoryId, int? subCategoryId, decimal defaultPrice, int userId, string packSize = null, string unit = null, string brand = null);
        Result<bool> UpdateProduct(int productId, string productName, int? categoryId, int? subCategoryId, decimal defaultPrice, int userId, string packSize = null, string unit = null, string brand = null);
        Result<bool> DeleteProduct(int productId);
    }
}