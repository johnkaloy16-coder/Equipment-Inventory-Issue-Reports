using System.Data;
using Microsoft.Data.SqlClient;

namespace Inventory_System_STI
{
    internal static class Database
    {
        public const string ConnectionString =
            "Server=.\\SQLEXPRESS;Database=CampusEquipmentsDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True;";

        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddRange(parameters);
            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public static void Procedure(string name, params SqlParameter[] parameters)
        {
            using SqlConnection conn = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(name, conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddRange(parameters);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public static object DbValue(string? text)
        {
            return string.IsNullOrWhiteSpace(text) ? DBNull.Value : text.Trim();
        }
    }
}
