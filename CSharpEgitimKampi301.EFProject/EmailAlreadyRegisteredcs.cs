using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpEgitimKampi301.EFProject
{
    public static class EmailAlreadyRegistered
    {
        public static bool IsEmailALreadyRegistered(string email)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection()) 
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM signuploginreset WHERE email = @Email";
                SqlCommand cmd = new SqlCommand (query, connection);
                cmd.Parameters.AddWithValue("@Email", email);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
