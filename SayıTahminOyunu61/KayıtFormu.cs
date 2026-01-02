using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SayıTahminOyunu61
{
    public partial class KayıtFormu : Form
    {
        public KayıtFormu()
        {
            InitializeComponent();
        }

        private void btnKayitTamamla_Click(object sender, EventArgs e)
        {
            // Kutulardaki değerleri değişkenlere alıyoruz
            string kAdi = txtRegUser.Text.Trim();
            string sifre = txtRegPass.Text;
            string ad = txtAd.Text;
            string soyad = txtSoyad.Text;
            string tel = txtTel.Text;
            string email = txtEmail.Text;

            // Basit bir boş alan kontrolü
            if (kAdi == "" || sifre == "" || ad == "")
            {
                MessageBox.Show("Kullanıcı Adı, Şifre ve Ad alanları zorunludur.");
                return;
            }

            try
            {
                // Veritabanına bağlan
                using (SqlConnection baglanti = new SqlConnection(Program.ConnectionString))
                {
                    baglanti.Open();

                    // SQL Ekleme komutu
                    string sorgu = "INSERT INTO Users (Username, Password, Ad, Soyad, Telefon, Eposta) VALUES (@u, @p, @ad, @soyad, @tel, @mail)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@u", kAdi);
                        // Şifreyi hashleyerek (şifreleyerek) kaydediyoruz
                        komut.Parameters.AddWithValue("@p", Program.HashPassword(sifre));
                        komut.Parameters.AddWithValue("@ad", ad);
                        komut.Parameters.AddWithValue("@soyad", soyad);
                        komut.Parameters.AddWithValue("@tel", tel);
                        komut.Parameters.AddWithValue("@mail", email);

                        komut.ExecuteNonQuery(); // İşlemi yap

                        MessageBox.Show("Kayıt Başarılı!");
                        this.Close(); // Formu kapat
                    }
                }
            }
            catch (Exception hata)
            {
                MessageBox.Show("Kayıt hatası: " + hata.Message);
            }
        }
    }
}