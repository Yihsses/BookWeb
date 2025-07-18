using Humanizer;
using Microsoft.Data.SqlClient;
using System.Data;
namespace BookMaintenance.Models
{
    public class SqlHelper
    {
        public static DataTable Execution(string sql)
        {
            string connStr = GetDBConnectionString();
            SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public static DataTable Execution(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
        {
            string connStr = GetDBConnectionString();
            SqlConnection conn = new SqlConnection(connStr);
            SqlTransaction transaction;
            SqlCommand cmd;
            conn.Open();
            if (justExecutSql)
            {
                transaction = conn.BeginTransaction();
                cmd = new SqlCommand(sql, conn, transaction);
                foreach (var param in parameters)
                {
                    cmd.Parameters.AddWithValue("@" + param.Key, param.Value);
                }
                cmd.ExecuteNonQuery();
                transaction.Commit();
                conn.Close();
                return new DataTable();
            }
            else
            {
                cmd = new SqlCommand(sql, conn);
                foreach (var param in parameters)
                {
                    cmd.Parameters.AddWithValue("@" + param.Key, param.Value);
                }
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                conn.Close();

                return dt;
            }
        }
        private static string GetDBConnectionString()
        {
            var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

            return config.GetConnectionString("DBConn");
        }
    }

}


