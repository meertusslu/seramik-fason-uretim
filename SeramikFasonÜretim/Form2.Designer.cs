namespace SeramikFasonUretim
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlContainer = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.ltxtlUnvan = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbSehir = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cmbFirmaTipi = new System.Windows.Forms.ComboBox();
            this.lblDinamikAlan = new System.Windows.Forms.Label();
            this.txtMaliyet = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlContainer.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlContainer
            // 
            this.pnlContainer.BackColor = System.Drawing.Color.White;
            this.pnlContainer.Controls.Add(this.label1);
            this.pnlContainer.Controls.Add(this.ltxtlUnvan);
            this.pnlContainer.Controls.Add(this.label2);
            this.pnlContainer.Controls.Add(this.cmbSehir);
            this.pnlContainer.Controls.Add(this.label3);
            this.pnlContainer.Controls.Add(this.cmbFirmaTipi);
            this.pnlContainer.Controls.Add(this.lblDinamikAlan);
            this.pnlContainer.Controls.Add(this.txtMaliyet);
            this.pnlContainer.Controls.Add(this.btnKaydet);
            this.pnlContainer.Location = new System.Drawing.Point(20, 80);
            this.pnlContainer.Name = "pnlContainer";
            this.pnlContainer.Size = new System.Drawing.Size(380, 310);
            this.pnlContainer.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Firma Ünvanı / Adı:";
            // 
            // ltxtlUnvan
            // 
            this.ltxtlUnvan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ltxtlUnvan.Location = new System.Drawing.Point(20, 40);
            this.ltxtlUnvan.Name = "ltxtlUnvan";
            this.ltxtlUnvan.Size = new System.Drawing.Size(340, 25);
            this.ltxtlUnvan.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(20, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 2;
            this.label2.Text = "Faaliyet Gösterdiği Şehir:";
            // 
            // cmbSehir
            // 
            this.cmbSehir.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSehir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSehir.Location = new System.Drawing.Point(20, 100);
            this.cmbSehir.Name = "cmbSehir";
            this.cmbSehir.Size = new System.Drawing.Size(340, 25);
            this.cmbSehir.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(20, 140);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Firma Kategorisi (Tipi):";
            // 
            // cmbFirmaTipi
            // 
            this.cmbFirmaTipi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFirmaTipi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbFirmaTipi.Location = new System.Drawing.Point(20, 160);
            this.cmbFirmaTipi.Name = "cmbFirmaTipi";
            this.cmbFirmaTipi.Size = new System.Drawing.Size(340, 25);
            this.cmbFirmaTipi.TabIndex = 5;
            this.cmbFirmaTipi.SelectedIndexChanged += new System.EventHandler(this.cmbFirmaTipi_SelectedIndexChanged);
            // 
            // lblDinamikAlan
            // 
            this.lblDinamikAlan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDinamikAlan.Location = new System.Drawing.Point(20, 200);
            this.lblDinamikAlan.Name = "lblDinamikAlan";
            this.lblDinamikAlan.Size = new System.Drawing.Size(300, 20);
            this.lblDinamikAlan.TabIndex = 6;
            this.lblDinamikAlan.Text = "Anlaşmalı Birim Maliyet (₺):";
            // 
            // txtMaliyet
            // 
            this.txtMaliyet.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.txtMaliyet.Location = new System.Drawing.Point(20, 220);
            this.txtMaliyet.Name = "txtMaliyet";
            this.txtMaliyet.Size = new System.Drawing.Size(340, 25);
            this.txtMaliyet.TabIndex = 7;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(204)))), ((int)(((byte)(113)))));
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(20, 255);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(340, 40);
            this.btnKaydet.TabIndex = 8;
            this.btnKaydet.Text = "FİRMAYI SİSTEME KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(35)))), ((int)(((byte)(49)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(420, 60);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(348, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "YENİ PAYDAŞ KAYIT FORMU";
            // 
            // Form2
            // 
            this.ClientSize = new System.Drawing.Size(420, 410);
            this.Controls.Add(this.pnlContainer);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Firma Tanımlama";
            this.pnlContainer.ResumeLayout(false);
            this.pnlContainer.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlContainer;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox ltxtlUnvan;
        private System.Windows.Forms.ComboBox cmbSehir;
        private System.Windows.Forms.ComboBox cmbFirmaTipi;
        private System.Windows.Forms.Label lblDinamikAlan;
        private System.Windows.Forms.TextBox txtMaliyet;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Label label1, label2, label3;
    }
}