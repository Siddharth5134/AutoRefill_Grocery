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
            string spName = "ars.SP_CreateStockIn";
            var p = new[]
            {
                new SqlParameter("@IShopProductID", si.IShopProductID),
                new SqlParameter("@IShopID",          si.IShopID),
                new SqlParameter("@DQuantity",         si.DQuantity), 
                new SqlParameter("@DStockInDate",      si.DStockInDate),
                new SqlParameter("@VNotes",           si.VNotes ?? (object)DBNull.Value)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating stock-in: " + ex.Message, ex); }
        }

        public StockIn GetStockInById(int stockInId)
        {
            string spName = "ars.SP_GetStockInById";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByShopProduct(int shopProductId)
        {
            string spName = "ars.SP_GetStockInByShopProduct";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by product: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByShop(int shopId)
        {
            string spName = "ars.SP_GetStockInByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by shop: " + ex.Message, ex); }
        }

        public List<StockIn> GetStockInByDateRange(int shopId, DateTime fromDate, DateTime toDate)
        {
            string spName = "ars.SP_GetStockInByDateRange";
            var p = new[]
            {
                new SqlParameter("@IShopID",   shopId),
                new SqlParameter("@FromDate",  fromDate),
                new SqlParameter("@ToDate",    toDate)
            };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<StockIn>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting stock-in by date range: " + ex.Message, ex); }
        }

        public bool DeleteStockIn(int stockInId)
        {
            string spName = "ars.SP_DeleteStockIn";
            var p = new[] { new SqlParameter("@IStockInID", stockInId) };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting stock-in: " + ex.Message, ex); }
        }

        public int GetTodayStockInCountByShop(int shopId)
        {
            string spName = "ars.SP_GetTodayStockInCountByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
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
                DQuantity       = (decimal)row["DQuantity"],
                DStockInDate    = (DateTime)row["DStockInDate"],
                VNotes          = row["VNotes"] == DBNull.Value ? null : (string)row["VNotes"],
                VProductName    = row.Table.Columns.Contains("VProductName") && row["VProductName"] != DBNull.Value
                                  ? (string)row["VProductName"] : null
            };
        }
    }
}