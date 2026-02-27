using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class StockInRepository : IStockInRepository
    {
        private readonly IDataConnection _dataConnection;

        public StockInRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public int CreateStockIn(StockIn si)
        {
            /*
            string spName = "ars.SP_StockIn_Create";
            var p = new[]
            {
                new SqlParameter("@IShopProductID", si.IShopProductID),
                new SqlParameter("@IShopID",        si.IShopID),
                new SqlParameter("@IQuantityAdded", si.DQuantity), 
                new SqlParameter("@DTStockInDate",  si.DStockInDate),
                new SqlParameter("@VNotes",         si.VNotes ?? (object)DBNull.Value)
            };
            */

            string query = "INSERT INTO ars.StockIn (IShopProductID, IShopID, IQuantityAdded, DTStockInDate, VNotes) " +
                           "VALUES (@IShopProductID, @IShopID, @IQuantityAdded, @DTStockInDate, @VNotes); SELECT SCOPE_IDENTITY();";

            var p = new[]
            {
                new SqlParameter("@IShopProductID", si.IShopProductID),
                new SqlParameter("@IShopID",        si.IShopID),
                new SqlParameter("@IQuantityAdded", si.DQuantity), 
                new SqlParameter("@DTStockInDate",  si.DStockInDate),
                new SqlParameter("@VNotes",         si.VNotes ?? (object)DBNull.Value)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating stock-in record: " + ex.Message, ex); }
        }

        public StockIn GetStockInById(int stockInId)
        {
            /*
            string spName = "ars.SP_StockIn_GetByID";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };
            */

            string query = "SELECT si.*, p.VProductName FROM ars.StockIn si " +
                           "JOIN ars.ShopProduct sp ON si.IShopProductID = sp.IShopProductID " +
                           "JOIN ars.Product p ON sp.IProductID = p.IProductID " +
                           "WHERE si.IStockInID = @IStockInID";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by ID: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByShopProduct(int shopProductId)
        {
            /*
            string spName = "ars.SP_StockIn_GetByShopProduct";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            */

            string query = "SELECT * FROM ars.StockIn WHERE IShopProductID = @IShopProductID ORDER BY DTStockInDate DESC";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by product: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByShop(int shopId)
        {
            /*
            string spName = "ars.SP_StockIn_GetByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT si.*, p.VProductName FROM ars.StockIn si " +
                           "JOIN ars.ShopProduct sp ON si.IShopProductID = sp.IShopProductID " +
                           "JOIN ars.Product p ON sp.IProductID = p.IProductID " +
                           "WHERE si.IShopID = @IShopID ORDER BY si.DTStockInDate DESC";
            var p = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by shop: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByDateRange(int shopId, DateTime fromDate, DateTime toDate)
        {
            /*
            string spName = "ars.SP_StockIn_GetByDateRange";
            var p = new[]
            {
                new SqlParameter("@IShopID",   shopId),
                new SqlParameter("@FromDate",  fromDate),
                new SqlParameter("@ToDate",    toDate)
            };
            */

            string query = "SELECT si.*, p.VProductName FROM ars.StockIn si " +
                           "JOIN ars.ShopProduct sp ON si.IShopProductID = sp.IShopProductID " +
                           "JOIN ars.Product p ON sp.IProductID = p.IProductID " +
                           "WHERE si.IShopID = @IShopID AND si.DTStockInDate BETWEEN @FromDate AND @ToDate " +
                           "ORDER BY si.DTStockInDate DESC";

            var p = new[]
            {
                new SqlParameter("@IShopID",   shopId),
                new SqlParameter("@FromDate",  fromDate),
                new SqlParameter("@ToDate",    toDate)
            };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by date range: " + ex.Message, ex); }
        }

        public bool DeleteStockIn(int stockInId)
        {
            /*
            string spName = "ars.SP_StockIn_Delete";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };
            */

            string query = "DELETE FROM ars.StockIn WHERE IStockInID = @IStockInID";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting stock-in: " + ex.Message, ex); }
        }

        public int GetTodayStockInCountByShop(int shopId)
        {
            /*
            string spName = "ars.SP_StockIn_GetTodayCount";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT COUNT(*) FROM ars.StockIn WHERE IShopID = @IShopID AND CAST(DTStockInDate AS DATE) = CAST(GETDATE() AS DATE)";
            var p = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error counting today stock-in: " + ex.Message, ex); }
        }

        private StockIn MapRow(DataRow row)
        {
            return new StockIn
            {
                IStockInID      = (int)row["IStockInID"],
                IShopProductID  = (int)row["IShopProductID"],
                IShopID         = (int)row["IShopID"],
                DQuantity       = Convert.ToDecimal(row["IQuantityAdded"]), // Maps to DQuantity in model
                DStockInDate    = (DateTime)row["DTStockInDate"],
                VNotes          = row["VNotes"] == DBNull.Value ? null : (string)row["VNotes"],
                VProductName    = row.Table.Columns.Contains("VProductName") && row["VProductName"] != DBNull.Value
                                  ? (string)row["VProductName"] : null
            };
        }
    }
}