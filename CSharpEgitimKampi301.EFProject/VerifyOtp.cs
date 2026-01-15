using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSharpEgitimKampi301.EFProject
{
    public partial class VerifyOtp : Form
    {
        private string generatedOtp;
        private string userEmail;
        public VerifyOtp(string otp, string email)
        {
            InitializeComponent();
            generatedOtp = otp;
            userEmail = email;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string enteredOtp = txtOTP.Text.Trim();
            if(enteredOtp== generatedOtp)
            {
                MessageBox.Show("OTP verified successfully. You can now reset your password.");
                ResetPassword rs = new ResetPassword(userEmail);
                rs.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid OTP. Please try again.");
            }
        }
    }
}
