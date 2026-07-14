namespace SeramikFasonUretim
{
    public class Tedarikci : Firma, ILojistik
    {
        // PDF: (BirimFiyat * Adet) + Nakliye
        public override decimal IslemTutariHesapla(int adet) => (BirimMaliyet * adet) + 500;
        public int SevkiyatSuresiHesapla() => 3;
    }
}