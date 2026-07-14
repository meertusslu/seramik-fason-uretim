namespace SeramikFasonUretim
{
    public class FasonUretici : Firma
    {
        // PDF: (İşçilik * Adet) * 1.18 KDV
        public override decimal IslemTutariHesapla(int adet) => (BirimMaliyet * adet) * 1.18m;
    }
}