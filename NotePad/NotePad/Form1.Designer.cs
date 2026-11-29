namespace NotePad
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtArama = new System.Windows.Forms.TextBox();
            this.lstNotlar = new System.Windows.Forms.ListBox();
            this.txtBaslik = new System.Windows.Forms.TextBox();
            this.lblTarihBilgisi = new System.Windows.Forms.Label();
            this.rtbIcerik = new System.Windows.Forms.RichTextBox();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblAramaBaslik = new System.Windows.Forms.Label();
            this.lblBaslikEtiket = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtArama
            // 
            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtArama.Location = new System.Drawing.Point(14, 29);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(223, 25);
            this.txtArama.TabIndex = 1;
            this.txtArama.TextChanged += new System.EventHandler(this.txtArama_TextChanged);
            // 
            // lstNotlar
            // 
            this.lstNotlar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstNotlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstNotlar.FormattingEnabled = true;
            this.lstNotlar.ItemHeight = 17;
            this.lstNotlar.Location = new System.Drawing.Point(14, 59);
            this.lstNotlar.Name = "lstNotlar";
            this.lstNotlar.Size = new System.Drawing.Size(223, 344);
            this.lstNotlar.TabIndex = 2;
            this.lstNotlar.SelectedIndexChanged += new System.EventHandler(this.lstNotlar_SelectedIndexChanged);
            // 
            // txtBaslik
            // 
            this.txtBaslik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtBaslik.Location = new System.Drawing.Point(254, 29);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(478, 27);
            this.txtBaslik.TabIndex = 4;
            // 
            // lblTarihBilgisi
            // 
            this.lblTarihBilgisi.AutoSize = true;
            this.lblTarihBilgisi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblTarihBilgisi.ForeColor = System.Drawing.Color.DimGray;
            this.lblTarihBilgisi.Location = new System.Drawing.Point(254, 59);
            this.lblTarihBilgisi.Name = "lblTarihBilgisi";
            this.lblTarihBilgisi.Size = new System.Drawing.Size(52, 15);
            this.lblTarihBilgisi.TabIndex = 5;
            this.lblTarihBilgisi.Text = "Yeni Not";
            // 
            // rtbIcerik
            // 
            this.rtbIcerik.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.rtbIcerik.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.rtbIcerik.Location = new System.Drawing.Point(254, 78);
            this.rtbIcerik.Name = "rtbIcerik";
            this.rtbIcerik.Size = new System.Drawing.Size(478, 297);
            this.rtbIcerik.TabIndex = 6;
            this.rtbIcerik.Text = "";
            // 
            // btnYeni
            // 
            this.btnYeni.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnYeni.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.btnYeni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeni.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnYeni.Location = new System.Drawing.Point(254, 384);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(99, 30);
            this.btnYeni.TabIndex = 7;
            this.btnYeni.Text = "+ Yeni Not";
            this.btnYeni.UseVisualStyleBackColor = false;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(359, 384);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(137, 30);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "Kaydet / Güncelle";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // btnSil
            // 
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSil.BackColor = System.Drawing.Color.IndianRed;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(502, 384);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(83, 30);
            this.btnSil.TabIndex = 9;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnDisaAktar
            // 
            this.btnDisaAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDisaAktar.BackColor = System.Drawing.Color.SteelBlue;
            this.btnDisaAktar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisaAktar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDisaAktar.ForeColor = System.Drawing.Color.White;
            this.btnDisaAktar.Location = new System.Drawing.Point(587, 384);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(111, 30);
            this.btnDisaAktar.TabIndex = 10;
            this.btnDisaAktar.Text = ".txt Dışa Aktar";
            this.btnDisaAktar.UseVisualStyleBackColor = false;
            this.btnDisaAktar.Click += new System.EventHandler(this.btnDisaAktar_Click);
            // 
            // lblDurum
            // 
            this.lblDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDurum.AutoSize = true;
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDurum.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblDurum.Location = new System.Drawing.Point(14, 428);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(37, 15);
            this.lblDurum.TabIndex = 11;
            this.lblDurum.Text = "Hazır.";
            // 
            // lblAramaBaslik
            // 
            this.lblAramaBaslik.AutoSize = true;
            this.lblAramaBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAramaBaslik.Location = new System.Drawing.Point(14, 12);
            this.lblAramaBaslik.Name = "lblAramaBaslik";
            this.lblAramaBaslik.Size = new System.Drawing.Size(80, 15);
            this.lblAramaBaslik.TabIndex = 0;
            this.lblAramaBaslik.Text = "Notlarda Ara:";
            // 
            // lblBaslikEtiket
            // 
            this.lblBaslikEtiket.AutoSize = true;
            this.lblBaslikEtiket.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBaslikEtiket.Location = new System.Drawing.Point(254, 12);
            this.lblBaslikEtiket.Name = "lblBaslikEtiket";
            this.lblBaslikEtiket.Size = new System.Drawing.Size(69, 15);
            this.lblBaslikEtiket.TabIndex = 3;
            this.lblBaslikEtiket.Text = "Not Başlığı:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FloralWhite;
            this.ClientSize = new System.Drawing.Size(747, 452);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.rtbIcerik);
            this.Controls.Add(this.lblTarihBilgisi);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.lblBaslikEtiket);
            this.Controls.Add(this.lstNotlar);
            this.Controls.Add(this.txtArama);
            this.Controls.Add(this.lblAramaBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimumSize = new System.Drawing.Size(671, 387);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YusufHEX Not Defteri Uygulaması";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Label lblTarihBilgisi;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblAramaBaslik;
        private System.Windows.Forms.Label lblBaslikEtiket;
    }
}

