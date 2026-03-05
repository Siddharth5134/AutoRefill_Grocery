using System;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;
using AutoRefillSystem.DataAccessLayer.Models;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class AdminRepository : IAdminRepository
    {
        private readonly IDataConnection _dataConnection;

        public AdminRepository(IDataConnection dataConnection)
        {
            if (dataConnection == null)
            {
                throw new ArgumentNullException("dataConnection");
            }
            _dataConnection = dataConnection;
        }

        public int CreateAdmin(Admin admin)
        {
            string spName = "ars.SP_CreateAdmin";
            var p = new[]
            {
                new SqlParameter("@VFirstName",     admin.VFirstName),
                new SqlParameter("@VLastName",      admin.VLastName),
                new SqlParameter("@VEmail",         admin.VEmail),
                new SqlParameter("@VPasswordHash",  admin.VPasswordHash),
                new SqlParameter("@BIsActive",      admin.BIsActive),
                new SqlParameter("@DTCreatedDate",  admin.DTCreatedDate)
            };
            try
            {
                var result = _dataConnection.ExecuteScalar(spName, p);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex) { throw new Exception("Error creating admin: " + ex.Message, ex); }
        }

        public Admin GetAdminById(int adminId)
        {
            string spName = "ars.SP_GetAdminById";
            var p = new[] { new SqlParameter("@IAdminID", adminId) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting admin by ID: " + ex.Message, ex); }
        }

        public Admin GetAdminByEmail(string email)
        {
            string spName = "ars.SP_GetAdminByEmail";
            var p = new[] { new SqlParameter("@VEmail", email) };
            try
            {
                var dt = _dataConnection.ExecuteQuery(spName, p);
                return dt.Rows.Count == 0 ? null : MapRow(dt.Rows[0]);
            }
            catch (Exception ex) { throw new Exception("Error getting admin by email: " + ex.Message, ex); }
        }

        public bool UpdateAdmin(Admin admin)
        {
            string spName = "ars.SP_UpdateAdmin";
            var p = new[]
            {
                new SqlParameter("@IAdminID",    admin.IAdminID),
                new SqlParameter("@VFirstName",  admin.VFirstName),
                new SqlParameter("@VLastName",   admin.VLastName),
                new SqlParameter("@VEmail",      admin.VEmail),
                new SqlParameter("@BIsActive",   admin.BIsActive)
            };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error updating admin: " + ex.Message, ex); }
        }

        public bool DeleteAdmin(int adminId)
        {
            string spName = "ars.SP_DeleteAdmin";
            var p = new[] { new SqlParameter("@IAdminID", adminId) };
            try
            {
                return _dataConnection.ExecuteNonQuery(spName, p) > 0;
            }
            catch (Exception ex) { throw new Exception("Error deleting admin: " + ex.Message, ex); }
        }

        private Admin MapRow(DataRow row)
        {
            return new Admin
            {
                IAdminID = (int)row["IAdminID"],
                VFirstName = (string)row["VFirstName"],
                VLastName = (string)row["VLastName"],
                VEmail = (string)row["VEmail"],
                VPasswordHash = (string)row["VPasswordHash"],
                BIsActive = (bool)row["BIsActive"],
                DTCreatedDate = (DateTime)row["DTCreatedDate"]
            };
        }
    }
}