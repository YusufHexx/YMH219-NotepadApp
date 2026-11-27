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
    }
}
