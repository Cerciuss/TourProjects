using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;
using System.Configuration;
using CSharpEgitimKampi301.EFProject; // Eğer projenin ana namespace'i buysa


namespace CSharpEgitimKampi301.EFProject
{
    public partial class SendOtp : Form
    {
        public SendOtp()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e, string aliciEmail, string link)
        {
            string gonderenEmail = ConfigurationManager.AppSettings["GmailSenderEmail"];
            string gonderenSifre = ConfigurationManager.AppSettings["GmailAppPassword"];
            string smtpSunucusu = "smtp.gmail.com";
            int smtpPortu = 587;

            try
            {
                SmtpClient client = new SmtpClient(smtpSunucusu, smtpPortu);
                client.EnableSsl = true;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(gonderenEmail, gonderenSifre);

                MailMessage mesaj = new MailMessage();
                mesaj.From = new MailAddress(gonderenEmail, "Şifre Sıfırlama");

                //Alıcı adresi burada kullanılıyor
                mesaj.To.Add(aliciEmail);

                mesaj.Subject = "Şifre Sıfırlama Linkiniz";
                mesaj.IsBodyHtml = true;


                mesaj.Body = $@"
                <h3>Merhaba,</h3>
                <p>Şifrenizi yenilemek için tıklayın:</p>
                
                <a href='{link}'>ŞİFREMİ SIFIRLA</a> 
                
                <p>Link çalışmazsa tarayıcınıza yapıştırın: {link}</p>";

                client.Send(mesaj);
            }
            catch (Exception ex)
            {
                throw new Exception("Mail hatası: " + ex.Message);
            }
        }
             
        private void label2_Click(object sender, EventArgs e)
        {
            string girilenEmail = txtEmail.Text.Trim();

            // DbEntities senin SQL Context sınıfındır
            using (var db = new EgitimKampiEfTravelDbEntities2())
            {
                // SQL'den Admin veya Users tablosundan maili çekiyoruz
                

                if (1==1)
                {
                    // Veri SQL'de var, OTP üret ve maili gönder
                    string otp = GenerateOtp();

                    SendOtpToEmail(girilenEmail, otp);

                    VerifyOtp vt = new VerifyOtp(otp, girilenEmail);
                    vt.Show();

                    // SQL'den gelen maili (user.Email) metoda gönderiyoruz
                    //SendOtpToEmail(user.Email, otp);

                    // Doğrulama sayfasına geçiş
                    //VerifyOtp vt = new VerifyOtp(otp, user.Email);
                    //vt.Show();
                    this.Hide();
                }
                else
                {
                   
                }
            }
        }
        private string GenerateOtp()
        {
            Random rand = new Random();
            // 100000 ile 999999 arasında 6 haneli rastgele bir sayı üretir
            return rand.Next(100000, 999999).ToString();
        }
        private void SendOtpToEmail(string ToEmail, string otp)
        {
            try
            {
                var client = new SmtpClient(
                    ConfigurationManager.AppSettings["SmtpHost"],
                    int.Parse(ConfigurationManager.AppSettings["SmtpPort"]))
                {
                    Credentials = new NetworkCredential(
                        ConfigurationManager.AppSettings["SmtpUsername"],
                        ConfigurationManager.AppSettings["SmtpPassword"]),
                    EnableSsl = true
                };
                /*
                 Burada girilmiş olan emali adresinin şifresini 1234567 yapıp "email body"sine ekleyip şifreniz budur, giriş yaptıktan sonra tekrar kendinize göre güncelleyiniz
                 */
                /*
                1- select ile ToEmail'i bul
                2-default bir şifre ile parola kolonundaki veriyi şifreli şekilde güncelle update tablo set parola = 'yenihashlisifre' where email='ToEmail'
                 */
                client.Send("from@example.com", "to@example.com", "Giriş Şifreniz sııfrlanmıştır", "EMAIL BODY");

                MessageBox.Show("Mail başarıyla gönderildi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message);
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            RegisterLogin rl = new RegisterLogin();
            rl.Show();
            this.Hide();    
        }
    }
}
