using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class ShopRepository : IShopRepository
    {
        private readonly IDataConnection _dataConnection;

        public ShopRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public int CreateShop(Shop shop)
        {
            string spName = "ars.SP_CreateShop";
            var p = new[]
            {
                new SqlParameter("@VShopName",    shop.VShopName),
                new SqlParameter("@VOwnerName",   shop.VOwnerName),
                new SqlParameter("@VEmail",       shop.VEmail),
                new SqlParameter("@VPassword",    shop.VPassword),
                new SqlParameter("@VAddress",     shop.VAddress),
                new SqlParameter("@VCity",        shop.VCity),
                new SqlParameter("@VPhone",       shop.VPhone),
                new SqlParameter("@VGSTNumber",   shop.VGSTNumber ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",shop.DTCreatedDate),
                new SqlParameter("@DTUpdatedDate",shop.DTUpdatedDate),
                new SqlParameter("@BIsActive",    shop.BIsActive)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating shop: " + ex.Message, ex); }
        }

        public Shop GetShopById(int shopId)
        {
            string spName = "ars.SP_GetShopById";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting shop by ID: " + ex.Message, ex); }
        }

        public Shop GetShopByEmail(string email)
        {
            string spName = "ars.SP_GetShopByEmail";
            var p = new[] { new SqlParameter("@VEmail", email) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting shop by email: " + ex.Message, ex); }
        }

        public bool UpdateShop(Shop shop)
        {
            string spName = "ars.SP_UpdateShop";
            var p = new[]
            {
                new SqlParameter("@IShopID",      shop.IShopID),
                new SqlParameter("@VShopName",    shop.VShopName),
                new SqlParameter("@VOwnerName",   shop.VOwnerName),
                new SqlParameter("@VEmail",       shop.VEmail),
                new SqlParameter("@VPassword",    shop.VPassword),
                new SqlParameter("@VAddress",     shop.VAddress),
                new SqlParameter("@VCity",        shop.VCity),
                new SqlParameter("@VPhone",       shop.VPhone),
                new SqlParameter("@VGSTNumber",   shop.VGSTNumber ?? (object)DBNull.Value),
                new SqlParameter("@BIsActive",    shop.BIsActive),
                new SqlParameter("@DTUpdatedDate",DateTime.Now)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating shop: " + ex.Message, ex); }
        }

        public bool DeleteShop(int shopId)
        {
            string spName = "ars.SP_DeleteShop";
            var p = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting shop: " + ex.Message, ex); }
        }

        public bool UpdateShopPassword(int shopId, string passwordHash)
        {
            string spName = "ars.SP_UpdateShopPassword";
            var p = new []
            {
                new SqlParameter("@IShopID", shopId),
                new SqlParameter("@VPassword", passwordHash)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating shop password: " + ex.Message, ex); }
        }

        public List<Shop> GetAllShops()
        {
            string spName = "ars.SP_GetAllShops";
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName);
                var list = new List<Shop>();
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(MapRow(dr));
                }
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting all shops: " + ex.Message, ex); }
        }

        public PagedResult<Shop> GetShopsPaged(int pageNumber, int pageSize, string search)
        {
            string spName = "ars.SP_GetShopsPaged";
            var p = new []
            {
                new SqlParameter("@PageNumber", pageNumber),
                new SqlParameter("@PageSize",   pageSize),
                new SqlParameter("@SearchTerm", (object)search ?? DBNull.Value)
            };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                var list = new List<Shop>();
                int totalCount = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    list.Add(MapRow(dr));
                    if (totalCount == 0 && dr.Table.Columns.Contains("TotalCount"))
                    {
                        totalCount = Convert.ToInt32(dr["TotalCount"]);
                    }
                }
                return new PagedResult<Shop>(list, totalCount, pageNumber, pageSize);
            }
            catch (Exception ex) { throw new Exception("Error getting paged shops: " + ex.Message, ex); }
        }

        private Shop MapRow(DataRow row)
        {
            return new Shop
            {
                IShopID = (int)row["IShopID"],
                VShopName = row["VShopName"] == DBNull.Value ? null : (string)row["VShopName"],
                VOwnerName = row["VOwnerName"] == DBNull.Value ? null : (string)row["VOwnerName"],
                VEmail = row["VEmail"] == DBNull.Value ? null : (string)row["VEmail"],
                VPassword = row["VPassword"] == DBNull.Value ? null : (string)row["VPassword"],
                VAddress = row["VAddress"] == DBNull.Value ? null : (string)row["VAddress"],
                VCity = row["VCity"] == DBNull.Value ? null : (string)row["VCity"],
                VPhone = row["VPhone"] == DBNull.Value ? null : (string)row["VPhone"],
                VGSTNumber = row["VGSTNumber"] == DBNull.Value ? null : (string)row["VGSTNumber"],
                DTCreatedDate = row["DTCreatedDate"] == DBNull.Value ? DateTime.Now : (DateTime)row["DTCreatedDate"],
                DTUpdatedDate = row["DTUpdatedDate"] == DBNull.Value ? DateTime.Now : (DateTime)row["DTUpdatedDate"],
                BIsActive = row["BIsActive"] != DBNull.Value && (bool)row["BIsActive"]
            };
        }
    }
}