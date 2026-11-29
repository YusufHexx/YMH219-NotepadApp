using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotePad
{
    internal class Not
    {
        //Bu sınıf notlar için model sınıfını oluşturuyor. Yani bir not'ta bulunması gereken özellikler, değişkenler
        //Değişken tanımlamalarını yapıyoruz
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi {  get; set; }

        public Not() { } //JSON Deserialize(serileştirmeyi tersine çevirme) işlemi için kurucu(constructor) metot tanımladık.

        public Not(string baslik, string icerik)
        {
            Baslik = baslik;
            Icerik = icerik;
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = DateTime.Now;
        }

        public override string ToString() //string metodunu override ettik, tarihi aşağıdaki formatta yazacak. Override etmeseydik ListBox satırlarında notların başlığı yerine sınıfın tam adını yazardı.
        {
            return $"{Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}
