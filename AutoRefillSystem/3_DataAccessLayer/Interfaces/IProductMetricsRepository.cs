using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IProductMetricsRepository
    {
        ProductMetrics GetMetricsByShopProductId(int shopProductId);
        bool SaveMetrics(ProductMetrics metrics);
    }
}