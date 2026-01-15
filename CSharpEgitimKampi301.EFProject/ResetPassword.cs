using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class ResetPassword : Form
    {
        private string email;
        public ResetPassword(string userEmail)
        {
            InitializeComponent();
            email = userEmail;

        }

        private void ResetPassword_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string newPassword = txtNewPassword.Text.Trim();
            string hashpassword = SecurityHelper.HashPassword(newPassword);
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                string query = "UPDATE signuploginreset SET password = @Password WHERE email = @Email";
                SqlCommand cmd = new SqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@Password", hashpassword);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.ExecuteNonQuery();
            }
            MessageBox.Show("Password reseted successfully.", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegisterLogin f = new RegisterLogin();
            f.Show();
            this.Hide();
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
