using System;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    internal static class Database
    {
        public const string ConnectionString =
            "Server=.\\SQLEXPRESS;Database=CampusEquipmentsDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

        public static event Action? DataChanged;

        public static void NotifyDataChanged()
        {
            DataChanged?.Invoke();
        }

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public static int ExecuteScalarInt(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public static void Procedure(string name, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(name, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static int ProcedureScalarInt(string name, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(name, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);
            conn.Open();
            object? result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
        }

        public static object DbValue(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? DBNull.Value : text.Trim();
        }

        public static object DbInt(object? value)
        {
            if (value == null || value == DBNull.Value)
                return DBNull.Value;
            return Convert.ToInt32(value);
        }
    }
}
