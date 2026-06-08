using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using Microsoft.Extensions.Configuration;
using IBM.Data.DB2.iSeries;
using System.Data.Odbc;

namespace ElectronicInvoiceV2_API.Models
{
    public static class DataAccess
    {
        private static IConfiguration _config;

        public static void Initialize(IConfiguration config)
        {
            _config = config;
        }
        
        public static DataTable FromQueryDatatable(string query, string connectionName)
        {
            string connectionString = _config.GetConnectionString(connectionName) ?? "";
            DataTable dtResultado = new DataTable();

            try
            {
                using (var connection = new SqlConnection(connectionString))
                using (var adapter = new SqlDataAdapter(query, connection))
                {
                    adapter.Fill(dtResultado);
                }
            }
            catch
            {
                dtResultado = new DataTable();
            }

            return dtResultado;
        }

        // Método para un solo objeto 
        public static T FromQueryObject<T>(string query, string connectionName)
        {
            string connectionString = _config.GetConnectionString(connectionName) ?? "";

            using (var connection = new SqlConnection(connectionString))
            {
                return connection.QueryFirstOrDefault<T>(query);
            }
        }

        // Método para lista de objetos
        public static List<T> FromQueryListOf<T>(string query, string connectionName)
        {
            string connectionString = _config.GetConnectionString(connectionName) ?? "";

            using (var connection = new SqlConnection(connectionString))
            {
                return connection.Query<T>(query).ToList();
            }
        }


        // Método para un solo objeto (AS400)
        public static T FromQueryObjectAS400<T>(string query, string connectionName)
        {
            string connectionString = _config.GetConnectionString(connectionName) ?? "";

            using (var connection = new OdbcConnection(connectionString))
            {
                return connection.QueryFirstOrDefault<T>(query);
            }
        }

        // Método para lista de objetos (AS400)
        public static List<T> FromQueryListOfAS400<T>(string query, string connectionName)
        {
            string connectionString = _config.GetConnectionString(connectionName) ?? "";

            using (var connection = new OdbcConnection(connectionString))
            {
                return connection.Query<T>(query).ToList();
            }
        }

    }

    public class AuthCredentials
    {
        public string Host { get; set; }
        public int Port { get; set; }
    }

}