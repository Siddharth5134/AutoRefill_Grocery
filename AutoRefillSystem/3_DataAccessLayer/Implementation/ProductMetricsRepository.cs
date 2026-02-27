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
            /*
            string spName = "ars.SP_ProductMetrics_GetByShopProductID";
            var parameters = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            */

            string query = "SELECT * FROM ars.ProductMetrics WHERE IShopProductID = @IShopProductID";
            var parameters = new[] { new SqlParameter("@IShopProductID", shopProductId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                return MapRowToMetrics(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting product metrics", ex);
            }
        }

        public bool SaveMetrics(ProductMetrics metrics)
        {
            /*
            string spName = "ars.SP_ProductMetrics_Save";

            var parameters = new[]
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
            */

            string query = @"IF EXISTS (SELECT 1 FROM ars.ProductMetrics WHERE IShopProductID = @IShopProductID)
                            UPDATE ars.ProductMetrics SET DDAS_30 = @DDAS_30, DDAS_7 = @DDAS_7, DStdDev_30 = @DStdDev_30, 
                                   DTotalSold_30 = @DTotalSold_30, DTotalSold_7 = @DTotalSold_7, IStockoutDays_30 = @IStockoutDays_30, 
                                   VVelocityClass = @VVelocityClass, DForecastedDAS = @DForecastedDAS, IDataDaysAvailable = @IDataDaysAvailable, 
                                   DTLastCalculated = @DTLastCalculated, DTUpdatedDate = @DTUpdatedDate 
                            WHERE IShopProductID = @IShopProductID
                            ELSE
                            INSERT INTO ars.ProductMetrics (IShopProductID, IShopID, DDAS_30, DDAS_7, DStdDev_30, DTotalSold_30, DTotalSold_7, IStockoutDays_30, VVelocityClass, DForecastedDAS, IDataDaysAvailable, DTLastCalculated, DTUpdatedDate)
                            VALUES (@IShopProductID, @IShopID, @DDAS_30, @DDAS_7, @DStdDev_30, @DTotalSold_30, @DTotalSold_7, @IStockoutDays_30, @VVelocityClass, @DForecastedDAS, @IDataDaysAvailable, @DTLastCalculated, @DTUpdatedDate)";

            var parameters = new[]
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
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving product metrics", ex);
            }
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