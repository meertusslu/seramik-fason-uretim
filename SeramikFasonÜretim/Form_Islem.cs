using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace SeramikFasonUretim
{
    public partial class Form_İslem : Form
    {
        string yol = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        public Form_İslem()
        {
            InitializeComponent();
        }

        private void Form_İslem_Load(object sender, EventArgs e)
        {
            cmbIslemTipi.Items.AddRange(new string[] { "Hammadde Alımı", "Fasona Gönderim", "Üretimden Dönüş", "Müşteriye Satış" });
            FirmaListesiniYukle();
        }

        private void FirmaListesiniYukle()
        {
            using (SqlConnection conn = new SqlConnection(yol))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT FirmaUnvani FROM Firmalar", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbFirma.DataSource = dt;
                cmbFirma.DisplayMember = "FirmaUnvani";
            }
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMiktar.Text) || cmbFirma.SelectedIndex == -1) return;

            decimal birimMaliyet = 0;
            string firmaTipi = "";

            using (SqlConnection conn = new SqlConnection(yol))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT BirimMaliyet, FirmaTipi FROM Firmalar WHERE FirmaUnvani = @p1", conn);
                cmd.Parameters.AddWithValue("@p1", cmbFirma.Text);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    birimMaliyet = Convert.ToDecimal(dr["BirimMaliyet"]);
                    firmaTipi = dr["FirmaTipi"].ToString();
                }
            }

            // --- POLİMORFİZM UYGULAMASI ---
            Firma f;
            if (firmaTipi == "Tedarikci") f = new Tedarikci();
            else if (firmaTipi == "FasonUretici") f = new FasonUretici();
            else f = new Musteri();

            f.BirimMaliyet = birimMaliyet;
            int adet = int.Parse(txtMiktar.Text);

            // Override edilmiş metodun çağrılması
            decimal sonuc = f.IslemTutariHesapla(adet);

            lblHesaplananTutar.Text = $"Hesaplanan Tutar: {sonuc:C2}";
            lblHesaplananTutar.Tag = sonuc; // Kayıt için saklıyoruz
        }

        private void btnOnayla_Click(object sender, EventArgs e)
        {
            if (lblHesaplananTutar.Tag == null) { MessageBox.Show("Önce hesaplama yapın!"); return; }

            using (SqlConnection conn = new SqlConnection(yol))
            {
                conn.Open();
                SqlTransaction tr = conn.BeginTransaction();
                try
                {
                    decimal polimorfikSonuc = Convert.ToDecimal(lblHesaplananTutar.Tag);

                    // 1. Hareket Kaydı (Polimorfik tutar ile birlikte)
                    string hSorgu = "INSERT INTO Hareketler (FirmaAd, Tip, Miktar, Tarih, ToplamTutar) VALUES (@p1, @p2, @p3, @p4, @p5)";
                    SqlCommand cmdH = new SqlCommand(hSorgu, conn, tr);
                    cmdH.Parameters.AddWithValue("@p1", cmbFirma.Text);
                    cmdH.Parameters.AddWithValue("@p2", cmbIslemTipi.Text);
                    cmdH.Parameters.AddWithValue("@p3", txtMiktar.Text);
                    cmdH.Parameters.AddWithValue("@p4", DateTime.Now);
                    cmdH.Parameters.AddWithValue("@p5", polimorfikSonuc);
                    cmdH.ExecuteNonQuery();

                    // 2. Stok Güncelleme
                    string sSorgu = GetStokUpdateQuery(cmbIslemTipi.Text);
                    if (!string.IsNullOrEmpty(sSorgu))
                    {
                        SqlCommand cmdS = new SqlCommand(sSorgu, conn, tr);
                        cmdS.Parameters.AddWithValue("@m", txtMiktar.Text);
                        cmdS.ExecuteNonQuery();
                    }

                    tr.Commit();
                    MessageBox.Show("İşlem başarıyla analiz edildi ve kaydedildi.");
                    this.Close();
                }
                catch (Exception ex) { tr.Rollback(); MessageBox.Show(ex.Message); }
            }
        }

        private string GetStokUpdateQuery(string tip)
        {
            if (tip == "Hammadde Alımı") return "UPDATE Stoklar SET Miktar = Miktar + @m WHERE Tur='Hammadde'";
            if (tip == "Fasona Gönderim") return "UPDATE Stoklar SET Miktar = Miktar - @m WHERE Tur='Hammadde'";
            if (tip == "Üretimden Dönüş") return "UPDATE Stoklar SET Miktar = Miktar + @m WHERE Tur='Mamul Ürün'";
            if (tip == "Müşteriye Satış") return "UPDATE Stoklar SET Miktar = Miktar - @m WHERE Tur='Mamul Ürün'";
            return "";
        }
    }
}