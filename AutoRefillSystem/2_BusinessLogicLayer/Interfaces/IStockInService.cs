using AutoRefillSystem.BusinessLogicLayer;
using AutoRefillSystem.DataAccessLayer.Models;
using System;
using System.Collections.Generic;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface IStockInService
    {
        Result<int> RecordStockIn(int shopProductId, int quantity, DateTime stockInDate, string notes);
        Result<List<StockIn>> GetStockInByShop(int shopId);
        Result<List<StockIn>> GetStockInByProduct(int shopProductId);
        Result<List<StockIn>> GetStockInByDateRange(int shopId, DateTime fromDate, DateTime toDate);
    }
}
