using System;
using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Interfaces
{
    public interface ISaleTransactionService
    {
        Result<long> RecordSale(int shopProductId, decimal quantitySold, DateTime saleDate, decimal? unitPrice, string notes);
        Result<List<SaleTransaction>> GetSalesHistory(int shopProductId, int days);
        Result<List<SaleTransaction>> GetRecentSalesByShop(int shopId, int limit);
    }
}
