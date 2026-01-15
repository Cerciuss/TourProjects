using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CSharpEgitimKampi301.EFProject
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString = "Data Source=localhost;Initial Catalog=EgitimKampiEfTravelDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
