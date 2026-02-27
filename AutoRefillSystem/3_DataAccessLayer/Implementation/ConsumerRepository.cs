using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class ConsumerRepository : IConsumerRepository
    {
        private readonly IDataConnection _dataConnection;

        public ConsumerRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public Consumer GetConsumerById(int consumerId)
        {
            /*
            string spName = "ars.SP_Consumer_GetByID";
            var parameters = new[] { new SqlParameter("@IConsumerID", consumerId) };
            */

            string query = "SELECT * FROM ars.Consumer WHERE IConsumerID = @IConsumerID";
            var parameters = new[] { new SqlParameter("@IConsumerID", consumerId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                return MapRowToConsumer(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting consumer by ID", ex);
            }
        }

        public List<Consumer> GetConsumersByShopId(int shopId)
        {
            /*
            string spName = "ars.SP_Consumer_GetByShop";
            var parameters = new[] { new SqlParameter("@IShopID", shopId) };
            */

            string query = "SELECT * FROM ars.Consumer WHERE IShopID = @IShopID ORDER BY VFirstName, VLastName";
            var parameters = new[] { new SqlParameter("@IShopID", shopId) };

            try
            {
                var dt = _dataConnection.ExecuteQuery(query, parameters);
                var list = new List<Consumer>();

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(MapRowToConsumer(row));
                }

                return list;
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting consumers for shop", ex);
            }
        }

        public int CreateConsumer(Consumer consumer)
        {
            /*
            string spName = "ars.SP_Consumer_Create";

            var parameters = new[]
            {
                new SqlParameter("@IShopID",       consumer.IShopID),
                new SqlParameter("@VFirstName",     consumer.VFirstName),
                new SqlParameter("@VLastName",      consumer.VLastName ?? (object)DBNull.Value),
                new SqlParameter("@VPhone",         consumer.VPhone ?? (object)DBNull.Value),
                new SqlParameter("@BIsRegular",     consumer.BIsRegular),
                new SqlParameter("@VNotes",         consumer.VNotes ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",  consumer.DTCreatedDate),
                new SqlParameter("@VCreatedBy",     consumer.VCreatedBy ?? (object)DBNull.Value)
            };
            */

            string query = "INSERT INTO ars.Consumer (IShopID, VFirstName, VLastName, VPhone, BIsRegular, VNotes, DTCreatedDate, VCreatedBy) " +
                           "VALUES (@IShopID, @VFirstName, @VLastName, @VPhone, @BIsRegular, @VNotes, @DTCreatedDate, @VCreatedBy); SELECT SCOPE_IDENTITY();";

            var parameters = new[]
            {
                new SqlParameter("@IShopID",       consumer.IShopID),
                new SqlParameter("@VFirstName",     consumer.VFirstName),
                new SqlParameter("@VLastName",      consumer.VLastName ?? (object)DBNull.Value),
                new SqlParameter("@VPhone",         consumer.VPhone ?? (object)DBNull.Value),
                new SqlParameter("@BIsRegular",     consumer.BIsRegular),
                new SqlParameter("@VNotes",         consumer.VNotes ?? (object)DBNull.Value),
                new SqlParameter("@DTCreatedDate",  consumer.DTCreatedDate),
                new SqlParameter("@VCreatedBy",     consumer.VCreatedBy ?? (object)DBNull.Value)
            };

            try
            {
                var result = _dataConnection.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating consumer", ex);
            }
        }

        private Consumer MapRowToConsumer(DataRow row)
        {
            return new Consumer
            {
                IConsumerID = (int)row["IConsumerID"],
                IShopID = (int)row["IShopID"],
                VFirstName = (string)row["VFirstName"],
                VLastName = row["VLastName"] == DBNull.Value ? null : (string)row["VLastName"],
                VPhone = row["VPhone"] == DBNull.Value ? null : (string)row["VPhone"],
                BIsRegular = (bool)row["BIsRegular"],
                VNotes = row["VNotes"] == DBNull.Value ? null : (string)row["VNotes"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"],
                VCreatedBy = row["VCreatedBy"] == DBNull.Value ? null : (string)row["VCreatedBy"]
            };
        }
    }
}