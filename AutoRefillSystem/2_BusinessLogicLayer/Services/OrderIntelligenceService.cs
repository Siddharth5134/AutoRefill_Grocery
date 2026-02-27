using System;
using System.Collections.Generic;
using System.Linq;
using AutoRefillSystem.BusinessLogicLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.BusinessLogicLayer.Services
{
    public class OrderIntelligenceService : IOrderIntelligenceService
    {
        private readonly ISaleTransactionRepository _saleRepo;
        private readonly IShopProductRepository _shopProductRepo;
        private readonly IProductMetricsRepository _metricsRepo;
        private readonly IPurchaseOrderRepository _poRepo;

        public OrderIntelligenceService(ISaleTransactionRepository saleRepo,
                                       IShopProductRepository shopProductRepo,
                                       IProductMetricsRepository metricsRepo,
                                       IPurchaseOrderRepository poRepo)
        {
            _saleRepo = saleRepo;
            _shopProductRepo = shopProductRepo;
            _metricsRepo = metricsRepo;
            _poRepo = poRepo;
        }

        public Result<bool> RecalculateMetrics(int shopProductId)
        {
            try
            {
                var sp = _shopProductRepo.GetShopProductById(shopProductId);
                if (sp == null) return Result<bool>.Failure("Shop product not found", 404);

                var sales = _saleRepo.GetSalesHistory(shopProductId, 30);
                
                decimal totalSold30 = sales.Sum(s => s.DQuantitySold);
                decimal das30 = totalSold30 / 30m;
                
                decimal totalSold7 = sales.Where(s => s.DSaleDate >= DateTime.Today.AddDays(-7)).Sum(s => s.DQuantitySold);
                decimal das7 = totalSold7 / 7m;

                // Weighted DAS (FR-409)
                decimal weightedDAS = (0.7m * das7) + (0.3m * das30);

                var dailyGroups = sales.GroupBy(s => s.DSaleDate.Date)
                                      .Select(g => new { Date = g.Key, Qty = g.Sum(s => s.DQuantitySold) })
                                      .ToList();
                
                double mean = (double)weightedDAS;
                double sumSqDiff = 0;
                
                for (int i = 0; i < 30; i++)
                {
                    var date = DateTime.Today.AddDays(-i);
                    var daySale = dailyGroups.FirstOrDefault(dg => dg.Date == date.Date);
                    double val = daySale != null ? (double)daySale.Qty : 0;
                    sumSqDiff += Math.Pow(val - mean, 2);
                }
                decimal stdDev = (decimal)Math.Sqrt(sumSqDiff / 30.0);

                decimal safetyStock = 1.65m * stdDev * (decimal)Math.Sqrt(sp.ILeadTimeDays);
                decimal reorderPoint = (weightedDAS * sp.ILeadTimeDays) + safetyStock;

                sp.DSafetyStock = safetyStock;
                sp.DReorderPoint = reorderPoint;
                
                string velocity = "C";
                if (weightedDAS > 5) velocity = "A";
                else if (weightedDAS > 1) velocity = "B";

                _shopProductRepo.UpdateShopProduct(sp);

                var metrics = new ProductMetrics
                {
                    IShopProductID = shopProductId,
                    IShopID = sp.IShopID,
                    DDAS_30 = das30,
                    DDAS_7 = das7,
                    DStdDev_30 = stdDev,
                    DTotalSold_30 = totalSold30,
                    DTotalSold_7 = totalSold7,
                    VVelocityClass = velocity,
                    IDataDaysAvailable = sales.Count > 0 ? (DateTime.Today - sales.Min(s => s.DSaleDate)).Days + 1 : 0,
                    DTLastCalculated = DateTime.Now
                };
                _metricsRepo.SaveMetrics(metrics);

                return Result<bool>.Success(true, 200);
            }
            catch (Exception ex)
            {
                return Result<bool>.Error(ex, "Recalculation failed", 500);
            }
        }

        public Result<int> RecalculateAllForShop(int shopId)
        {
            try
            {
                var products = _shopProductRepo.GetShopProductsByShopId(shopId);
                int count = 0;
                foreach (var p in products)
                {
                    var res = RecalculateMetrics(p.IShopProductID);
                    if (res.IsSuccess) count++;
                }
                return Result<int>.Success(count, 200);
            }
            catch (Exception ex)
            {
                return Result<int>.Error(ex, "Bulk recalculation failed", 500);
            }
        }

        public Result<int> GenerateDraftOrders(int shopId)
        {
            return Result<int>.Success(0, 200);
        }
    }
}
