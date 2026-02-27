using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class ShopProductService : IShopProductService
    {
        private readonly IShopProductRepository _shopProductRepository;
        private readonly IProductRepository _productRepository;

        public ShopProductService(IShopProductRepository shopProductRepository,
                                  IProductRepository productRepository)
        {
            if (shopProductRepository == null) throw new ArgumentNullException("shopProductRepository");
            if (productRepository == null) throw new ArgumentNullException("productRepository");
            
            _shopProductRepository = shopProductRepository;
            _productRepository     = productRepository;
        }

        public Result<int> AddProductToShop(int shopId, int productId, int initialStock,
                                            int reorderPoint, int minStock, int maxStock)
        {
            try
            {
                // Validate inputs
                if (shopId <= 0)    return Result<int>.Failure("Invalid shop ID", 400);
                if (productId <= 0) return Result<int>.Failure("Invalid product ID", 400);
                if (initialStock < 0) return Result<int>.Failure("Stock cannot be negative", 400);
                if (reorderPoint < 0) return Result<int>.Failure("Reorder point cannot be negative", 400);
                if (minStock < 0)   return Result<int>.Failure("Minimum stock cannot be negative", 400);
                if (maxStock <= 0)  return Result<int>.Failure("Maximum stock must be greater than 0", 400);
                if (minStock > maxStock) return Result<int>.Failure("Minimum stock cannot exceed maximum stock", 400);

                // Check product exists in catalog
                var product = _productRepository.GetProductById(productId);
                if (product == null)
                    return Result<int>.Failure("Product not found in catalog", 404);

                // Check not already added to this shop
                var existing = _shopProductRepository.GetByShopAndProduct(shopId, productId);
                if (existing != null)
                    return Result<int>.Failure("This product is already in your shop inventory", 400);

                var shopProduct = new ShopProduct
                {
                    IShopID       = shopId,
                    IProductID    = productId,
                    DCurrentStock = initialStock,
                    DReorderPoint = reorderPoint,
                    IMinimumStock = minStock,
                    IMaximumStock = maxStock
                };

                int newId = _shopProductRepository.CreateShopProduct(shopProduct);
                if (newId <= 0)
                    return Result<int>.Failure("Failed to add product to shop in database", 500);

                return Result<int>.Success(newId, 201);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Error adding product to shop inventory", 500);
            }
        }

        public Result<List<ShopProduct>> GetShopProducts(int shopId)
        {
            try
            {
                var list = _shopProductRepository.GetShopProductsByShopId(shopId);
                return Result<List<ShopProduct>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<ShopProduct>>.Error(ex, "Error getting shop products", 500);
            }
        }

        public Result<ShopProduct> GetShopProductById(int shopProductId)
        {
            try
            {
                var sp = _shopProductRepository.GetShopProductById(shopProductId);
                if (sp == null) return Result<ShopProduct>.Failure("Shop product mapping not found", 404);
                return Result<ShopProduct>.Success(sp, 200);
            }
            catch (Exception ex)
            {
                return Result<ShopProduct>.Error(ex, "Error getting shop product", 500);
            }
        }

        public Result<bool> UpdateShopProduct(ShopProduct shopProduct)
        {
            try
            {
                if (shopProduct == null) return Result<bool>.Failure("No data provided to update", 400);
                bool ok = _shopProductRepository.UpdateShopProduct(shopProduct);
                if (!ok) return Result<bool>.Failure("Database update for shop product failed", 500);
                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex, "Error updating shop product configuration", 500);
            }
        }

        public Result<bool> RemoveProductFromShop(int shopProductId)
        {
            try
            {
                bool ok = _shopProductRepository.DeleteShopProduct(shopProductId);
                if (!ok) return Result<bool>.Failure("Removal from shop inventory failed", 500);
                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex, "Error removing product from shop inventory", 500);
            }
        }

        public Result<int> GetTotalProductCount(int shopId)
        {
            try
            {
                int count = _shopProductRepository.GetTotalProductCountByShop(shopId);
                return Result<int>.Success(count, 200);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Error counting shop inventory items", 500);
            }
        }

        public Result<int> GetLowStockCount(int shopId)
        {
            try
            {
                int count = _shopProductRepository.GetLowStockCountByShop(shopId);
                return Result<int>.Success(count, 200);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Error counting low stock inventory items", 500);
            }
        }
    }
}
