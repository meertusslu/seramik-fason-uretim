namespace SeramikFasonUretim
{
    partial class Form_İslem
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.lblHesaplananTutar = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbFirma = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbIslemTipi = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMiktar = new System.Windows.Forms.TextBox();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(35)))), ((int)(((byte)(49)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(400, 60);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(340, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "OPERASYON VE MALİYET PANELİ";
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.Controls.Add(this.btnHesapla);
            this.pnlContainer.Controls.Add(this.lblHesaplananTutar);
            this.pnlContainer.Controls.Add(this.label1);
            this.pnlContainer.Controls.Add(this.cmbFirma);
            this.pnlContainer.Controls.Add(this.label2);
            this.pnlContainer.Controls.Add(this.cmbIslemTipi);
            this.pnlContainer.Controls.Add(this.label3);
            this.pnlContainer.Controls.Add(this.txtMiktar);
            this.pnlContainer.Controls.Add(this.btnOnayla);
            this.pnlContainer.Location = new System.Drawing.Point(20, 80);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(360, 360);
            this.pnlContainer.TabIndex = 0;
            // 
            // btnHesapla
            // 
            this.btnHesapla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnHesapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapla.ForeColor = System.Drawing.Color.White;
            this.btnHesapla.Location = new System.Drawing.Point(20, 195);
            this.btnHesapla.Name = "btnHesapla";
            this.btnHesapla.Size = new System.Drawing.Size(320, 35);
            this.btnHesapla.TabIndex = 0;
            this.btnHesapla.Text = "POLİMORFİK TUTAR HESAPLA";
            this.btnHesapla.UseVisualStyleBackColor = false;
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);
            // 
            // lblHesaplananTutar
            // 
            this.lblHesaplananTutar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblHesaplananTutar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.lblHesaplananTutar.Location = new System.Drawing.Point(20, 240);
            this.lblHesaplananTutar.Name = "lblHesaplananTutar";
            this.lblHesaplananTutar.Size = new System.Drawing.Size(320, 30);
            this.lblHesaplananTutar.TabIndex = 1;
            this.lblHesaplananTutar.Text = "Tutar: 0,00 TL";
            this.lblHesaplananTutar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Firma Seçiniz:";
            // 
            // cmbFirma
            // 
            this.cmbFirma.Location = new System.Drawing.Point(20, 35);
            this.cmbFirma.Name = "cmbFirma";
            this.cmbFirma.Size = new System.Drawing.Size(320, 21);
            this.cmbFirma.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(20, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 4;
            this.label2.Text = "İşlem Türü:";
            // 
            // cmbIslemTipi
            // 
            this.cmbIslemTipi.Location = new System.Drawing.Point(20, 95);
            this.cmbIslemTipi.Name = "cmbIslemTipi";
            this.cmbIslemTipi.Size = new System.Drawing.Size(320, 21);
            this.cmbIslemTipi.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(20, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 6;
            this.label3.Text = "Miktar (Kg / Adet):";
            // 
            // txtMiktar
            // 
            this.txtMiktar.Location = new System.Drawing.Point(20, 155);
            this.txtMiktar.Name = "txtMiktar";
            this.txtMiktar.Size = new System.Drawing.Size(320, 20);
            this.txtMiktar.TabIndex = 7;
            // 
            // btnOnayla
            // 
            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(20, 290);
            this.btnOnayla.Name = "btnOnayla";
            this.btnOnayla.Size = new System.Drawing.Size(320, 45);
            this.btnOnayla.TabIndex = 8;
            this.btnOnayla.Text = "İŞLEMİ ONAYLA VE KAYDET";
            this.btnOnayla.UseVisualStyleBackColor = false;
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);
            // 
            // Form_İslem
            // 
            this.ClientSize = new System.Drawing.Size(400, 460);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlHeader);
            this.Name = "Form_İslem";
            this.Text = "Operasyon Merkezi";
            this.Load += new System.EventHandler(this.Form_İslem_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbFirma;
        private System.Windows.Forms.ComboBox cmbIslemTipi;
        private System.Windows.Forms.TextBox txtMiktar;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Label lblHesaplananTutar;
        private System.Windows.Forms.Label label1, label2, label3;
    }
}