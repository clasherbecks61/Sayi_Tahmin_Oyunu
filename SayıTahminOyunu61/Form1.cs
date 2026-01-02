using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SayıTahminOyunu61
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Kullanıcı adı ve şifreyi alalım
            string kAdi = txtUserName.Text.Trim();
            string sifre = txtPassword.Text;

            // Boş mu diye bakıyoruz
            if (kAdi == "" || sifre == "")
            {
                MessageBox.Show("Lütfen alanları doldurun.");
                return;
            }

            try
            {
                // Veritabanına bağlan
                using (SqlConnection baglanti = new SqlConnection(Program.ConnectionString))
                {
                    baglanti.Open();

                    // Şifreyi şifrele (Hashle)
                    string sifreliParola = Program.HashPassword(sifre);

                    // Kullanıcı var mı diye sor
                    string sorgu = "SELECT Id FROM Users WHERE Username=@u AND Password=@p";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@u", kAdi);
                        komut.Parameters.AddWithValue("@p", sifreliParola);

                        object sonuc = komut.ExecuteScalar();

                        if (sonuc != null)
                        {
                            // Giriş başarılı, ID'yi kaydet
                            Program.CurrentUserId = Convert.ToInt32(sonuc);

                            // Oyunu aç
                            AnaOyun oyunSayfasi = new AnaOyun();
                            oyunSayfasi.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya şifre yanlış!");
                        }
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Kayıt formunu aç
            KayıtFormu kf = new KayıtFormu();
            kf.ShowDialog();
        }
    }
}