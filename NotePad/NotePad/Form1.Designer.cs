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
            this.rtbIcerik = new System.Windows.Forms.RichTextBox();
            this.lblTarihBilgisi = new System.Windows.Forms.Label();
            this.btnYeni = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.btnDisaAktar = new System.Windows.Forms.Button();
            this.lblDurum = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtArama
            // 
            this.txtArama.Location = new System.Drawing.Point(39, 49);
            this.txtArama.Name = "txtArama";
            this.txtArama.Size = new System.Drawing.Size(120, 20);
            this.txtArama.TabIndex = 0;
            this.txtArama.Text = "Başlık veya İçerikte Ara";
            // 
            // lstNotlar
            // 
            this.lstNotlar.FormattingEnabled = true;
            this.lstNotlar.Location = new System.Drawing.Point(39, 99);
            this.lstNotlar.Name = "lstNotlar";
            this.lstNotlar.Size = new System.Drawing.Size(293, 238);
            this.lstNotlar.TabIndex = 1;
            // 
            // txtBaslik
            // 
            this.txtBaslik.Location = new System.Drawing.Point(377, 49);
            this.txtBaslik.Name = "txtBaslik";
            this.txtBaslik.Size = new System.Drawing.Size(100, 20);
            this.txtBaslik.TabIndex = 2;
            this.txtBaslik.Text = "Not başlığını giriniz";
            // 
            // rtbIcerik
            // 
            this.rtbIcerik.Location = new System.Drawing.Point(377, 132);
            this.rtbIcerik.Name = "rtbIcerik";
            this.rtbIcerik.Size = new System.Drawing.Size(280, 118);
            this.rtbIcerik.TabIndex = 3;
            this.rtbIcerik.Text = "Not içeriği";
            // 
            // lblTarihBilgisi
            // 
            this.lblTarihBilgisi.AutoSize = true;
            this.lblTarihBilgisi.Location = new System.Drawing.Point(374, 99);
            this.lblTarihBilgisi.Name = "lblTarihBilgisi";
            this.lblTarihBilgisi.Size = new System.Drawing.Size(59, 13);
            this.lblTarihBilgisi.TabIndex = 4;
            this.lblTarihBilgisi.Text = "Tarih bilgisi";
            // 
            // btnYeni
            // 
            this.btnYeni.Location = new System.Drawing.Point(377, 273);
            this.btnYeni.Name = "btnYeni";
            this.btnYeni.Size = new System.Drawing.Size(109, 22);
            this.btnYeni.TabIndex = 5;
            this.btnYeni.Text = "Yeni Not";
            this.btnYeni.UseVisualStyleBackColor = true;
            this.btnYeni.Click += new System.EventHandler(this.btnYeni_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(548, 273);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(109, 24);
            this.btnKaydet.TabIndex = 6;
            this.btnKaydet.Text = "Kaydet/Güncelle";
            this.btnKaydet.UseVisualStyleBackColor = true;
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(377, 316);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(109, 23);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;
            // 
            // btnDisaAktar
            // 
            this.btnDisaAktar.Location = new System.Drawing.Point(548, 315);
            this.btnDisaAktar.Name = "btnDisaAktar";
            this.btnDisaAktar.Size = new System.Drawing.Size(109, 24);
            this.btnDisaAktar.TabIndex = 8;
            this.btnDisaAktar.Text = ".txt Dışa Aktar";
            this.btnDisaAktar.UseVisualStyleBackColor = true;
            // 
            // lblDurum
            // 
            this.lblDurum.AutoSize = true;
            this.lblDurum.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblDurum.Location = new System.Drawing.Point(55, 389);
            this.lblDurum.Name = "lblDurum";
            this.lblDurum.Size = new System.Drawing.Size(35, 13);
            this.lblDurum.TabIndex = 9;
            this.lblDurum.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 445);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.btnDisaAktar);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.btnYeni);
            this.Controls.Add(this.lblTarihBilgisi);
            this.Controls.Add(this.rtbIcerik);
            this.Controls.Add(this.txtBaslik);
            this.Controls.Add(this.lstNotlar);
            this.Controls.Add(this.txtArama);
            this.Name = "Form1";
            this.Text = "Form1";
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
    }
}

