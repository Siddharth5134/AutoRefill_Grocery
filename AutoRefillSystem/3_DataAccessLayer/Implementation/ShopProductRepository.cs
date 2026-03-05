using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class ShopProductRepository : IShopProductRepository
    {
        private readonly IDataConnection _dataConnection;

        public ShopProductRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public int CreateShopProduct(ShopProduct shopProduct)
        {
            string spName = "ars.SP_CreateShopProduct";
            var p = new[]
            {
                new SqlParameter("@IShopID",       shopProduct.IShopID),
                new SqlParameter("@IProductID",    shopProduct.IProductID),
                new SqlParameter("@DCurrentStock", shopProduct.DCurrentStock),
                new SqlParameter("@DReorderPoint", shopProduct.DReorderPoint),
                new SqlParameter("@IMinimumStock", shopProduct.IMinimumStock),
                new SqlParameter("@IMaximumStock", shopProduct.IMaximumStock)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating shop product: " + ex.Message, ex); }
        }

        public ShopProduct GetShopProductById(int shopProductId)
        {
            string spName = "ars.SP_GetShopProductById";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting shop product: " + ex.Message, ex); }
        }

        public List<ShopProduct> GetShopProductsByShopId(int shopId)
        {
            string spName = "ars.SP_GetShopProductsByShopId";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<ShopProduct>();
                foreach (DataRow row in dt.Rows) list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting shop products: " + ex.Message, ex); }
        }

        public ShopProduct GetByShopAndProduct(int shopId, int productId)
        {
            string spName = "ars.SP_GetByShopAndProduct";
            var p = new[]
            {
                new SqlParameter("@IShopID",    shopId),
                new SqlParameter("@IProductID", productId)
            };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error checking shop product: " + ex.Message, ex); }
        }

        public bool UpdateCurrentStock(int shopProductId, decimal newStock)
        {
            string spName = "ars.SP_UpdateCurrentStock";
            var p = new[]
            {
                new SqlParameter("@IShopProductID", shopProductId),
                new SqlParameter("@DCurrentStock",  newStock)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating stock: " + ex.Message, ex); }
        }

        public bool UpdateShopProduct(ShopProduct sp)
        {
            string spName = "ars.SP_UpdateShopProduct";
            var p = new[]
            {
                new SqlParameter("@IShopProductID", sp.IShopProductID),
                new SqlParameter("@DCurrentStock",  sp.DCurrentStock),
                new SqlParameter("@DReorderPoint",  sp.DReorderPoint),
                new SqlParameter("@IMinimumStock",  sp.IMinimumStock),
                new SqlParameter("@IMaximumStock",  sp.IMaximumStock)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating shop product: " + ex.Message, ex); }
        }

        public bool DeleteShopProduct(int shopProductId)
        {
            string spName = "ars.SP_DeleteShopProduct";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting shop product: " + ex.Message, ex); }
        }

        public int GetTotalProductCountByShop(int shopId)
        {
            string spName = "ars.SP_GetTotalProductCountByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error getting total count: " + ex.Message, ex); }
        }

        public int GetLowStockCountByShop(int shopId)
        {
            string spName = "ars.SP_GetLowStockCountByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error getting low stock count: " + ex.Message, ex); }
        }

        private ShopProduct MapRow(DataRow row)
        {
            return new ShopProduct
            {
                IShopProductID = (int)row["IShopProductID"],
                IShopID = (int)row["IShopID"],
                IProductID = (int)row["IProductID"],
                DCurrentStock = (decimal)row["DCurrentStock"],
                DReorderPoint = (decimal)row["DReorderPoint"],
                IMinimumStock = (int)row["IMinimumStock"],
                IMaximumStock = (int)row["IMaximumStock"],
                VProductName = row.Table.Columns.Contains("VProductName") && row["VProductName"] != DBNull.Value ? (string)row["VProductName"] : null,
                VCategory = row.Table.Columns.Contains("VCategory") && row["VCategory"] != DBNull.Value ? (string)row["VCategory"] : null,
                DVDefaultUnitPrice = row.Table.Columns.Contains("DVDefaultUnitPrice") && row["DVDefaultUnitPrice"] != DBNull.Value ? (decimal)row["DVDefaultUnitPrice"] : 0
            };
        }
    }
}