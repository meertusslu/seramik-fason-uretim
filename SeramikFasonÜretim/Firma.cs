using System;

namespace SeramikFasonUretim
{
    public abstract class Firma
    {
        public string Unvan { get; set; }
        public string FirmaTipi { get; set; }

        // KAPSÜLLEME: Şehir boş geçilemez
        private string _sehir;
        public string Sehir
        {
            get { return _sehir; }
            set { _sehir = string.IsNullOrWhiteSpace(value) ? "Belirtilmemiş" : value; }
        }

        // KAPSÜLLEME: Birim maliyet negatif olamaz
        private decimal _birimMaliyet;
        public decimal BirimMaliyet
        {
            get { return _birimMaliyet; }
            set { _birimMaliyet = value < 0 ? 0 : value; }
        }

        // POLİMORFİZM: Soyut Metot Tanımı
        public abstract decimal IslemTutariHesapla(int adet);
    }
}