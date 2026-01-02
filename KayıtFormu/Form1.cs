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
            // Hocanın istediği alanlar
            string user = txtRegUser.Text.Trim();
            string pass = txtRegPass.Text;
            string ad = txtAd.Text;      // Form'a bu kutuyu ekle
            string soyad = txtSoyad.Text;// Form'a bu kutuyu ekle
            string tel = txtTel.Text;    // Form'a bu kutuyu ekle
            string mail = txtEmail.Text; // Form'a bu kutuyu ekle

            if (user == "" || pass == "" || ad == "")
            {
                MessageBox.Show("Kullanıcı adı, şifre ve Ad alanları zorunludur.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Users (Username, Password, Ad, Soyad, Telefon, Eposta) VALUES (@u, @p, @ad, @soyad, @tel, @mail)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@u", user);
                        cmd.Parameters.AddWithValue("@p", Program.HashPassword(pass)); // Şifreleme ŞART
                        cmd.Parameters.AddWithValue("@ad", ad);
                        cmd.Parameters.AddWithValue("@soyad", soyad);
                        cmd.Parameters.AddWithValue("@tel", tel);
                        cmd.Parameters.AddWithValue("@mail", mail);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kayıt Başarılı!");
                        this.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}