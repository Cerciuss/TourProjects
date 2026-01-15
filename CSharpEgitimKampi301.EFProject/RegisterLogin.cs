using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class RegisterLogin : Form
    {
        public RegisterLogin()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !checkBox1.Checked;

        }

        private void RegisterLogin_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SendOtp so = new SendOtp();
            so.Show();
            this.Hide();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string email = txtEmail.Text;
            string password = SecurityHelper.HashPassword(txtPassword.Text);
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please Fill Up All The Blanks");
            }
            else
            {
                if (EmailAlreadyRegistered.IsEmailALreadyRegistered(email))
                {
                    MessageBox.Show("This E-Mail Is Already Registered, Please Try New E-Mail");
                    return;
                }
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    if (connection.State == ConnectionState.Closed)
                    {
                        connection.Open();
                    }

                    string sql = "INSERT INTO signuploginreset (Username, Email, parola) VALUES (@Username, @Email, @parola)";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@parola", password);

                        cmd.ExecuteNonQuery(); // Senkron çalıştırma
                    }
                }
                //todo: burada gerçekten kayıt olduysa messagebox'ı göster, olmadıysa messagebox alert'i göster. Ve sonrasında mail gönder hosgeldin gibi...
                MessageBox.Show("Signup Successful!", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
                string email = txtEmail.Text;
            string username = txtUsername.Text;
            string password = SecurityHelper.HashPassword(txtPassword.Text);
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM signuploginreset WHERE (email = @Email or username = @Username) AND parola = @muhttin", connection);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@muhttin", password);
                var getResult = cmd.ExecuteScalar();
                if (getResult.Equals(1))
                {
                    MessageBox.Show("Login Successful!", "info", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoginSuccess ls = new LoginSuccess();
                    ls.Show();
                    this.Hide();
                }

                else
                {
                    MessageBox.Show("Invaild Credentials!", "info", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
