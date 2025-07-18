using Humanizer;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;

namespace BookMaintenance.Common
{
    public class SqlHelper : ISqlHelper
    {
       
        public  DataTable Execution(string sql)
        {
            string connStr = GetDBConnectionString();
            SqlConnection conn = new SqlConnection(connStr);
            SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
        public  DataTable Execution(string sql, Dictionary<string, string> parameters, bool justExecutSql = false)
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
                return dt;
            }
        }
        private static string GetDBConnectionString()
        {
            return ConfigTool.GetDBConnectionString();
        }
    }

}


