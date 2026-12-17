using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace VintageMagazaOtomasyonu.Data
{
    /// <summary>
    /// VintageMagazaDB veritabanına yalnızca Stored Procedure (CommandType.StoredProcedure)
    /// üzerinden bağlanan merkezi ADO.NET veri erişim sınıfı.
    /// </summary>
    public static class SqlHelper
    {
        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["VintageMagazaConn"];
                if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                {
                    throw new InvalidOperationException(
                        "App.config içinde 'VintageMagazaConn' bağlantı dizesi bulunamadı.");
                }
                return setting.ConnectionString;
            }
        }

        public static bool TestConnection(out string infoMessage)
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    infoMessage = string.Format(
                        "Bağlı: {0} | Veritabanı: {1} | SQL Sürüm: {2}",
                        conn.DataSource,
                        conn.Database,
                        conn.ServerVersion);
                    return true;
                }
            }
            catch (Exception ex)
            {
                infoMessage = "Bağlantı Hatası: " + ex.Message;
                return false;
            }
        }

        public static DataTable ExecuteDataTable(string procedureName, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = CreateCommand(conn, procedureName, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(table);
            }
            return table;
        }

        public static DataSet ExecuteDataSet(string procedureName, params SqlParameter[] parameters)
        {
            var ds = new DataSet();
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = CreateCommand(conn, procedureName, parameters))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                conn.Open();
                adapter.Fill(ds);
            }
            return ds;
        }

        public static int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = CreateCommand(conn, procedureName, parameters))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = CreateCommand(conn, procedureName, parameters))
            {
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlParameter OptionalStringParam(string name, string value)
        {
            return new SqlParameter(
                name,
                string.IsNullOrWhiteSpace(value) ? (object)DBNull.Value : value.Trim());
        }

        private static SqlCommand CreateCommand(SqlConnection conn, string procedureName, SqlParameter[] parameters)
        {
            var cmd = new SqlCommand(procedureName, conn)
            {
                CommandType = CommandType.StoredProcedure,
                CommandTimeout = 30
            };

            if (parameters != null && parameters.Length > 0)
            {
                cmd.Parameters.AddRange(parameters);
            }

            return cmd;
        }
    }
}
