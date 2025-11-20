using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace CarManagementApp
{
    public static class Db
    {
        // Read connection string from App.config
        private static readonly string connStr =
            ConfigurationManager.ConnectionStrings["CarDB"].ConnectionString;

        // Creates a new SqlConnection object
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connStr);
        }

        // Executes INSERT, UPDATE, DELETE
        public static async Task<int> ExecuteNonQueryAsync(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                await con.OpenAsync();
                return await cmd.ExecuteNonQueryAsync();
            }
        }

        // Executes SELECT COUNT(*) or returns a single value
        public static async Task<object> ExecuteScalarAsync(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                await con.OpenAsync();
                return await cmd.ExecuteScalarAsync();
            }
        }

        // Executes SELECT and returns DataTable
        public static async Task<DataTable> ExecuteQueryAsync(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    await Task.Run(() => da.Fill(dt));
                    return dt;
                }
            }
        }
    }
}
