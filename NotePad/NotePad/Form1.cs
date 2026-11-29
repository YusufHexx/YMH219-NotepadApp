using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NotePad
{
    public partial class Form1 : Form
    {
        //Koruma amaçlı oluşturduğumuz nesneler private, dışarıdan erişilmesin.
        private List<Not> _tumNotlar = new List<Not>();
        private readonly DosyaYoneticisi _dosyaYoneticisi = new DosyaYoneticisi();
        private Not _seciliNot = null;

        public Form1()
        {
            InitializeComponent();
        }

        // Uygulamayı açtığımızda notların oto yüklenmesi
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _tumNotlar = _dosyaYoneticisi.NotlariYukle();
                ListeyiGuncelle();
                DurumGoster($"{_tumNotlar.Count} adet not başarıyla yüklendi.");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Yükleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumGoster("Notlar yüklenirken hata oluştu.");
            }
            
        }

        // Yeni not oluşturmak için formu temizleme
        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            DurumGoster("Yeni not oluşturmak için başlık ve içerik girin.");
        }

        //Ekleme ve güncelleme işlemi + oto JSON kaydı
        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string baslik = txtBaslik.Text.Trim();
            string icerik = rtbIcerik.Text.Trim();

            if (string.IsNullOrEmpty(baslik))
            {
                MessageBox.Show("Lütfen not için bir başlık girin(Not başlıksız olur mu?)!", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBaslik.Focus();
                return;
            }

            if(_seciliNot == null)
            {
                Not yeniNot = new Not(baslik, icerik);
                _tumNotlar.Add(yeniNot);
                _seciliNot = yeniNot;
                DurumGoster("Yeni not eklendi ve kaydedildi.");
            }
            else
            {
                _seciliNot.Baslik = baslik;
                _seciliNot.Icerik = icerik;
                _seciliNot.DuzenlemeTarihi = DateTime.Now;
                DurumGoster("Not güncellendi ve kaydedildi.");
            }

            VerileriDiskeYaz();
            ListeyiGuncelle();
            lblTarihBilgisi.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
        }

        //Seçtiğimiz notu silme
        private void btnSil_Click(object sender, EventArgs e)
        {
            if(_seciliNot == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                $"'{_seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if(onay == DialogResult.Yes)
            {
                _tumNotlar.Remove(_seciliNot);
                VerileriDiskeYaz();
                FormuTemizle();
                ListeyiGuncelle();
                DurumGoster("Not silindi!");
            }
        }

        //.txt olarak dışa aktarma
        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if(_seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için önce listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.text)|*.txt";
                sfd.FileName = $"{_seciliNot.Baslik}.txt";
                sfd.Title = "Notu Dışa Aktar";

                if(sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _dosyaYoneticisi.TxtOlarakDisaAktar(_seciliNot, sfd.FileName);
                        DurumGoster($"'{_seciliNot.Baslik}.txt' başarıyla dışa aktarıldı.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Dışa Aktarma Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        //ListBox dan not seçtiğimizde alanların doldurulması
        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lstNotlar.SelectedItem is Not secilen)
            {
                _seciliNot = secilen;
                txtBaslik.Text = _seciliNot.Baslik;
                rtbIcerik.Text = _seciliNot.Icerik;
                lblTarihBilgisi.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd:MM:yyyy HH:mm} | Düzenleme : {_seciliNot.DuzenlemeTarihi:dd:MM:yyyy HH:mm}";
                DurumGoster($"'{_seciliNot.Baslik}' seçildi");
            }
        }
        
        //Anlık arama ve Filtreleme
        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListeyiGuncelle();
        }


        // ----- Metotlar -----

        private void VerileriDiskeYaz()
        {
            try
            {
                _dosyaYoneticisi.NotlariKaydet(_tumNotlar);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListeyiGuncelle()
        {
            string aramaMetni = txtArama.Text.Trim().ToLower();

            var filtrelenmisListe = string.IsNullOrEmpty(aramaMetni)
                ? _tumNotlar : _tumNotlar.Where(n => n.Baslik.ToLower().Contains(aramaMetni) ||
                                                     n.Icerik.ToLower().Contains(aramaMetni)).ToList();

            //En son düzenlediğimiz not en üstte görünsün
            filtrelenmisListe = filtrelenmisListe.OrderByDescending(n => n.DuzenlemeTarihi).ToList();

            lstNotlar.DataSource = null;
            lstNotlar.DataSource = filtrelenmisListe;
        }

        private void FormuTemizle()
        {
            _seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarihBilgisi.Text = "Yeni Not";
            txtBaslik.Focus();
        }

        private void DurumGoster(string mesaj)
        {
            lblDurum.Text = $"[{DateTime.Now:HH:mm:ss}] {mesaj}";
        }
    }
}
