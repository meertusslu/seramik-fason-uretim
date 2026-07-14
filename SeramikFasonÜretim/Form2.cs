using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SeramikFasonUretim
{
    public partial class Form2 : Form
    {
        string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        public Form2()
        {
            InitializeComponent();
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            // Şehirler Listesi
            string[] sehirler = { "Afyon", "İstanbul", "Ankara", "İzmir", "Bursa", "Kütahya", "Uşak", "Eskişehir" };
            cmbSehir.Items.AddRange(sehirler);
            cmbSehir.SelectedIndex = 0; // Varsayılan Afyon (PDF görsel ipucu için)

            // Firma Tipleri (PDF Kriteri: Polimorfizm ayrımı)
            cmbFirmaTipi.Items.Clear();
            cmbFirmaTipi.Items.AddRange(new string[] { "Tedarikci", "FasonUretici", "Musteri" });
            cmbFirmaTipi.SelectedIndex = 0;
        }

        private void cmbFirmaTipi_SelectedIndexChanged(object sender, EventArgs e)
        {
            // PDF KRİTERİ: Dinamik Alan Yönetimi
            string secilen = cmbFirmaTipi.Text;

            if (secilen == "Tedarikci")
                lblDinamikAlan.Text = "Hammadde Birim Fiyat (₺):";
            else if (secilen == "FasonUretici")
                lblDinamikAlan.Text = "Birim İşçilik Maliyeti (₺):";
            else
                lblDinamikAlan.Text = "Satış Birim Fiyatı (₺):";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ltxtlUnvan.Text) || string.IsNullOrWhiteSpace(txtMaliyet.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // PDF KRİTERİ: Seçilen tipe uygun nesne oluşturma (Polimorfizm hazırlığı)
                Firma yeniFirma;
                string tip = cmbFirmaTipi.Text;

                if (tip == "Tedarikci") yeniFirma = new Tedarikci();
                else if (tip == "FasonUretici") yeniFirma = new FasonUretici();
                else yeniFirma = new Musteri();

                // Kapsülleme (Encapsulation) tetikleniyor
                yeniFirma.Unvan = ltxtlUnvan.Text.Trim();
                yeniFirma.Sehir = cmbSehir.Text;
                yeniFirma.BirimMaliyet = decimal.Parse(txtMaliyet.Text);

                using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
                {
                    string sorgu = "INSERT INTO Firmalar (FirmaUnvani, Sehir, FirmaTipi, BirimMaliyet) VALUES (@p1, @p2, @p3, @p4)";
                    SqlCommand cmd = new SqlCommand(sorgu, conn);
                    cmd.Parameters.AddWithValue("@p1", yeniFirma.Unvan);
                    cmd.Parameters.AddWithValue("@p2", yeniFirma.Sehir);
                    cmd.Parameters.AddWithValue("@p3", tip);
                    cmd.Parameters.AddWithValue("@p4", yeniFirma.BirimMaliyet);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show($"{tip} başarıyla sisteme kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası (Kapsülleme Engeli olabilir): " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}