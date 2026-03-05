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
            string spName = "ars.SP_GetConsumerById";
            var parameters = new[] { new SqlParameter("@IConsumerID", consumerId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, parameters);
                return dt.Rows.Count == 0 ? null : MapRowToConsumer(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting consumer: " + ex.Message, ex); }
        }

        public List<Consumer> GetConsumersByShopId(int shopId)
        {
            string spName = "ars.SP_GetConsumersByShopId";
            var parameters = new[] { new SqlParameter("@IShopID", shopId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, parameters);
                var list = new List<Consumer>();
                foreach (DataRow row in dt.Rows) list.Add(MapRowToConsumer(row));
                return list;
            }
            catch (Exception ex) { throw new Exception("Error getting consumers: " + ex.Message, ex); }
        }

        public int CreateConsumer(Consumer consumer)
        {
            string spName = "ars.SP_CreateConsumer";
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
                var result = _dataConnection.ExecuteScalar(spName, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating consumer via SP: " + ex.Message, ex); }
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