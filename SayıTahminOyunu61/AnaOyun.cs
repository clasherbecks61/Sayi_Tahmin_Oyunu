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
            this.Text = "Sayı Tahmin Oyunu - Puan Avcısı";
            SkorTablosunuGetir();

            rtbTahminler.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn3Hane.BackColor = Color.Orange;
            YeniOyunBaslat(3);
        }

        // --- BİLGİ BUTONU ---
        private void btnBilgi_Click(object sender, EventArgs e)
        {
            string mesaj = "PUAN SİSTEMİ:\n" +
                           "Bu oyunda puanlarınız BİRİKİR! Ne kadar çok oynarsanız sıralamada o kadar yükselirsiniz.\n\n" +
                           "RENKLER:\n" +
                           "YEŞİL: Tam isabet.\n" +
                           "SARI: Yer yanlış.\n" +
                           "KIRMIZI: Yanlış sayı.";

            MessageBox.Show(mesaj, "Nasıl Oynanır?", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // --- ZORLUK SEÇİM ---
        private void btn3Hane_Click(object sender, EventArgs e) { DegistirZorluk(3, btn3Hane); }
        private void btn4Hane_Click(object sender, EventArgs e) { DegistirZorluk(4, btn4Hane); }
        private void btn5Hane_Click(object sender, EventArgs e) { DegistirZorluk(5, btn5Hane); }

        void DegistirZorluk(int hane, Button btn)
        {
            ButonRenkleriniSifirla();
            btn.BackColor = Color.Orange;
            YeniOyunBaslat(hane);
        }

        void ButonRenkleriniSifirla()
        {
            btn3Hane.BackColor = Color.LightGray;
            btn4Hane.BackColor = Color.LightGray;
            btn5Hane.BackColor = Color.LightGray;
        }

        // --- OYUN MANTIĞI ---
        void YeniOyunBaslat(int hane)
        {
            haneSayisi = hane;
            hedefSayi = "";
            Random rnd = new Random();

            while (hedefSayi.Length < haneSayisi)
            {
                int rakam = rnd.Next(0, 10);
                if ((hedefSayi.Length == 0 && rakam == 0) || hedefSayi.Contains(rakam.ToString()))
                    continue;
                hedefSayi += rakam.ToString();
            }

            puan = 100;
            saniye = 0;
            lblPuan.Text = "Tur Puanı: 100";
            lblSure.Text = "Süre: 0";
            txtTahmin.Text = "";
            rtbTahminler.Text = "";
            timer1.Start();
        }

        private void RakamButonu_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string tiklananRakam = btn.Text;

            if (txtTahmin.Text.Length >= haneSayisi) return;

            if (txtTahmin.Text.Contains(tiklananRakam))
            {
                MessageBox.Show("Aynı rakamı tekrar kullanamazsınız!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            txtTahmin.Text += tiklananRakam;
        }

        private void btnSil_Click(object sender, EventArgs e) { txtTahmin.Text = ""; }
        private void btnYenidenBaslat_Click(object sender, EventArgs e) { YeniOyunBaslat(haneSayisi); }
        private void btnCikis_Click(object sender, EventArgs e) { Application.Exit(); }

        // --- TAHMİN KONTROL ---
        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            string tahmin = txtTahmin.Text;

            if (tahmin.Length != haneSayisi)
            {
                MessageBox.Show($"Lütfen {haneSayisi} haneli bir sayı girin.");
                return;
            }

            int dogruSayisi = 0;
            rtbTahminler.SelectionColor = Color.Black;
            rtbTahminler.AppendText("Tahmin: " + tahmin + "\n");

            for (int i = 0; i < haneSayisi; i++)
            {
                char girilenRakam = tahmin[i];
                string durum = "";
                Color renk = Color.Black;

                if (girilenRakam == hedefSayi[i])
                {
                    durum = " -> DOĞRU";
                    renk = Color.Green;
                    dogruSayisi++;
                }
                else if (hedefSayi.Contains(girilenRakam.ToString()))
                {
                    durum = " -> YERİ YANLIŞ";
                    renk = Color.DarkGoldenrod;
                }
                else
                {
                    durum = " -> YANLIŞ";
                    renk = Color.Red;
                }

                rtbTahminler.SelectionColor = Color.Black;
                rtbTahminler.AppendText("  " + girilenRakam);
                rtbTahminler.SelectionColor = renk;
                rtbTahminler.AppendText(durum + "\n");
            }

            rtbTahminler.SelectionColor = Color.Gray;
            rtbTahminler.AppendText("--------------------\n");
            rtbTahminler.ScrollToCaret();
            txtTahmin.Text = "";

            if (dogruSayisi == haneSayisi)
            {
                timer1.Stop();
                MessageBox.Show($"TEBRİKLER! {puan} Puan kazandınız ve toplam skorunuza eklendi.", "Harika");

                // Puanı kaydet ve tabloyu güncelle
                SkorKaydet();
                SkorTablosunuGetir();

                YeniOyunBaslat(haneSayisi);
            }
            else
            {
                puan -= 10;
                if (puan < 0) puan = 0;
                lblPuan.Text = "Tur Puanı: " + puan;
            }
        }

        void SkorKaydet()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    conn.Open();
                    // Yeni skoru ekle (Log olarak tutuyoruz)
                    string sql = "INSERT INTO Skorlar (UserId, Puan, SureSaniye) VALUES (@uid, @p, @s)";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", Program.CurrentUserId);
                        cmd.Parameters.AddWithValue("@p", puan);
                        cmd.Parameters.AddWithValue("@s", saniye);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Hata: " + ex.Message); }
        }

        // --- PUANLARI TOPLAYARAK GETİREN SORGUSU ---
        void SkorTablosunuGetir()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(Program.ConnectionString))
                {
                    // BURASI ÇOK ÖNEMLİ: SUM() ile puanları topluyoruz
                    string sql = @"SELECT TOP 50 
                                    u.Username AS 'Oyuncu', 
                                    SUM(s.Puan) AS 'TOPLAM PUAN', 
                                    COUNT(s.Id) AS 'Oyun Sayısı' 
                                   FROM Skorlar s 
                                   JOIN Users u ON s.UserId = u.Id 
                                   GROUP BY u.Username 
                                   ORDER BY SUM(s.Puan) DESC";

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
    }
}