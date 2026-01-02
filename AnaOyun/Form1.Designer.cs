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
            this.listBoxTahminler = new System.Windows.Forms.ListBox();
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
            this.radio3 = new System.Windows.Forms.RadioButton();
            this.radio4 = new System.Windows.Forms.RadioButton();
            this.radio5 = new System.Windows.Forms.RadioButton();
            this.grpAyarlar = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.grpKlavye.SuspendLayout();
            this.grpAyarlar.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTahmin
            // 
            this.txtTahmin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            this.txtTahmin.Location = new System.Drawing.Point(30, 60);
            this.txtTahmin.Name = "txtTahmin";
            this.txtTahmin.Size = new System.Drawing.Size(200, 38);
            this.txtTahmin.TabIndex = 0;
            this.txtTahmin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnTahminEt
            // 
            this.btnTahminEt.BackColor = System.Drawing.Color.ForestGreen;
            this.btnTahminEt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnTahminEt.ForeColor = System.Drawing.Color.White;
            this.btnTahminEt.Location = new System.Drawing.Point(240, 60);
            this.btnTahminEt.Name = "btnTahminEt";
            this.btnTahminEt.Size = new System.Drawing.Size(100, 38);
            this.btnTahminEt.TabIndex = 1;
            this.btnTahminEt.Text = "TAHMİN ET";
            this.btnTahminEt.UseVisualStyleBackColor = false;
            this.btnTahminEt.Click += new System.EventHandler(this.btnTahminEt_Click);
            // 
            // listBoxTahminler
            // 
            this.listBoxTahminler.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.listBoxTahminler.FormattingEnabled = true;
            this.listBoxTahminler.ItemHeight = 16;
            this.listBoxTahminler.Location = new System.Drawing.Point(30, 110);
            this.listBoxTahminler.Name = "listBoxTahminler";
            this.listBoxTahminler.Size = new System.Drawing.Size(310, 260);
            this.listBoxTahminler.TabIndex = 2;
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblPuan.ForeColor = System.Drawing.Color.Blue;
            this.lblPuan.Location = new System.Drawing.Point(30, 385);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(91, 20);
            this.lblPuan.TabIndex = 3;
            this.lblPuan.Text = "Puan: 100";
            // 
            // lblSure
            // 
            this.lblSure.AutoSize = true;
            this.lblSure.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.Red;
            this.lblSure.Location = new System.Drawing.Point(200, 385);
            this.lblSure.Name = "lblSure";
            this.lblSure.Size = new System.Drawing.Size(66, 20);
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
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(360, 50);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(280, 150);
            this.dataGridView1.TabIndex = 5;
            // 
            // labelBaslik
            // 
            this.labelBaslik.AutoSize = true;
            this.labelBaslik.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.labelBaslik.Location = new System.Drawing.Point(360, 20);
            this.labelBaslik.Name = "labelBaslik";
            this.labelBaslik.Size = new System.Drawing.Size(130, 24);
            this.labelBaslik.TabIndex = 6;
            this.labelBaslik.Text = "En İyi 5 Skor";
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
            this.grpKlavye.Location = new System.Drawing.Point(360, 210);
            this.grpKlavye.Name = "grpKlavye";
            this.grpKlavye.Size = new System.Drawing.Size(280, 160);
            this.grpKlavye.TabIndex = 7;
            this.grpKlavye.TabStop = false;
            this.grpKlavye.Text = "Sayı Klavyesi";
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.Location = new System.Drawing.Point(190, 110);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 40);
            this.btnSil.TabIndex = 10;
            this.btnSil.Text = "SİL (C)";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btn0
            // 
            this.btn0.Location = new System.Drawing.Point(100, 110);
            this.btn0.Name = "btn0";
            this.btn0.Size = new System.Drawing.Size(75, 40);
            this.btn0.TabIndex = 9;
            this.btn0.Text = "0";
            this.btn0.UseVisualStyleBackColor = true;
            this.btn0.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn9
            // 
            this.btn9.Location = new System.Drawing.Point(190, 80);
            this.btn9.Name = "btn9";
            this.btn9.Size = new System.Drawing.Size(75, 23);
            this.btn9.TabIndex = 8;
            this.btn9.Text = "9";
            this.btn9.UseVisualStyleBackColor = true;
            this.btn9.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn8
            // 
            this.btn8.Location = new System.Drawing.Point(100, 80);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(75, 23);
            this.btn8.TabIndex = 7;
            this.btn8.Text = "8";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(10, 80);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(75, 23);
            this.btn7.TabIndex = 6;
            this.btn7.Text = "7";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(190, 50);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(75, 23);
            this.btn6.TabIndex = 5;
            this.btn6.Text = "6";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(100, 50);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(75, 23);
            this.btn5.TabIndex = 4;
            this.btn5.Text = "5";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(10, 50);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(75, 23);
            this.btn4.TabIndex = 3;
            this.btn4.Text = "4";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(190, 20);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(75, 23);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "3";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(100, 20);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(75, 23);
            this.btn2.TabIndex = 1;
            this.btn2.Text = "2";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(10, 20);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(75, 23);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "1";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.RakamButonu_Click);
            // 
            // radio3
            // 
            this.radio3.AutoSize = true;
            this.radio3.Checked = true;
            this.radio3.Location = new System.Drawing.Point(10, 20);
            this.radio3.Name = "radio3";
            this.radio3.Size = new System.Drawing.Size(65, 17);
            this.radio3.TabIndex = 8;
            this.radio3.TabStop = true;
            this.radio3.Text = "3 Haneli";
            this.radio3.UseVisualStyleBackColor = true;
            this.radio3.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            // 
            // radio4
            // 
            this.radio4.AutoSize = true;
            this.radio4.Location = new System.Drawing.Point(90, 20);
            this.radio4.Name = "radio4";
            this.radio4.Size = new System.Drawing.Size(65, 17);
            this.radio4.TabIndex = 9;
            this.radio4.Text = "4 Haneli";
            this.radio4.UseVisualStyleBackColor = true;
            this.radio4.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            // 
            // radio5
            // 
            this.radio5.AutoSize = true;
            this.radio5.Location = new System.Drawing.Point(170, 20);
            this.radio5.Name = "radio5";
            this.radio5.Size = new System.Drawing.Size(65, 17);
            this.radio5.TabIndex = 10;
            this.radio5.Text = "5 Haneli";
            this.radio5.UseVisualStyleBackColor = true;
            this.radio5.CheckedChanged += new System.EventHandler(this.radio_CheckedChanged);
            // 
            // grpAyarlar
            // 
            this.grpAyarlar.Controls.Add(this.radio3);
            this.grpAyarlar.Controls.Add(this.radio5);
            this.grpAyarlar.Controls.Add(this.radio4);
            this.grpAyarlar.Location = new System.Drawing.Point(30, 10);
            this.grpAyarlar.Name = "grpAyarlar";
            this.grpAyarlar.Size = new System.Drawing.Size(300, 45);
            this.grpAyarlar.TabIndex = 11;
            this.grpAyarlar.TabStop = false;
            this.grpAyarlar.Text = "Zorluk Seçimi";
            // 
            // AnaOyun
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 420);
            this.Controls.Add(this.grpAyarlar);
            this.Controls.Add(this.grpKlavye);
            this.Controls.Add(this.labelBaslik);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lblSure);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.listBoxTahminler);
            this.Controls.Add(this.btnTahminEt);
            this.Controls.Add(this.txtTahmin);
            this.Name = "AnaOyun";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sayı Tahmin Oyunu";
            this.Load += new System.EventHandler(this.AnaOyun_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.grpKlavye.ResumeLayout(false);
            this.grpAyarlar.ResumeLayout(false);
            this.grpAyarlar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtTahmin;
        private System.Windows.Forms.Button btnTahminEt;
        private System.Windows.Forms.ListBox listBoxTahminler;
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
        private System.Windows.Forms.RadioButton radio3;
        private System.Windows.Forms.RadioButton radio4;
        private System.Windows.Forms.RadioButton radio5;
        private System.Windows.Forms.GroupBox grpAyarlar;
    }
}