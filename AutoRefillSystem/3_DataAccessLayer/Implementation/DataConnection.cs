using System;
using System.Data;
using System.Data.SqlClient;
using AutoRefillSystem.DataAccessLayer.Interfaces;

namespace AutoRefillSystem.DataAccessLayer.Implementation
{
    public class DataConnection : IDataConnection
    {
        private readonly string _connectionString;

        public DataConnection(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException("connectionString");

            _connectionString = connectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public SqlCommand CreateCommand(string commandText, CommandType commandType)
        {
            if (string.IsNullOrWhiteSpace(commandText))
                throw new ArgumentNullException("commandText");

            var connection = GetConnection();
            var command = new SqlCommand(commandText, connection)
            {
                CommandType = commandType,
                CommandTimeout = 30
            };

            return command;
        }

        // ── ExecuteQuery ──

        public DataTable ExecuteQuery(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = commandType;
                    command.CommandTimeout = 30;

                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    var adapter = new SqlDataAdapter(command);
                    var dataTable = new DataTable();

                    try
                    {
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(String.Format("Error executing query: {0}", commandText), ex);
                    }
                }
            }
        }

        public DataTable ExecuteQuery(string commandText)
        {
            return ExecuteQuery(commandText, null, CommandType.StoredProcedure);
        }

        public DataTable ExecuteQuery(string commandText, SqlParameter[] parameters)
        {
            return ExecuteQuery(commandText, parameters, CommandType.StoredProcedure);
        }

        // ── ExecuteNonQuery ──

        public int ExecuteNonQuery(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = commandType;
                    command.CommandTimeout = 30;

                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(String.Format("Error executing non-query: {0}", commandText), ex);
                    }
                }
            }
        }

        public int ExecuteNonQuery(string commandText)
        {
            return ExecuteNonQuery(commandText, null, CommandType.StoredProcedure);
        }

        public int ExecuteNonQuery(string commandText, SqlParameter[] parameters)
        {
            return ExecuteNonQuery(commandText, parameters, CommandType.StoredProcedure);
        }

        // ── ExecuteScalar ──

        public object ExecuteScalar(string commandText, SqlParameter[] parameters, CommandType commandType = CommandType.StoredProcedure)
        {
            using (var connection = GetConnection())
            {
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.CommandType = commandType;
                    command.CommandTimeout = 30;

                    if (parameters != null && parameters.Length > 0)
                    {
                        command.Parameters.AddRange(parameters);
                    }

                    try
                    {
                        connection.Open();
                        return command.ExecuteScalar();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(String.Format("Error executing scalar: {0}", commandText), ex);
                    }
                }
            }
        }

        public object ExecuteScalar(string commandText)
        {
            return ExecuteScalar(commandText, null, CommandType.StoredProcedure);
        }

        public object ExecuteScalar(string commandText, SqlParameter[] parameters)
        {
            return ExecuteScalar(commandText, parameters, CommandType.StoredProcedure);
        }
    }
}