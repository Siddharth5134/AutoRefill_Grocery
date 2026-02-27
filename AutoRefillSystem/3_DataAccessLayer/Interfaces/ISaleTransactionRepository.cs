using System.Collections.Generic;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface ISaleTransactionRepository
    {
        long RecordSale(SaleTransaction sale);
        List<SaleTransaction> GetSalesHistory(int shopProductId, int days);
        List<SaleTransaction> GetSalesByShop(int shopId, int limit);
    }
}