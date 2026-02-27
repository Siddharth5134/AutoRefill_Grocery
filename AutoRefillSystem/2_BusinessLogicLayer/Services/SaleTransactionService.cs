using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class SaleTransactionService : ISaleTransactionService
    {
        private readonly ISaleTransactionRepository _saleRepo;
        private readonly IShopProductRepository _shopProductRepo;

        public SaleTransactionService(ISaleTransactionRepository saleRepo, IShopProductRepository shopProductRepo)
        {
            if (saleRepo == null) throw new ArgumentNullException("saleRepo");
            if (shopProductRepo == null) throw new ArgumentNullException("shopProductRepo");
            _saleRepo = saleRepo;
            _shopProductRepo = shopProductRepo;
        }

        public Result<long> RecordSale(int shopProductId, decimal quantitySold, DateTime saleDate, decimal? unitPrice, string notes)
        {
            try
            {
                if (shopProductId <= 0) return Result<long>.Failure("Invalid product link", 400);
                if (quantitySold <= 0) return Result<long>.Failure("Quantity sold must be > 0", 400);

                var sp = _shopProductRepo.GetShopProductById(shopProductId);
                if (sp == null) return Result<long>.Failure("Product not found in shop inventory", 404);

                if (sp.DCurrentStock < quantitySold)
                    return Result<long>.Failure("Insufficient stock. Current: " + sp.DCurrentStock.ToString("0.##"), 400);

                // Prepare sale record
                var sale = new SaleTransaction
                {
                    IShopProductID  = shopProductId,
                    IShopID         = sp.IShopID,
                    DQuantitySold   = quantitySold,
                    DSaleDate       = saleDate == default(DateTime) ? DateTime.Today : saleDate,
                    DTEntryDateTime = DateTime.Now,
                    DUnitPrice      = unitPrice ?? sp.DSellingPrice,
                    DStockAfterSale = sp.DCurrentStock - quantitySold,
                    VNotes          = notes,
                    DTCreatedDate   = DateTime.Now,
                    IDayOfWeek      = (byte)DateTime.Today.DayOfWeek,
                    IWeekNumber     = (byte)((DateTime.Today.DayOfYear / 7) + 1)
                };

                long id = _saleRepo.RecordSale(sale);
                if (id <= 0) return Result<long>.Failure("Failed to record database transaction", 500);

                // Update physical stock
                _shopProductRepo.UpdateCurrentStock(shopProductId, (int)sale.DStockAfterSale);

                return Result<long>.Success(id, 201);
            }
            catch (Exception ex)
            {
                return Result<long>.Error(ex, "Error recording sale transaction", 500);
            }
        }

        public Result<List<SaleTransaction>> GetSalesHistory(int shopProductId, int days)
        {
            try
            {
                var list = _saleRepo.GetSalesHistory(shopProductId, days);
                return Result<List<SaleTransaction>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<SaleTransaction>>.Error(ex, "Error getting sales history", 500);
            }
        }

        public Result<List<SaleTransaction>> GetRecentSalesByShop(int shopId, int limit)
        {
            try
            {
                var list = _saleRepo.GetSalesByShop(shopId, limit);
                return Result<List<SaleTransaction>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<SaleTransaction>>.Error(ex, "Error getting recent shop sales", 500);
            }
        }
    }
}
