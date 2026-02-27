using System;
using System.Data;
using System.Data.SqlClient;

namespace AutoRefillSystem.DataAccessLayer.Interfaces
{
    public interface IDataConnection
    {
        SqlConnection GetConnection();
        SqlCommand CreateCommand(string commandText, CommandType commandType);
        
        DataTable ExecuteQuery(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.Text);
        DataTable ExecuteQuery(string commandText);
        DataTable ExecuteQuery(string commandText, SqlParameter[] parameters);

        int ExecuteNonQuery(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.Text);
        int ExecuteNonQuery(string commandText);
        int ExecuteNonQuery(string commandText, SqlParameter[] parameters);

        object ExecuteScalar(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.Text);
        object ExecuteScalar(string commandText);
        object ExecuteScalar(string commandText, SqlParameter[] parameters);
    }
}