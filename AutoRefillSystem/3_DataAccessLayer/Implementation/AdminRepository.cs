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
            if (admin == null) throw new ArgumentNullException("admin");

            /*
            string spName = "ars.SP_Admin_Create";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@VFirstName", admin.VFirstName),
                new SqlParameter("@VLastName", admin.VLastName),
                new SqlParameter("@VEmail", admin.VEmail),
                new SqlParameter("@VPasswordHash", admin.VPasswordHash),
                new SqlParameter("@BIsActive", admin.BIsActive),
                new SqlParameter("@DTCreatedDate", admin.DTCreatedDate)
            };
            */

            string query = "INSERT INTO ars.Admin (VFirstName, VLastName, VEmail, VPasswordHash, BIsActive, DTCreatedDate) " +
                           "VALUES (@VFirstName, @VLastName, @VEmail, @VPasswordHash, @BIsActive, @DTCreatedDate); SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@VFirstName", admin.VFirstName),
                new SqlParameter("@VLastName", admin.VLastName),
                new SqlParameter("@VEmail", admin.VEmail),
                new SqlParameter("@VPasswordHash", admin.VPasswordHash),
                new SqlParameter("@BIsActive", admin.BIsActive),
                new SqlParameter("@DTCreatedDate", admin.DTCreatedDate)
            };

            try
            {
                object result = _dataConnection.ExecuteScalar(query, parameters);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error creating admin", ex);
            }
        }

        public Admin GetAdminById(int adminId)
        {
            /*
            string spName = "ars.SP_Admin_GetByID";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IAdminID", adminId) };
            */

            string query = "SELECT * FROM ars.Admin WHERE IAdminID = @IAdminID";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IAdminID", adminId) };

            try
            {
                DataTable dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                return MapRowToAdmin(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting admin by ID", ex);
            }
        }

        public Admin GetAdminByEmail(string email)
        {
            /*
            string spName = "ars.SP_Admin_GetByEmail";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@VEmail", email) };
            */

            string query = "SELECT * FROM ars.Admin WHERE VEmail = @VEmail";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@VEmail", email) };

            try
            {
                DataTable dt = _dataConnection.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;

                return MapRowToAdmin(dt.Rows[0]);
            }
            catch (Exception ex)
            {
                throw new Exception("Error getting admin by email", ex);
            }
        }

        public bool UpdateAdmin(Admin admin)
        {
            if (admin == null) throw new ArgumentNullException("admin");

            /*
            string spName = "ars.SP_Admin_Update";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IAdminID", admin.IAdminID),
                new SqlParameter("@VFirstName", admin.VFirstName),
                new SqlParameter("@VLastName", admin.VLastName),
                new SqlParameter("@VEmail", admin.VEmail),
                new SqlParameter("@VPasswordHash", admin.VPasswordHash),
                new SqlParameter("@BIsActive", admin.BIsActive)
            };
            */

            string query = "UPDATE ars.Admin SET VFirstName = @VFirstName, VLastName = @VLastName, " +
                           "VEmail = @VEmail, VPasswordHash = @VPasswordHash, BIsActive = @BIsActive WHERE IAdminID = @IAdminID";

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@IAdminID", admin.IAdminID),
                new SqlParameter("@VFirstName", admin.VFirstName),
                new SqlParameter("@VLastName", admin.VLastName),
                new SqlParameter("@VEmail", admin.VEmail),
                new SqlParameter("@VPasswordHash", admin.VPasswordHash),
                new SqlParameter("@BIsActive", admin.BIsActive)
            };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating admin", ex);
            }
        }

        public bool DeleteAdmin(int adminId)
        {
            /*
            string spName = "ars.SP_Admin_Delete";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IAdminID", adminId) };
            */

            string query = "DELETE FROM ars.Admin WHERE IAdminID = @IAdminID";
            SqlParameter[] parameters = new SqlParameter[] { new SqlParameter("@IAdminID", adminId) };

            try
            {
                return _dataConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting admin", ex);
            }
        }

        private Admin MapRowToAdmin(DataRow row)
        {
            Admin admin = new Admin();
            admin.IAdminID = (int)row["IAdminID"];
            admin.VFirstName = (string)row["VFirstName"];
            admin.VLastName = (string)row["VLastName"];
            admin.VEmail = (string)row["VEmail"];
            admin.VPasswordHash = (string)row["VPasswordHash"];
            admin.DTCreatedDate = (DateTime)row["DTCreatedDate"];
            admin.BIsActive = (bool)row["BIsActive"];
            return admin;
        }
    }
}