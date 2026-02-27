using AutoRefillSystem.DataAccessLayer.Models;
using System;
using System.Collections.Generic;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IStockInRepository
    {
        int CreateStockIn(StockIn stockIn);
        StockIn GetStockInById(int stockInId);
        List<StockIn> GetStockInByShopProduct(int shopProductId);
        List<StockIn> GetStockInByShop(int shopId);           // all stock-ins for a shop
        List<StockIn> GetStockInByDateRange(int shopId, DateTime fromDate, DateTime toDate);
        bool DeleteStockIn(int stockInId);
        int GetTodayStockInCountByShop(int shopId);           // for dashboard
    }
}