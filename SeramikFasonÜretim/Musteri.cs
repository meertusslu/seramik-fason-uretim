namespace SeramikFasonUretim
{
    public class Musteri : Firma, ILojistik
    {
        // PDF: Adet > 100 ise %10 İskonto
        public override decimal IslemTutariHesapla(int adet)
        {
            decimal hamTutar = BirimMaliyet * adet;
            if (adet > 100) hamTutar *= 0.90m;
            return hamTutar;
        }
        public int SevkiyatSuresiHesapla() => 1;
    }
}