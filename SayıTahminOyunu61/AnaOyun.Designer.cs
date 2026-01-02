namespace SayıTahminOyunu61
{
    partial class AnaOyun
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtTahmin = new System.Windows.Forms.TextBox();
            this.btnTahminEt = new System.Windows.Forms.Button();
            this.rtbTahminler = new System.Windows.Forms.RichTextBox();
            this.lblPuan = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.labelBaslik = new System.Windows.Forms.Label();
            this.grpKlavye = new System.Windows.Forms.GroupBox();
            this.btnSil = new System.Windows.Forms.Button();
            this.btn0 = new System.Windows.Forms.Button();
            this.btn9 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn1 = new System.Windows.Forms.Button();
            this.grpZorluk = new System.Windows.Forms.GroupBox();
            this.btn5Hane = new System.Windows.Forms.Button();
            this.btn4Hane = new System.Windows.Forms.Button();
            this.btn3Hane = new System.Windows.Forms.Button();
            this.btnYenidenBaslat = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.btnBilgi = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grpKlavye.SuspendLayout();
            this.grpZorluk.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTahmin
            // 
            this.txtTahmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.txtTahmin.Location = new System.Drawing.Point(30, 80);
            this.txtTahmin.Name = "txtTahmin";
            this.txtTahmin.Size = new System.Drawing.Size(200, 53);
            this.txtTahmin.TabIndex = 0;
            this.txtTahmin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnTahminEt
            // 
            this.btnTahminEt.BackColor = System.Drawing.Color.SeaGreen;
            this.btnTahminEt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btnTahminEt.ForeColor = System.Drawing.Color.White;
            this.btnTahminEt.Location = new System.Drawing.Point(240, 80);
            this.btnTahminEt.Name = "btnTahminEt";
            this.btnTahminEt.Size = new System.Drawing.Size(120, 44);
            this.btnTahminEt.TabIndex = 1;
            this.btnTahminEt.Text = "TAHMİN ET";
            this.btnTahminEt.UseVisualStyleBackColor = false;
            this.btnTahminEt.Click += new System.EventHandler(this.btnTahminEt_Click);
            // 
            // rtbTahminler
            // 
            this.rtbTahminler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.rtbTahminler.Location = new System.Drawing.Point(30, 140);
            this.rtbTahminler.Name = "rtbTahminler";
            this.rtbTahminler.Size = new System.Drawing.Size(430, 280);
            this.rtbTahminler.TabIndex = 2;
            this.rtbTahminler.Text = "";
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblPuan.Location = new System.Drawing.Point(30, 440);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(128, 29);
            this.lblPuan.TabIndex = 3;
            this.lblPuan.Text = "Puan: 100";
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.DarkRed;
            this.lblSure.Location = new System.Drawing.Point(300, 440);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(96, 29);
            this.lblSure.TabIndex = 4;
            this.lblSure.Text = "Süre: 0";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(480, 40);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(320, 260);
            this.dataGridView1.TabIndex = 5;
            // 
            // labelBaslik
            // 
            this.labelBaslik.AutoSize = true;
            this.labelBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.labelBaslik.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.labelBaslik.Location = new System.Drawing.Point(480, 20);
            this.labelBaslik.Name = "labelBaslik";
            this.labelBaslik.Size = new System.Drawing.Size(126, 20);
            this.labelBaslik.TabIndex = 6;
            this.labelBaslik.Text = "En İyi 50 Skor";
            // 
            // grpKlavye
            // 
            this.grpKlavye.Controls.Add(this.btnSil);
            this.grpKlavye.Controls.Add(this.btn0);
            this.grpKlavye.Controls.Add(this.btn9);
            this.grpKlavye.Controls.Add(this.btn8);
            this.grpKlavye.Controls.Add(this.btn7);
            this.grpKlavye.Controls.Add(this.btn6);
            this.grpKlavye.Controls.Add(this.btn5);
            this.grpKlavye.Controls.Add(this.btn4);
            this.grpKlavye.Controls.Add(this.btn3);
            this.grpKlavye.Controls.Add(this.btn2);
            this.grpKlavye.Controls.Add(this.btn1);
            this.grpKlavye.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.grpKlavye.Location = new System.Drawing.Point(480, 310);
            this.grpKlavye.Name = "grpKlavye";
            this.grpKlavye.Size = new System.Drawing.Size(320, 175);
            this.grpKlavye.TabIndex = 7;
            this.grpKlavye.TabStop = false;
            this.grpKlavye.Text = "Ekran Klavyesi";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(210, 120);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(90, 40);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "SİL (C)";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btn0
            // 
            this.btn0.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.btn0.Location = new System.Drawing.Point(115, 120);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(90, 40);
            this.btn0.TabIndex = 9;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(210, 80);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(90, 30);
            this.btn9.TabIndex = 8;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(115, 80);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(90, 30);
            this.btn8.TabIndex = 7;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(20, 80);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(90, 30);
            this.btn7.TabIndex = 6;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(210, 50);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(90, 30);
            this.btn6.TabIndex = 5;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(115, 50);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(90, 30);
            this.btn5.TabIndex = 4;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(20, 50);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(90, 30);
            this.btn4.TabIndex = 3;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(210, 20);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(90, 30);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(115, 20);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(90, 30);
            this.btn2.TabIndex = 1;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(20, 20);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(90, 30);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // grpZorluk
            // 
            this.grpZorluk.Controls.Add(this.btn5Hane);
            this.grpZorluk.Controls.Add(this.btn4Hane);
            this.grpZorluk.Controls.Add(this.btn3Hane);
            this.grpZorluk.Location = new System.Drawing.Point(30, 10);
            this.grpZorluk.Name = "grpZorluk";
            this.grpZorluk.Size = new System.Drawing.Size(330, 60);
            this.grpZorluk.TabIndex = 11;
            this.grpZorluk.TabStop = false;
            this.grpZorluk.Text = "Zorluk Seçimi (Haneli)";
            // 
            // btn5Hane
            // 
            this.btn5Hane.BackColor = System.Drawing.Color.LightGray;
            this.btn5Hane.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn5Hane.Location = new System.Drawing.Point(220, 20);
            this.btn5Hane.Name = "btn5Hane";
            this.btn5Hane.Size = new System.Drawing.Size(90, 30);
            this.btn5Hane.TabIndex = 2;
            this.btn5Hane.Text = "5 Haneli";
            this.btn5Hane.UseVisualStyleBackColor = false;
            this.btn5Hane.Click += new System.EventHandler(this.btn5Hane_Click);
            // 
            // btn4Hane
            // 
            this.btn4Hane.BackColor = System.Drawing.Color.LightGray;
            this.btn4Hane.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn4Hane.Location = new System.Drawing.Point(120, 20);
            this.btn4Hane.Name = "btn4Hane";
            this.btn4Hane.Size = new System.Drawing.Size(90, 30);
            this.btn4Hane.TabIndex = 1;
            this.btn4Hane.Text = "4 Haneli";
            this.btn4Hane.UseVisualStyleBackColor = false;
            this.btn4Hane.Click += new System.EventHandler(this.btn4Hane_Click);
            // 
            // btn3Hane
            // 
            this.btn3Hane.BackColor = System.Drawing.Color.LightGray;
            this.btn3Hane.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn3Hane.Location = new System.Drawing.Point(20, 20);
            this.btn3Hane.Name = "btn3Hane";
            this.btn3Hane.Size = new System.Drawing.Size(90, 30);
            this.btn3Hane.TabIndex = 0;
            this.btn3Hane.Text = "3 Haneli";
            this.btn3Hane.UseVisualStyleBackColor = false;
            this.btn3Hane.Click += new System.EventHandler(this.btn3Hane_Click);
            // 
            // btnYenidenBaslat
            // 
            this.btnYenidenBaslat.BackColor = System.Drawing.Color.Goldenrod;
            this.btnYenidenBaslat.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnYenidenBaslat.ForeColor = System.Drawing.Color.White;
            this.btnYenidenBaslat.Location = new System.Drawing.Point(480, 491);
            this.btnYenidenBaslat.Name = "btnYenidenBaslat";
            this.btnYenidenBaslat.Size = new System.Drawing.Size(150, 49);
            this.btnYenidenBaslat.TabIndex = 12;
            this.btnYenidenBaslat.Text = "YENİDEN BAŞLAT";
            this.btnYenidenBaslat.UseVisualStyleBackColor = false;
            this.btnYenidenBaslat.Click += new System.EventHandler(this.btnYenidenBaslat_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Crimson;
            this.btnCikis.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(650, 500);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(150, 40);
            this.btnCikis.TabIndex = 13;
            this.btnCikis.Text = "ÇIKIŞ";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // btnBilgi
            // 
            this.btnBilgi.BackColor = System.Drawing.Color.SteelBlue;
            this.btnBilgi.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnBilgi.ForeColor = System.Drawing.Color.White;
            this.btnBilgi.Location = new System.Drawing.Point(366, 20);
            this.btnBilgi.Name = "btnBilgi";
            this.btnBilgi.Size = new System.Drawing.Size(94, 48);
            this.btnBilgi.TabIndex = 14;
            this.btnBilgi.Text = "Nasıl Oynanır?";
            this.btnBilgi.UseVisualStyleBackColor = false;
            this.btnBilgi.Click += new System.EventHandler(this.btnBilgi_Click);
            // 
            // AnaOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(830, 560);
            this.Controls.Add(this.btnBilgi);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnYenidenBaslat);
            this.Controls.Add(this.grpZorluk);
            this.Controls.Add(this.grpKlavye);
            this.Controls.Add(this.labelBaslik);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.rtbTahminler);
            this.Controls.Add(this.btnTahminEt);
            this.Controls.Add(this.txtTahmin);
            this.Name = "AnaOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sayı Tahmin Oyunu";
            this.Load += new System.EventHandler(this.AnaOyun_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grpKlavye.ResumeLayout(false);
            this.grpZorluk.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTahmin;
        private System.Windows.Forms.Button btnTahminEt;
        private System.Windows.Forms.RichTextBox rtbTahminler;
        private System.Windows.Forms.Label lblPuan;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label labelBaslik;
        private System.Windows.Forms.GroupBox grpKlavye;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btn0;
        private System.Windows.Forms.Button btn9;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.GroupBox grpZorluk;
        private System.Windows.Forms.Button btn5Hane;
        private System.Windows.Forms.Button btn4Hane;
        private System.Windows.Forms.Button btn3Hane;
        private System.Windows.Forms.Button btnYenidenBaslat;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Button btnBilgi;
    }
}