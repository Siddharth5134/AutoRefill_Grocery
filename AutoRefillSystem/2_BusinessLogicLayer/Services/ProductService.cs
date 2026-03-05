using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;
using AutoRefillSystem.ViewModels;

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

        public Result<PagedResult<ProductRowViewModel>> GetGroupedProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId = null)
        {
            try
            {
                // Fetch all items to ensure grouping works across the entire catalog (overcoming paging fragmentation)
                var rawProducts = _productRepository.GetAllProducts();
                
                // Filter first if search/category provided
                var filtered = rawProducts;
                if (!string.IsNullOrEmpty(search))
                {
                    search = search.ToLower();
                    filtered = filtered.FindAll(p => 
                        (p.VProductName != null && p.VProductName.ToLower().Contains(search)) || 
                        (p.VBrand != null && p.VBrand.ToLower().Contains(search)) ||
                        (p.VFlavor != null && p.VFlavor.ToLower().Contains(search)) ||
                        (p.VCategoryName != null && p.VCategoryName.ToLower().Contains(search)) ||
                        (p.VSubCategoryName != null && p.VSubCategoryName.ToLower().Contains(search)) ||
                        (p.VSubCategory != null && p.VSubCategory.ToLower().Contains(search)));
                }
                if (categoryId.HasValue)
                {
                    filtered = filtered.FindAll(p => p.ICategoryID == categoryId.Value);
                }
                if (subCategoryId.HasValue)
                {
                    filtered = filtered.FindAll(p => p.ISubCategoryID == subCategoryId.Value);
                }

                var tempGroups = new Dictionary<string, ProductRowViewModel>(StringComparer.OrdinalIgnoreCase);

                foreach (var p in filtered)
                {
                    string baseName = ExtractBaseName(p.VProductName, p.VPackSize);
                    string catIdStr = p.ICategoryID.HasValue ? p.ICategoryID.Value.ToString() : "0";
                    string key = (p.VBrand ?? "Generic") + "_" + catIdStr + "_" + baseName;

                    if (!tempGroups.ContainsKey(key))
                    {
                        tempGroups[key] = new ProductRowViewModel
                        {
                            IProductID = p.IProductID,
                            VProductName = baseName,
                            VBrand = p.VBrand,
                            VCategoryName = p.VCategoryName,
                            VSubCategoryName = p.VSubCategoryName,
                            VSubCategory = p.VSubCategoryName ?? p.VSubCategory,
                            DVDefaultUnitPrice = p.DVDefaultUnitPrice,
                            VUnit = p.VUnit,
                            VPackSize = p.VPackSize
                        };
                    }

                    // Add as variation
                    tempGroups[key].Variations.Add(new ProductVariationViewModel
                    {
                        IProductID = p.IProductID,
                        VPackSize = p.VPackSize ?? ExtractPackSize(p.VProductName),
                        VUnit = p.VUnit,
                        DVDefaultUnitPrice = p.DVDefaultUnitPrice,
                        VBrand = p.VBrand,
                        VSubCategory = p.VSubCategory
                    });
                }

                var groupedList = new List<ProductRowViewModel>(tempGroups.Values);
                
                // Paging on the GROUPED list
                int totalCount = groupedList.Count;
                var items = new List<ProductRowViewModel>();
                if (totalCount > 0)
                {
                    int skip = (pageNumber - 1) * pageSize;
                    items = new List<ProductRowViewModel>();
                    for (int i = skip; i < skip + pageSize && i < totalCount; i++)
                    {
                        var row = groupedList[i];
                        // If only one variation, we don't need the toggle
                        if (row.Variations.Count == 1)
                        {
                            row.Variations.Clear();
                        }
                        items.Add(row);
                    }
                }

                var pagedResult = new PagedResult<ProductRowViewModel>(items, totalCount, pageNumber, pageSize);
                return Result<PagedResult<ProductRowViewModel>>.Success(pagedResult);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<ProductRowViewModel>>.Failure(ex.Message);
            }
        }

        private string ExtractBaseName(string name, string packSize)
        {
            if (string.IsNullOrEmpty(name)) return "";
            
            // 1. If packSize is explicitly provided in DB and is at the end of the name, strip it
            if (!string.IsNullOrEmpty(packSize) && name.EndsWith(packSize, StringComparison.OrdinalIgnoreCase))
            {
                name = name.Substring(0, name.Length - packSize.Length).Trim(' ', '-', '(', ')', ',');
            }

            // 2. Aggressive regex to strip common units and patterns at the END of the string
            // Patterns: " 500ml", " (500ml)", "-500ml", " 24 units", etc.
            var unitRegex = @"(?:\s*[\(\-\s,]\s*)?\d+(?:\.?\d+)?\s*(?:ml|l|g|kg|pcs|units|pkt|pk|oz|caps|tabs|tab|sachets|mtr|mt|ltr|gm|count|can|bottle|tin|pack)\.?\s*\)?$";
            var match = System.Text.RegularExpressions.Regex.Match(name, unitRegex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            
            if (match.Success)
            {
                return name.Substring(0, match.Index).Trim(' ', '-', '(', ')', ',');
            }

            return name.Trim(' ', '-', '(', ')', ',');
        }

        private string ExtractPackSize(string name)
        {
            if (string.IsNullOrEmpty(name)) return "Standard";
            
            var unitRegex = @"\d+(?:\.?\d+)?\s*(?:ml|l|g|kg|pcs|units|pkt|pk|oz|caps|tabs|tab|sachets|mtr|mt|ltr|gm|count|can|bottle|tin|pack)\.?\s*\)?$";
            var match = System.Text.RegularExpressions.Regex.Match(name, unitRegex, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            
            if (match.Success)
            {
                return match.Value.Trim('(', ')', '-', ' ', ',');
            }

            return "Standard";
        }

        public Result<PagedResult<Product>> GetProductsPaged(int pageNumber, int pageSize, string search, int? categoryId, int? subCategoryId = null)
        {
            try
            {
                var result = _productRepository.GetProductsPaged(pageNumber, pageSize, search, categoryId, subCategoryId);
                return Result<PagedResult<Product>>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PagedResult<Product>>.Failure(ex.Message);
            }
        }

        public Result<List<SubCategory>> GetSubCategoriesByCategory(int categoryId)
        {
            try
            {
                var list = _productRepository.GetSubCategoriesByCategory(categoryId);
                return Result<List<SubCategory>>.Success(list);
            }
            catch (Exception ex)
            {
                return Result<List<SubCategory>>.Failure(ex.Message);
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

        public Result<int> CreateProduct(string productName, int? categoryId, int? subCategoryId, decimal defaultPrice, int userId, string packSize = null, string unit = null, string brand = null)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return Result<int>.Failure("Product name is required");

            if (defaultPrice < 0)
                return Result<int>.Failure("Default price cannot be negative");

            try
            {
                string subCategoryName = null;
                if (subCategoryId.HasValue)
                {
                    var sc = _productRepository.GetSubCategoryById(subCategoryId.Value);
                    if (sc != null) subCategoryName = sc.VSubCategoryName;
                }

                var product = new Product
                {
                    VProductName = productName,
                    ICategoryID = categoryId,
                    VSubCategory = subCategoryName, // Save name!
                    VBrand = brand,
                    VPackSize = packSize,
                    VUnit = string.IsNullOrEmpty(unit) ? "PCS" : unit,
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

        public Result<bool> UpdateProduct(int productId, string productName, int? categoryId, int? subCategoryId, decimal defaultPrice, int userId, string packSize = null, string unit = null, string brand = null)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return Result<bool>.Failure("Product name is required");

            try
            {
                var existing = _productRepository.GetProductById(productId);
                if (existing == null) return Result<bool>.Failure("Product not found");

                existing.VProductName = productName;
                existing.ICategoryID = categoryId;
                
                if (subCategoryId.HasValue)
                {
                    var sc = _productRepository.GetSubCategoryById(subCategoryId.Value);
                    if (sc != null) existing.VSubCategory = sc.VSubCategoryName;
                }
                else { existing.VSubCategory = null; }

                existing.VBrand = brand;
                existing.VPackSize = packSize;
                existing.VUnit = string.IsNullOrEmpty(unit) ? "PCS" : unit;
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