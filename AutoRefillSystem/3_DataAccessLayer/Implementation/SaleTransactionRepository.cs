using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class SaleTransactionRepository : ISaleTransactionRepository
    {
        private readonly IDataConnection _dataConnection;

        public SaleTransactionRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null) throw new ArgumentNullException("dataConnection");
            _dataConnection = dataConnection;
        }

        public List<SaleTransaction> GetSalesHistory(int shopProductId, int days)
        {
            string spName = "ars.SP_GetSalesHistory";
            var parameters = new[]
            {
                new SqlParameter("@IShopProductID", shopProductId),
                new SqlParameter("@Days",           days)
            };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, parameters);
                var list = new List<SaleTransaction>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToSale(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting sales history: " + ex.Message, ex); }
        }

        public List<SaleTransaction> GetSalesByShop(int shopId, int limit)
        {
            string spName = "ars.SP_GetSalesByShop";
            var p = new[]
            {
                new SqlParameter("@IShopID", shopId),
                new SqlParameter("@Limit",   limit)
            };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<SaleTransaction>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToSale(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting sales: " + ex.Message, ex); }
        }

        public long RecordSale(SaleTransaction sale)
        {
            string spName = "ars.SP_RecordSale";
            var p = new[]
            {
                new SqlParameter("@IShopProductID",   sale.IShopProductID),
                new SqlParameter("@IShopID",          sale.IShopID),
                new SqlParameter("@IConsumerID",      sale.IConsumerID ?? (object)DBNull.Value),
                new SqlParameter("@DQuantitySold",    sale.DQuantitySold),
                new SqlParameter("@DSaleDate",        sale.DSaleDate),
                new SqlParameter("@DTEntryDateTime",  sale.DTEntryDateTime),
                new SqlParameter("@IDayOfWeek",       sale.IDayOfWeek),
                new SqlParameter("@IWeekNumber",      sale.IWeekNumber),
                new SqlParameter("@DUnitPrice",       sale.DUnitPrice ?? (object)DBNull.Value),
                new SqlParameter("@DStockAfterSale",  sale.DStockAfterSale),
                new SqlParameter("@VNotes",           sale.VNotes ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",    sale.DTCreatedDate)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt64(result) : 0L;
            }
            catch (Exception ex) { throw new Exception("Error recording sale via SP: " + ex.Message, ex); }
        }

        private SaleTransaction MapRowToSale(DataRow row)
        {
            return new SaleTransaction
            {
                ISaleID = (long)row["ISaleID"],
                IShopProductID = (int)row["IShopProductID"],
                IShopID = (int)row["IShopID"],
                IConsumerID = row["IConsumerID"] == DBNull.Value ? null : (int?)row["IConsumerID"],
                DQuantitySold = (decimal)row["DQuantitySold"],
                DSaleDate = (DateTime)row["DSaleDate"],
                DTEntryDateTime = (DateTime)row["DTEntryDateTime"],
                IDayOfWeek = (byte)row["IDayOfWeek"],
                IWeekNumber = (byte)row["IWeekNumber"],
                DUnitPrice = row["DUnitPrice"] == DBNull.Value ? null : (decimal?)row["DUnitPrice"],
                DStockAfterSale = (decimal)row["DStockAfterSale"],
                VNotes = row["VNotes"] == DBNull.Value ? null : (string)row["VNotes"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"]
            };
        }
    }
}