using AnaOyun;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SayıTahminOyunu61
{
    public partial class AnaOyun : Form
    {
        string hedefSayi = "";
        int haneSayisi = 3;
        int puan = 100;
        int saniye = 0;

        public AnaOyun()
        {
            InitializeComponent();
        }

        private void AnaOyun_Load(object sender, EventArgs e)
        {
            // BURASI ÖNEMLİ: Formun başlığını hocanın istediği gibi yapıyoruz
            this.Text = "Sayı Tahmin Oyunu";

            SkorTablosunuGetir();
            YeniOyunBaslat();
        }

        // 1. OYUNU BAŞLATMA
        void YeniOyunBaslat()
        {
            hedefSayi = "";
            Random rnd = new Random();

            if (radio4.Checked) haneSayisi = 4;
            else if (radio5.Checked) haneSayisi = 5;
            else haneSayisi = 3;

            // Rakamları birbirinden farklı sayı üretme
            while (hedefSayi.Length < haneSayisi)
            {
                int rakam = rnd.Next(0, 10);
                if ((hedefSayi.Length == 0 && rakam == 0) || hedefSayi.Contains(rakam.ToString()))
                    continue;
                hedefSayi += rakam.ToString();
            }

            puan = 100;
            saniye = 0;
            txtTahmin.Text = "";
            listBoxTahminler.Items.Clear();
            timer1.Start();
            lblPuan.Text = "Puan: 100";
            lblSure.Text = "Süre: 0";
        }

        // 2. EKRAN KLAVYESİ (0-9 Butonları için)
        private void RakamButonu_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (txtTahmin.Text.Length < haneSayisi)
            {
                txtTahmin.Text += btn.Text;
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            txtTahmin.Text = "";
        }

        // 3. TAHMİN KONTROL (Hocanın Renkli Mantığı)
        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            string tahmin = txtTahmin.Text;

            if (tahmin.Length != haneSayisi)
            {
                MessageBox.Show($"Lütfen {haneSayisi} haneli bir sayı girin.");
                return;
            }

            int yesil = 0; // Yeri doğru
            int kirmizi = 0; // Yeri yanlış

            for (int i = 0; i < haneSayisi; i++)
            {
                if (tahmin[i] == hedefSayi[i])
                {
                    yesil++;
                }
                else if (hedefSayi.Contains(tahmin[i].ToString()))
                {
                    kirmizi++;
                }
            }

            // Hocanın istediği formatta listeye ekle
            // Örn: 123 -> +1 (Yeşil), -2 (Kırmızı)
            listBoxTahminler.Items.Add($"{tahmin}  >>>  +{yesil} (YEŞİL), -{kirmizi} (KIRMIZI)");

            txtTahmin.Text = "";

            if (yesil == haneSayisi)
            {
                timer1.Stop();
                MessageBox.Show($"TEBRİKLER! Sayıyı Buldunuz.\nPuan: {puan}\nSüre: {saniye} sn", "Oyun Bitti");
                SkorKaydet();
                SkorTablosunuGetir();
                YeniOyunBaslat();
            }
            else
            {
                puan -= 10;
                if (puan < 0) puan = 0;
                lblPuan.Text = "Puan: " + puan;
            }
        }

        // 4. VERİTABANI İŞLEMLERİ
        void SkorKaydet()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    string sql = "INSERT INTO Skorlar (UserId, Puan, SureSaniye) VALUES (@id, @p, @s)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", Program.CurrentUserId);
                        cmd.Parameters.AddWithValue("@p", puan);
                        cmd.Parameters.AddWithValue("@s", saniye);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Skor kaydı hatası: " + ex.Message); }
        }

        void SkorTablosunuGetir()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    string sql = @"SELECT TOP 5 u.Username AS 'Kullanıcı', s.Puan, s.SureSaniye AS 'Süre' 
                                   FROM Skorlar s 
                                   JOIN Users u ON s.UserId = u.Id 
                                   ORDER BY s.Puan DESC, s.SureSaniye ASC";

                    SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
            catch { }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            saniye++;
            lblSure.Text = "Süre: " + saniye;
        }

        private void radio_CheckedChanged(object sender, EventArgs e)
        {
            YeniOyunBaslat();
        }
    }
}