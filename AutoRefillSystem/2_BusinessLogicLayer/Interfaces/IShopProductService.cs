using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;
using System.Collections.Generic;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IShopProductService
    {
        Result<int> AddProductToShop(int shopId, int productId, int initialStock,
                                     int reorderPoint, int minStock, int maxStock);
        Result<List<ShopProduct>> GetShopProducts(int shopId);
        Result<ShopProduct> GetShopProductById(int shopProductId);
        Result<bool> UpdateShopProduct(ShopProduct shopProduct);
        Result<bool> RemoveProductFromShop(int shopProductId);

        // Stats for dashboard
        Result<int> GetTotalProductCount(int shopId);
        Result<int> GetLowStockCount(int shopId);
    }
}
