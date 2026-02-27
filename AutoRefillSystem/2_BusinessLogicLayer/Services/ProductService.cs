using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public Result<List<Product>> GetAllProducts()
        {
            try
            {
                var products = _productRepository.GetAllProducts();
                return Result<List<Product>>.Success(products);
            }
            catch (Exception ex)
            {
                return Result<List<Product>>.Failure(ex.Message);
            }
        }

        public Result<Product> GetProductById(int productId)
        {
            try
            {
                var product = _productRepository.GetProductById(productId);
                if (product == null) return Result<Product>.Failure("Product not found");
                return Result<Product>.Success(product);
            }
            catch (Exception ex)
            {
                return Result<Product>.Failure(ex.Message);
            }
        }

        public Result<List<Product>> SearchProducts(string searchTerm)
        {
            try
            {
                var products = _productRepository.SearchByName(searchTerm);
                return Result<List<Product>>.Success(products);
            }
            catch (Exception ex)
            {
                return Result<List<Product>>.Failure(ex.Message);
            }
        }

        public Result<List<Product>> GetProductsByCategory(int categoryId)
        {
            try
            {
                var products = _productRepository.GetByCategory(categoryId);
                return Result<List<Product>>.Success(products);
            }
            catch (Exception ex)
            {
                return Result<List<Product>>.Failure(ex.Message);
            }
        }

        public Result<List<Category>> GetAllCategories()
        {
            try
            {
                var categories = _productRepository.GetAllCategories();
                return Result<List<Category>>.Success(categories);
            }
            catch (Exception ex)
            {
                return Result<List<Category>>.Failure(ex.Message);
            }
        }

        public Result<Category> GetCategoryById(int categoryId)
        {
            try
            {
                var category = _productRepository.GetCategoryById(categoryId);
                if (category == null) return Result<Category>.Failure("Category not found");
                return Result<Category>.Success(category);
            }
            catch (Exception ex)
            {
                return Result<Category>.Failure(ex.Message);
            }
        }

        public Result<int> CreateCategory(string categoryName, int userId)
        {
            if (string.IsNullOrWhiteSpace(categoryName))
                return Result<int>.Failure("Category name is required");

            try
            {
                int categoryId = _productRepository.CreateCategory(categoryName);
                // Note: If you want to track who created the category, you'd need to update the repository too.
                // For now, we focus on the Product foreign key which is the most likely blocker.
                return Result<int>.Success(categoryId);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure(ex.Message);
            }
        }

        public Result<int> CreateProduct(string productName, int? categoryId, decimal defaultPrice, int userId)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return Result<int>.Failure("Product name is required");

            if (defaultPrice < 0)
                return Result<int>.Failure("Default price cannot be negative");

            try
            {
                if (_productRepository.ProductExists(productName, categoryId))
                    return Result<int>.Failure("A product with this name already exists in this category");

                var product = new Product
                {
                    VProductName = productName,
                    ICategoryID = categoryId,
                    DVDefaultUnitPrice = defaultPrice,
                    BIsActive = true,
                    ICreatedBy = userId,
                    IUpdatedBy = userId
                };

                int productId = _productRepository.CreateProduct(product);
                return Result<int>.Success(productId);
            }
            catch (Exception ex)
            {
                return Result<int>.Failure(ex.Message);
            }
        }

        public Result<bool> UpdateProduct(int productId, string productName, int? categoryId, decimal defaultPrice, int userId)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return Result<bool>.Failure("Product name is required");

            try
            {
                var existing = _productRepository.GetProductById(productId);
                if (existing == null) return Result<bool>.Failure("Product not found");

                existing.VProductName = productName;
                existing.ICategoryID = categoryId;
                existing.DVDefaultUnitPrice = defaultPrice;
                existing.IUpdatedBy = userId;

                bool updated = _productRepository.UpdateProduct(existing);
                return Result<bool>.Success(updated);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure(ex.Message);
            }
        }

        public Result<bool> DeleteProduct(int productId)
        {
            try
            {
                bool deleted = _productRepository.DeleteProduct(productId);
                return Result<bool>.Success(deleted);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure(ex.Message);
            }
        }
    }
}