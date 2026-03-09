using System.Data;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Windows.Forms;
using Microsoft.Extensions.Configuration;

namespace Shop
{
    public class DatabaseHelper
    {
       

        private static IConfiguration _configuration;
        static DatabaseHelper()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Application.StartupPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            _configuration = builder.Build();

        }
        public static string DbFile =>
           _configuration["DatabaseSettings:DbFile"]
           ?? throw new Exception("Missing DatabaseSettings:DbFile in appsettings.json");

        public static string DbPath =>
            Path.Combine(Application.StartupPath, DbFile);

        public static string ConnectionString =>
            $"Data Source={DbPath};Cache=Shared;Foreign Keys=True;";

        // Hàm mở kết nối
        public static IDbConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}