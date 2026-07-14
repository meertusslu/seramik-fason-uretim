using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace SeramikFasonUretim
{
    public partial class Form1 : Form
    {
        private readonly string baglantiCumlesi = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
            SetupVisualStyles();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            TumVerileriYenile();
        }

        public void TumVerileriYenile()
        {
            Listele();
            FinansalBilgileriGuncelle();


        }

        public void Listele()
        {
            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    conn.Open();

                    // 1. ANA TABLO: Kayıtlı Firmalar
                    string firmaSorgu = "SELECT FirmaID as [ID], FirmaUnvani as [Firma Adı], FirmaTipi as [Kategori], Sehir as [Şehir], BirimMaliyet as [Birim Fiyat] FROM Firmalar ORDER BY FirmaTipi";
                    SqlDataAdapter da = new SqlDataAdapter(firmaSorgu, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvTumFirmalar.DataSource = dt;

                    // 2. HAREKET TABLOSU: Toplam Tutar Kolonu Eklendi
                    // Veritabanındaki 'ToplamTutar' kolonunu [İşlem Tutarı] başlığıyla çekiyoruz
                    string hareketSorgu = @"SELECT FirmaAd as [İlgili Firma], 
                                           Tip as [İşlem Türü], 
                                           Miktar as [Miktar], 
                                           ToplamTutar as [İşlem Tutarı], 
                                           Tarih as [Tarih] 
                                    FROM Hareketler ORDER BY Tarih DESC";

                    SqlDataAdapter daHareket = new SqlDataAdapter(hareketSorgu, conn);
                    DataTable dtHareket = new DataTable();
                    daHareket.Fill(dtHareket);
                    dgvStoklar.DataSource = dtHareket;

                    // Tablo görünümünü güzelleştirmek için para birimi formatı uygulama (Opsiyonel)
                    if (dgvStoklar.Columns.Contains("İşlem Tutarı"))
                    {
                        dgvStoklar.Columns["İşlem Tutarı"].DefaultCellStyle.Format = "C2"; // Örn: 1.250,00 TL
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri listeleme hatası: " + ex.Message);
                }
            }
        }

        public void FinansalBilgileriGuncelle()
        {
            using (SqlConnection conn = new SqlConnection(baglantiCumlesi))
            {
                try
                {
                    conn.Open();
                    // Sorgu: ToplamTutar kolonu üzerinden polimorfik gelir/gider hesabı
                    string finansSorgu = @"
                SELECT 
                    SUM(CASE WHEN Tip IN ('Hammadde Alımı', 'Fasona Gönderim') THEN ToplamTutar ELSE 0 END) as Gider,
                    SUM(CASE WHEN Tip IN ('Müşteriye Satış', 'Üretimden Dönüş') THEN ToplamTutar ELSE 0 END) as Gelir
                FROM Hareketler";

                    SqlCommand cmd = new SqlCommand(finansSorgu, conn);
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            decimal gelir = dr["Gelir"] != DBNull.Value ? Convert.ToDecimal(dr["Gelir"]) : 0;
                            decimal gider = dr["Gider"] != DBNull.Value ? Convert.ToDecimal(dr["Gider"]) : 0;
                            decimal bakiye = gelir - gider;

                            lblToplamGelir.Text = $"Gelir: {gelir:C2}";
                            lblToplamGider.Text = $"Gider: {gider:C2}";
                            lblNetKar.Text = $"Bakiye: {bakiye:C2}";

                            // Bakiye rengi durum analizi
                            lblNetKar.ForeColor = bakiye >= 0 ? Color.FromArgb(46, 204, 113) : Color.FromArgb(231, 76, 60);
                        }
                    }
                }
                catch { lblNetKar.Text = "Analiz Hatası!"; }
            }
        }



        private void SetupVisualStyles()
        {
            dgvTumFirmalar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTumFirmalar.BackgroundColor = Color.White;
            dgvTumFirmalar.BorderStyle = BorderStyle.None;
            dgvTumFirmalar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTumFirmalar.RowHeadersVisible = false;

            dgvStoklar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStoklar.BackgroundColor = Color.White;
            dgvStoklar.BorderStyle = BorderStyle.None;
            dgvStoklar.RowHeadersVisible = false;
            dgvStoklar.ReadOnly = true;
        }

        private void btnIslemYap_Click(object sender, EventArgs e)
        {
            Form_İslem frm = new Form_İslem();
            frm.ShowDialog();
            TumVerileriYenile();
        }

        private void btnFirmaEkle_Click(object sender, EventArgs e)
        {
            Form2 frm = new Form2();
            frm.ShowDialog();
            TumVerileriYenile();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}