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

        public int CreateShopProduct(ShopProduct sp)
        {
            /*
            string spName = "ars.SP_ShopProduct_Create";
            var p = new[]
            {
                new SqlParameter("@IShopID",         sp.IShopID),
                new SqlParameter("@IProductID",      sp.IProductID),
                new SqlParameter("@ICurrentStock",   sp.DCurrentStock),
                new SqlParameter("@IReorderPoint",   sp.DReorderPoint),
                new SqlParameter("@IMinimumStock",   sp.IMinimumStock),
                new SqlParameter("@IMaximumStock",   sp.IMaximumStock)
            };
            */

            string query = "INSERT INTO ars.ShopProduct (IShopID, IProductID, ICurrentStock, IReorderPoint, IMinimumStock, IMaximumStock) " +
                           "VALUES (@IShopID, @IProductID, @ICurrentStock, @IReorderPoint, @IMinimumStock, @IMaximumStock); SELECT SCOPE_IDENTITY();";

            var p = new[]
            {
                new SqlParameter("@IShopID",         sp.IShopID),
                new SqlParameter("@IProductID",      sp.IProductID),
                new SqlParameter("@ICurrentStock",   sp.DCurrentStock),
                new SqlParameter("@IReorderPoint",   sp.DReorderPoint),
                new SqlParameter("@IMinimumStock",   sp.IMinimumStock),
                new SqlParameter("@IMaximumStock",   sp.IMaximumStock)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating shop product: " + ex.Message, ex); }
        }

        public ShopProduct GetShopProductById(int shopProductId)
        {
            /*
            string spName = "ars.SP_ShopProduct_GetByID";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            */

            string query = "SELECT sp.*, p.VProductName, c.VCategoryName as VCategory, p.DVDefaultUnitPrice " +
                           "FROM ars.ShopProduct sp JOIN ars.Product p ON sp.IProductID = p.IProductID " +
                           "LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID " +
                           "WHERE sp.IShopProductID = @IShopProductID";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting shop product by ID: " + ex.Message, ex); }
        }

        public List<ShopProduct> GetShopProductsByShopId(int shopId)
        {
            /*
            string spName = "ars.SP_ShopProduct_GetByShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT sp.*, p.VProductName, c.VCategoryName as VCategory, p.DVDefaultUnitPrice " +
                           "FROM ars.ShopProduct sp JOIN ars.Product p ON sp.IProductID = p.IProductID " +
                           "LEFT JOIN ars.Category c ON p.ICategoryID = c.ICategoryID " +
                           "WHERE sp.IShopID = @IShopID";
            var p = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                var list = new List<ShopProduct>();
                foreach (DataRow row in dt.Rows)
                    list.Add(MapRow(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting shop products by shop ID: " + ex.Message, ex); }
        }

        public ShopProduct GetByShopAndProduct(int shopId, int productId)
        {
            /*
            string spName = "ars.SP_ShopProduct_GetByShopAndProduct";
            var p = new[]
            {
                new SqlParameter("@IShopID",    shopId),
                new SqlParameter("@IProductID", productId)
            };
            */

            string query = "SELECT * FROM ars.ShopProduct WHERE IShopID = @IShopID AND IProductID = @IProductID";
            var p = new[]
            {
                new SqlParameter("@IShopID",    shopId),
                new SqlParameter("@IProductID", productId)
            };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error checking shop-product combination: " + ex.Message, ex); }
        }

        public bool UpdateCurrentStock(int shopProductId, int newStock)
        {
            /*
            string spName = "ars.SP_ShopProduct_UpdateCurrentStock";
            var p = new[]
            {
                new SqlParameter("@ICurrentStock",  newStock),
                new SqlParameter("@IShopProductID", shopProductId)
            };
            */

            string query = "UPDATE ars.ShopProduct SET ICurrentStock = @ICurrentStock WHERE IShopProductID = @IShopProductID";
            var p = new[]
            {
                new SqlParameter("@ICurrentStock",  newStock),
                new SqlParameter("@IShopProductID", shopProductId)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating current stock: " + ex.Message, ex); }
        }

        public bool UpdateShopProduct(ShopProduct sp)
        {
            /*
            string spName = "ars.SP_ShopProduct_Update";
            var p = new[]
            {
                new SqlParameter("@IShopProductID", sp.IShopProductID),
                new SqlParameter("@ICurrentStock",  sp.DCurrentStock),
                new SqlParameter("@IReorderPoint",  sp.DReorderPoint),
                new SqlParameter("@IMinimumStock",  sp.IMinimumStock),
                new SqlParameter("@IMaximumStock",  sp.IMaximumStock)
            };
            */

            string query = "UPDATE ars.ShopProduct SET ICurrentStock = @ICurrentStock, IReorderPoint = @IReorderPoint, " +
                           "IMinimumStock = @IMinimumStock, IMaximumStock = @IMaximumStock WHERE IShopProductID = @IShopProductID";

            var p = new[]
            {
                new SqlParameter("@IShopProductID", sp.IShopProductID),
                new SqlParameter("@ICurrentStock",  sp.DCurrentStock),
                new SqlParameter("@IReorderPoint",  sp.DReorderPoint),
                new SqlParameter("@IMinimumStock",  sp.IMinimumStock),
                new SqlParameter("@IMaximumStock",  sp.IMaximumStock)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating shop product: " + ex.Message, ex); }
        }

        public bool DeleteShopProduct(int shopProductId)
        {
            /*
            string spName = "ars.SP_ShopProduct_Delete";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };
            */

            string query = "DELETE FROM ars.ShopProduct WHERE IShopProductID = @IShopProductID";
            var p = new[] { new SqlParameter("@IShopProductID", shopProductId) };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting shop product: " + ex.Message, ex); }
        }

        public int GetTotalProductCountByShop(int shopId)
        {
            /*
            string spName = "ars.SP_ShopProduct_GetTotalCount";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT COUNT(*) FROM ars.ShopProduct WHERE IShopID = @IShopID";
            var p = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error counting shop products: " + ex.Message, ex); }
        }

        public int GetLowStockCountByShop(int shopId)
        {
            /*
            string spName = "ars.SP_ShopProduct_GetLowStockCount";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT COUNT(*) FROM ars.ShopProduct WHERE IShopID = @IShopID AND ICurrentStock <= IReorderPoint";
            var p = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error counting low stock items: " + ex.Message, ex); }
        }

        private ShopProduct MapRow(DataRow row)
        {
            return new ShopProduct
            {
                IShopProductID    = (int)row["IShopProductID"],
                IShopID           = (int)row["IShopID"],
                IProductID        = (int)row["IProductID"],
                DCurrentStock     = Convert.ToInt32(row["ICurrentStock"]),
                DReorderPoint     = Convert.ToInt32(row["IReorderPoint"]),
                IMinimumStock     = (int)row["IMinimumStock"],
                IMaximumStock     = (int)row["IMaximumStock"],
                // Navigation properties (from JOIN)
                VProductName      = row.Table.Columns.Contains("VProductName") && row["VProductName"] != DBNull.Value
                                    ? (string)row["VProductName"] : null,
                VCategory         = row.Table.Columns.Contains("VCategory") && row["VCategory"] != DBNull.Value
                                    ? (string)row["VCategory"] : null,
                DVDefaultUnitPrice = row.Table.Columns.Contains("DVDefaultUnitPrice") && row["DVDefaultUnitPrice"] != DBNull.Value
                                    ? (decimal)row["DVDefaultUnitPrice"] : 0
            };
        }
    }
}