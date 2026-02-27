using System;
using System.Collections.Generic;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class StockInService : IStockInService
    {
        private readonly IStockInRepository _stockInRepository;
        private readonly IShopProductRepository _shopProductRepository;

        public StockInService(IStockInRepository stockInRepository,
                              IShopProductRepository shopProductRepository)
        {
            if (stockInRepository == null) throw new ArgumentNullException("stockInRepository");
            if (shopProductRepository == null) throw new ArgumentNullException("shopProductRepository");

            _stockInRepository     = stockInRepository;
            _shopProductRepository = shopProductRepository;
        }

        public Result<int> RecordStockIn(int shopProductId, int quantity, DateTime stockInDate, string notes)
        {
            try
            {
                if (shopProductId <= 0)
                    return Result<int>.Failure("Invalid product identification", 400);

                if (quantity <= 0)
                    return Result<int>.Failure("Quantity received must be greater than 0", 400);

                if (stockInDate == default(DateTime))
                    stockInDate = DateTime.Now;

                // Simple future date check (allowing for timezone variations within 1 day)
                if (stockInDate > DateTime.Now.AddDays(1))
                    return Result<int>.Failure("Stock-in date cannot be in the future beyond today", 400);

                // Verify the shop product exists and get its details
                var shopProduct = _shopProductRepository.GetShopProductById(shopProductId);
                if (shopProduct == null)
                    return Result<int>.Failure("The selected product mapping was not found in your shop inventory", 404);

                // Create stock-in record
                var stockIn = new StockIn
                {
                    IShopProductID = shopProductId,
                    IShopID        = shopProduct.IShopID, // Pass IShopID from shopProduct
                    DQuantity      = (decimal)quantity,
                    DStockInDate   = stockInDate,
                    VNotes         = notes
                };

                int newId = _stockInRepository.CreateStockIn(stockIn);
                if (newId <= 0)
                    return Result<int>.Failure("Failed to record the stock-in transaction in the database", 500);

                // Update current stock: add quantity to existing stock
                decimal newStock = shopProduct.DCurrentStock + quantity;
                _shopProductRepository.UpdateCurrentStock(shopProductId, (int)newStock);

                return Result<int>.Success(newId, 201);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "An unexpected error occurred while recording stock-in", 500);
            }
        }

        public Result<List<StockIn>> GetStockInByShop(int shopId)
        {
            try
            {
                var list = _stockInRepository.GetStockInByShop(shopId);
                return Result<List<StockIn>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<StockIn>>.Error(ex, "Error retrieving stock-in history for the shop", 500);
            }
        }

        public Result<List<StockIn>> GetStockInByProduct(int shopProductId)
        {
            try
            {
                var list = _stockInRepository.GetStockInByShopProduct(shopProductId);
                return Result<List<StockIn>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<StockIn>>.Error(ex, "Error retrieving stock-in history for the selected product", 500);
            }
        }

        public Result<List<StockIn>> GetStockInByDateRange(int shopId, DateTime fromDate, DateTime toDate)
        {
            try
            {
                if (fromDate > toDate)
                    return Result<List<StockIn>>.Failure("The start date must be before or equal to the end date", 400);

                var list = _stockInRepository.GetStockInByDateRange(shopId, fromDate, toDate);
                return Result<List<StockIn>>.Success(list, 200);
            }
            catch (Exception ex)
            {
                return Result<List<StockIn>>.Error(ex, "Error retrieving stock-in records for the specified date range", 500);
            }
        }
    }
}
