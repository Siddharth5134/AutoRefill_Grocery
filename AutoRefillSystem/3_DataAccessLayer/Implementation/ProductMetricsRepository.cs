using System;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class ProductMetricsRepository : IProductMetricsRepository
    {
        private readonly IDataConnection _dataConnection;

        public ProductMetricsRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null) throw new ArgumentNullException("dataConnection");
            _dataConnection = dataConnection;
        }

        public ProductMetrics GetMetricsByShopProductId(int shopProductId)
        {
            string spName = "ars.SP_GetMetricsByShopProductId";
            var parameters = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, parameters);
                return dt.Rows.Count == 0 ? null : MapRowToMetrics(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting metrics: " + ex.Message, ex); }
        }

        public bool SaveMetrics(ProductMetrics metrics)
        {
            string spName = "ars.SP_SaveMetrics";
            var p = new[]
            {
                new SqlParameter("@IShopProductID",    metrics.IShopProductID),
                new SqlParameter("@IShopID",           metrics.IShopID),
                new SqlParameter("@DDAS_30",           metrics.DDAS_30),
                new SqlParameter("@DDAS_7",            metrics.DDAS_7),
                new SqlParameter("@DStdDev_30",        metrics.DStdDev_30),
                new SqlParameter("@DTotalSold_30",     metrics.DTotalSold_30),
                new SqlParameter("@DTotalSold_7",      metrics.DTotalSold_7),
                new SqlParameter("@IStockoutDays_30",  metrics.IStockoutDays_30),
                new SqlParameter("@VVelocityClass",    metrics.VVelocityClass),
                new SqlParameter("@DForecastedDAS",    metrics.DForecastedDAS ?? (object)DBNull.Value),
                new SqlParameter("@IDataDaysAvailable",metrics.IDataDaysAvailable),
                new SqlParameter("@DTLastCalculated",  metrics.DTLastCalculated),
                new SqlParameter("@DTUpdatedDate",     (object)metrics.DTUpdatedDate ?? DBNull.Value)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error saving metrics via SP: " + ex.Message, ex); }
        }

        private ProductMetrics MapRowToMetrics(DataRow row)
        {
            return new ProductMetrics
            {
                IMetricID = (int)row["IMetricID"],
                IShopProductID = (int)row["IShopProductID"],
                IShopID = (int)row["IShopID"],
                DDAS_30 = (decimal)row["DDAS_30"],
                DDAS_7 = (decimal)row["DDAS_7"],
                DStdDev_30 = (decimal)row["DStdDev_30"],
                DTotalSold_30 = (decimal)row["DTotalSold_30"],
                DTotalSold_7 = (decimal)row["DTotalSold_7"],
                IStockoutDays_30 = (int)row["IStockoutDays_30"],
                VVelocityClass = (string)row["VVelocityClass"],
                DForecastedDAS = row["DForecastedDAS"] == DBNull.Value ? null : (decimal?)row["DForecastedDAS"],
                IDataDaysAvailable = (int)row["IDataDaysAvailable"],
                DTLastCalculated = (DateTime)row["DTLastCalculated"],
                DTUpdatedDate = row["DTUpdatedDate"] == DBNull.Value ? null : (DateTime?)row["DTUpdatedDate"]
            };
        }
    }
}