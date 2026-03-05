using AutoRefillSystem.DataAccessLayer.Models;
using System.Collections.Generic;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IShopProductRepository
    {
        int CreateShopProduct(ShopProduct shopProduct);
        ShopProduct GetShopProductById(int shopProductId);
        List<ShopProduct> GetShopProductsByShopId(int shopId);
        ShopProduct GetByShopAndProduct(int shopId, int productId); // check duplicates
        bool UpdateCurrentStock(int shopProductId, decimal newStock);
        bool UpdateShopProduct(ShopProduct shopProduct);
        bool DeleteShopProduct(int shopProductId);
        int GetTotalProductCountByShop(int shopId);  // for dashboard stats
        int GetLowStockCountByShop(int shopId);      // for dashboard stats
    }
}