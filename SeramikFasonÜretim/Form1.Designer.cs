namespace SeramikFasonUretim
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.pnlFinans = new System.Windows.Forms.Panel();
            this.lblNetKar = new System.Windows.Forms.Label();
            this.lblToplamGider = new System.Windows.Forms.Label();
            this.lblToplamGelir = new System.Windows.Forms.Label();
            this.lblKasaBaslik = new System.Windows.Forms.Label();
            this.btnIslemYap = new System.Windows.Forms.Button();
            this.btnFirmaEkle = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblAppTitle = new System.Windows.Forms.Label();
            this.dgvTumFirmalar = new System.Windows.Forms.DataGridView();
            this.lblBaslikFirmalar = new System.Windows.Forms.Label();
            this.dgvStoklar = new System.Windows.Forms.DataGridView();
            this.lblBaslikStoklar = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlFinans.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumFirmalar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoklar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(38)))), ((int)(((byte)(51)))));
            this.pnlSidebar.Controls.Add(this.pnlFinans);
            this.pnlSidebar.Controls.Add(this.btnIslemYap);
            this.pnlSidebar.Controls.Add(this.btnFirmaEkle);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(280, 680);
            this.pnlSidebar.TabIndex = 0;
            // 
            // pnlFinans
            // 
            this.pnlFinans.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(26)))), ((int)(((byte)(36)))));
            this.pnlFinans.Controls.Add(this.lblNetKar);
            this.pnlFinans.Controls.Add(this.lblToplamGider);
            this.pnlFinans.Controls.Add(this.lblToplamGelir);
            this.pnlFinans.Controls.Add(this.lblKasaBaslik);
            this.pnlFinans.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFinans.Location = new System.Drawing.Point(0, 480);
            this.pnlFinans.Name = "pnlFinans";
            this.pnlFinans.Size = new System.Drawing.Size(280, 200);
            this.pnlFinans.TabIndex = 0;
            // 
            // lblNetKar
            // 
            this.lblNetKar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNetKar.ForeColor = System.Drawing.Color.White;
            this.lblNetKar.Location = new System.Drawing.Point(20, 130);
            this.lblNetKar.Name = "lblNetKar";
            this.lblNetKar.Size = new System.Drawing.Size(100, 23);
            this.lblNetKar.TabIndex = 0;
            this.lblNetKar.Text = "Bakiye: 0.00 TL";
            // 
            // lblToplamGider
            // 
            this.lblToplamGider.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblToplamGider.ForeColor = System.Drawing.Color.LightCoral;
            this.lblToplamGider.Location = new System.Drawing.Point(20, 85);
            this.lblToplamGider.Name = "lblToplamGider";
            this.lblToplamGider.Size = new System.Drawing.Size(100, 23);
            this.lblToplamGider.TabIndex = 1;
            this.lblToplamGider.Text = "Gider: 0.00 TL";
            // 
            // lblToplamGelir
            // 
            this.lblToplamGelir.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblToplamGelir.ForeColor = System.Drawing.Color.LightGreen;
            this.lblToplamGelir.Location = new System.Drawing.Point(20, 50);
            this.lblToplamGelir.Name = "lblToplamGelir";
            this.lblToplamGelir.Size = new System.Drawing.Size(100, 23);
            this.lblToplamGelir.TabIndex = 2;
            this.lblToplamGelir.Text = "Gelir: 0.00 TL";
            // 
            // lblKasaBaslik
            // 
            this.lblKasaBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblKasaBaslik.ForeColor = System.Drawing.Color.Gold;
            this.lblKasaBaslik.Location = new System.Drawing.Point(20, 15);
            this.lblKasaBaslik.Name = "lblKasaBaslik";
            this.lblKasaBaslik.Size = new System.Drawing.Size(100, 23);
            this.lblKasaBaslik.TabIndex = 3;
            this.lblKasaBaslik.Text = "FİNANSAL DURUM (TL)";
            // 
            // btnIslemYap
            // 
            this.btnIslemYap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnIslemYap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIslemYap.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnIslemYap.ForeColor = System.Drawing.Color.White;
            this.btnIslemYap.Location = new System.Drawing.Point(12, 191);
            this.btnIslemYap.Name = "btnIslemYap";
            this.btnIslemYap.Size = new System.Drawing.Size(240, 50);
            this.btnIslemYap.TabIndex = 1;
            this.btnIslemYap.Text = "🔄 Operasyon Merkezi";
            this.btnIslemYap.UseVisualStyleBackColor = false;
            this.btnIslemYap.Click += new System.EventHandler(this.btnIslemYap_Click);
            // 
            // btnFirmaEkle
            // 
            this.btnFirmaEkle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnFirmaEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFirmaEkle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnFirmaEkle.ForeColor = System.Drawing.Color.White;
            this.btnFirmaEkle.Location = new System.Drawing.Point(12, 110);
            this.btnFirmaEkle.Name = "btnFirmaEkle";
            this.btnFirmaEkle.Size = new System.Drawing.Size(240, 50);
            this.btnFirmaEkle.TabIndex = 2;
            this.btnFirmaEkle.Text = "➕ Paydaş Tanımla";
            this.btnFirmaEkle.UseVisualStyleBackColor = false;
            this.btnFirmaEkle.Click += new System.EventHandler(this.btnFirmaEkle_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.pnlHeader.Controls.Add(this.lblAppTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(280, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(820, 60);
            this.pnlHeader.TabIndex = 4;
            // 
            // lblAppTitle
            // 
            this.lblAppTitle.AutoSize = true;
            this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppTitle.ForeColor = System.Drawing.Color.White;
            this.lblAppTitle.Location = new System.Drawing.Point(20, 15);
            this.lblAppTitle.Name = "lblAppTitle";
            this.lblAppTitle.Size = new System.Drawing.Size(359, 28);
            this.lblAppTitle.TabIndex = 0;
            this.lblAppTitle.Text = "SERAMİK ÜRETİM YÖNETİM SİSTEMİ";
            // 
            // dgvTumFirmalar
            // 
            this.dgvTumFirmalar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTumFirmalar.Location = new System.Drawing.Point(300, 110);
            this.dgvTumFirmalar.Name = "dgvTumFirmalar";
            this.dgvTumFirmalar.Size = new System.Drawing.Size(780, 314);
            this.dgvTumFirmalar.TabIndex = 0;
            // 
            // lblBaslikFirmalar
            // 
            this.lblBaslikFirmalar.AutoSize = true;
            this.lblBaslikFirmalar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslikFirmalar.Location = new System.Drawing.Point(300, 80);
            this.lblBaslikFirmalar.Name = "lblBaslikFirmalar";
            this.lblBaslikFirmalar.Size = new System.Drawing.Size(216, 21);
            this.lblBaslikFirmalar.TabIndex = 2;
            this.lblBaslikFirmalar.Text = "FİRMA VE PORTFÖY LİSTESİ";
            // 
            // dgvStoklar
            // 
            this.dgvStoklar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvStoklar.Location = new System.Drawing.Point(300, 470);
            this.dgvStoklar.Name = "dgvStoklar";
            this.dgvStoklar.Size = new System.Drawing.Size(780, 190);
            this.dgvStoklar.TabIndex = 1;
            // 
            // lblBaslikStoklar
            // 
            this.lblBaslikStoklar.AutoSize = true;
            this.lblBaslikStoklar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslikStoklar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblBaslikStoklar.Location = new System.Drawing.Point(300, 440);
            this.lblBaslikStoklar.Name = "lblBaslikStoklar";
            this.lblBaslikStoklar.Size = new System.Drawing.Size(272, 20);
            this.lblBaslikStoklar.TabIndex = 3;
            this.lblBaslikStoklar.Text = "DETAYLI İŞLEM VE HAREKET GEÇMİŞİ";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.dgvTumFirmalar);
            this.Controls.Add(this.dgvStoklar);
            this.Controls.Add(this.lblBaslikFirmalar);
            this.Controls.Add(this.lblBaslikStoklar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Seramik Fason Üretim Dashboard v2.0";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlFinans.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumFirmalar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStoklar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlFinans;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAppTitle;
        private System.Windows.Forms.DataGridView dgvTumFirmalar;
        private System.Windows.Forms.DataGridView dgvStoklar;
        private System.Windows.Forms.Button btnFirmaEkle;
        private System.Windows.Forms.Button btnIslemYap;
        private System.Windows.Forms.Label lblBaslikFirmalar, lblBaslikStoklar;
        private System.Windows.Forms.Label lblKasaBaslik, lblToplamGelir, lblToplamGider, lblNetKar;
    }
}