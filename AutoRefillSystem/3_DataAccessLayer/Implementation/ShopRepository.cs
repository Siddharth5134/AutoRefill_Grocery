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
            if (shop == null) throw new ArgumentNullException("shop");

            /*
            string spName = "ars.SP_Shop_Create";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@VShopName",      shop.VShopName),
                new SqlParameter("@VOwnerName",     shop.VOwnerName   != null ? (object)shop.VOwnerName : (object)DBNull.Value),
                new SqlParameter("@VEmail",         shop.VEmail),
                new SqlParameter("@VPassword",      shop.VPassword),
                new SqlParameter("@VAddress",       shop.VAddress     != null ? (object)shop.VAddress : (object)DBNull.Value),
                new SqlParameter("@VCity",          shop.VCity        != null ? (object)shop.VCity : (object)DBNull.Value),
                new SqlParameter("@VPhone",         shop.VPhone       != null ? (object)shop.VPhone : (object)DBNull.Value),
                new SqlParameter("@VGSTNumber",     shop.VGSTNumber   != null ? (object)shop.VGSTNumber : (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",  DateTime.Now),
                new SqlParameter("@DTUpdatedDate",  DateTime.Now),
                new SqlParameter("@BIsActive",      true)
            };
            */

            string query = "INSERT INTO ars.Shop (VShopName, VOwnerName, VEmail, VPassword, VAddress, VCity, VPhone, VGSTNumber, DTCreatedDate, DTUpdatedDate, BIsActive) " +
                           "VALUES (@VShopName, @VOwnerName, @VEmail, @VPassword, @VAddress, @VCity, @VPhone, @VGSTNumber, @DTCreatedDate, @DTUpdatedDate, @BIsActive); SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@VShopName",      shop.VShopName),
                new SqlParameter("@VOwnerName",     shop.VOwnerName   != null ? (object)shop.VOwnerName : (object)DBNull.Value),
                new SqlParameter("@VEmail",         shop.VEmail),
                new SqlParameter("@VPassword",      shop.VPassword),
                new SqlParameter("@VAddress",       shop.VAddress     != null ? (object)shop.VAddress : (object)DBNull.Value),
                new SqlParameter("@VCity",          shop.VCity        != null ? (object)shop.VCity : (object)DBNull.Value),
                new SqlParameter("@VPhone",         shop.VPhone       != null ? (object)shop.VPhone : (object)DBNull.Value),
                new SqlParameter("@VGSTNumber",     shop.VGSTNumber   != null ? (object)shop.VGSTNumber : (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",  DateTime.Now),
                new SqlParameter("@DTUpdatedDate",  DateTime.Now),
                new SqlParameter("@BIsActive",      true)
            };

            try
            {
                object result = _dataConnection.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error creating shop", ex); 
            }
        }

        public Shop GetShopById(int shopId)
        {
            /*
            string spName = "ars.SP_Shop_GetByID";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT * FROM ars.Shop WHERE IShopID = @IShopID AND BIsActive = 1";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                DataTable dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;
                return MapRow(dt.Rows[0]);
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error getting shop by ID", ex); 
            }
        }

        public Shop GetShopByEmail(string email)
        {
            /*
            string spName = "ars.SP_Shop_GetByEmail";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@VEmail", email) };
            */

            string query = "SELECT * FROM ars.Shop WHERE VEmail = @VEmail AND BIsActive = 1";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@VEmail", email) };

            try
            {
                DataTable dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;
                return MapRow(dt.Rows[0]);
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error getting shop by email", ex); 
            }
        }

        public bool UpdateShop(Shop shop)
        {
            if (shop == null) throw new ArgumentNullException("shop");

            /*
            string spName = "ars.SP_Shop_Update";
            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@IShopID",        shop.IShopID),
                new SqlParameter("@VShopName",      shop.VShopName),
                new SqlParameter("@VOwnerName",     shop.VOwnerName   != null ? (object)shop.VOwnerName : (object)DBNull.Value),
                new SqlParameter("@VEmail",         shop.VEmail),
                new SqlParameter("@VPassword",      shop.VPassword),
                new SqlParameter("@VAddress",       shop.VAddress     != null ? (object)shop.VAddress : (object)DBNull.Value),
                new SqlParameter("@VCity",          shop.VCity        != null ? (object)shop.VCity : (object)DBNull.Value),
                new SqlParameter("@VPhone",         shop.VPhone       != null ? (object)shop.VPhone : (object)DBNull.Value),
                new SqlParameter("@VGSTNumber",     shop.VGSTNumber   != null ? (object)shop.VGSTNumber : (object)DBNull.Value),
                new SqlParameter("@DTUpdatedDate",  DateTime.Now)
            };
            */

            string query = "UPDATE ars.Shop SET VShopName = @VShopName, VOwnerName = @VOwnerName, VEmail = @VEmail, " +
                           "VPassword = @VPassword, VAddress = @VAddress, VCity = @VCity, VPhone = @VPhone, " +
                           "VGSTNumber = @VGSTNumber, DTUpdatedDate = @DTUpdatedDate WHERE IShopID = @IShopID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IShopID",        shop.IShopID),
                new SqlParameter("@VShopName",      shop.VShopName),
                new SqlParameter("@VOwnerName",     shop.VOwnerName   != null ? (object)shop.VOwnerName : (object)DBNull.Value),
                new SqlParameter("@VEmail",         shop.VEmail),
                new SqlParameter("@VPassword",      shop.VPassword),
                new SqlParameter("@VAddress",       shop.VAddress     != null ? (object)shop.VAddress : (object)DBNull.Value),
                new SqlParameter("@VCity",          shop.VCity        != null ? (object)shop.VCity : (object)DBNull.Value),
                new SqlParameter("@VPhone",         shop.VPhone       != null ? (object)shop.VPhone : (object)DBNull.Value),
                new SqlParameter("@VGSTNumber",     shop.VGSTNumber   != null ? (object)shop.VGSTNumber : (object)DBNull.Value),
                new SqlParameter("@DTUpdatedDate",  DateTime.Now)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error updating shop", ex); 
            }
        }

        public bool DeleteShop(int shopId)
        {
            /*
            string spName = "ars.SP_Shop_Delete";
            SqlParameter[] p = new SqlParameter[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "UPDATE ars.Shop SET BIsActive = 0 WHERE IShopID = @IShopID";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex) 
            { 
                throw new Exception("Error deleting shop", ex); 
            }
        }

        private Shop MapRow(DataRow row)
        {
            Shop shop = new Shop();
            shop.IShopID       = (int)row["IShopID"];
            shop.VShopName     = (string)row["VShopName"];
            shop.VOwnerName    = row["VOwnerName"]  == DBNull.Value ? null : (string)row["VOwnerName"];
            shop.VEmail        = row["VEmail"]      == DBNull.Value ? null : (string)row["VEmail"];
            shop.VPassword     = row["VPassword"]   == DBNull.Value ? null : (string)row["VPassword"];
            shop.VAddress      = row["VAddress"]    == DBNull.Value ? null : (string)row["VAddress"];
            shop.VCity         = row["VCity"]       == DBNull.Value ? null : (string)row["VCity"];
            shop.VPhone        = row["VPhone"]      == DBNull.Value ? null : (string)row["VPhone"];
            shop.VGSTNumber    = row["VGSTNumber"]  == DBNull.Value ? null : (string)row["VGSTNumber"];
            shop.DTCreatedDate = (DateTime)row["DTCreatedDate"];
            shop.DTUpdatedDate = (DateTime)row["DTUpdatedDate"];
            shop.BIsActive     = (bool)row["BIsActive"];
            return shop;
        }
    }
}