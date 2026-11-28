using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NotePad
{
    //Bu dosyada JSON kaydetme/yükleme işlemi , ayrı olarak da .txt dışa aktarma ve hata yönetimi yapılıyor
    internal class DosyaYoneticisi
    {
        private readonly string _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "notlar.json"); // Notlar uygulamanın ana dizininde oluşturuluyor.Dosya yolu ataması

        private void NotlariKaydet(List<Not> notlar)
        {
            try //try catch ile notları oluşturup kaydını yapıyoruz, hata alırsak yakalamamızı sağlıyor.
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string jsonVerisi = JsonSerializer.Serialize(notlar, secenekler); //Json verisini oluşturuyoruz
                File.WriteAllText(_dosyaYolu, jsonVerisi, Encoding.UTF8); //UTF 8 formatında dosyayolu'na veriyi kaydediyor.
            }
            catch(Exception ex) 
            {
                throw new Exception($"Notlar kaydedilirken dosya hatası! Hata kodu : {ex.Message}");
            }
        }

        public List<Not> NotlariYukle()
        {
            try
            {
                //Eğer uygulamayı ilk kez açıyorsak ve dosya yoksa boş liste döndür
                if (!File.Exists(_dosyaYolu)) return new List<Not>();

                string jsonVerisi = File.ReadAllText(_dosyaYolu, Encoding.UTF8);
                
                //jsonVerisi boş,null yada sadece boşluk varsa yeni list oluştur.
                if (string.IsNullOrWhiteSpace(jsonVerisi)) return new List<Not>();

                return JsonSerializer.Deserialize<List<Not>>(jsonVerisi) ?? new List<Not>();
            }
            catch (JsonException)
            {
                throw new Exception("Kayıt dosyası (notlar.json) bozuk olduğu için okunamadı.");
            }
            catch (Exception ex)
            {
                throw new Exception($"Notlar yüklenirken beklenmeyen bir hata oluştu: {ex.Message}");
            }
        }

        public void TxtOlarakDisaAktar(Not seciliNot, string hedefDosyaYolu)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(hedefDosyaYolu, false, Encoding.UTF8))
                {
                    writer.WriteLine($"Başlık: {seciliNot.Baslik}");
                    writer.WriteLine($"Oluşturma tarihi: {seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm}");
                    writer.WriteLine($"Son düzenleme: {seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}");
                    writer.WriteLine(new string('-', 40));
                    writer.WriteLine(seciliNot.Icerik);
                }
            }
            catch(Exception ex)
            {
                throw new Exception($"Dışa aktarma başarısız: {ex.Message}");
            }
        }
    }
}
