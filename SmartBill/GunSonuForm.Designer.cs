namespace SmartBill
{
    partial class GunSonuForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.lblAktifGun = new DevExpress.XtraEditors.LabelControl();
            this.lblAcikMasaDurum = new DevExpress.XtraEditors.LabelControl();
            this.grpOzet = new DevExpress.XtraEditors.GroupControl();
            this.pnlBugunKart = new DevExpress.XtraEditors.PanelControl();
            this.lblBugunBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblBugunCiroDeger = new DevExpress.XtraEditors.LabelControl();
            this.pnlSon30Kart = new DevExpress.XtraEditors.PanelControl();
            this.lblSon30Baslik = new DevExpress.XtraEditors.LabelControl();
            this.lblSon30CiroDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblDetayOzet = new DevExpress.XtraEditors.LabelControl();
            this.lblNotBaslik = new DevExpress.XtraEditors.LabelControl();
            this.txtGunNotu = new DevExpress.XtraEditors.TextEdit();
            this.btnGunuBitir = new DevExpress.XtraEditors.SimpleButton();
            this.btnKapat = new DevExpress.XtraEditors.SimpleButton();
            this.grpGecmis = new DevExpress.XtraEditors.GroupControl();
            this.gcGunSonulari = new DevExpress.XtraGrid.GridControl();
            this.gvGunSonulari = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpOzet)).BeginInit();
            this.grpOzet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBugunKart)).BeginInit();
            this.pnlBugunKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSon30Kart)).BeginInit();
            this.pnlSon30Kart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGunNotu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGecmis)).BeginInit();
            this.grpGecmis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcGunSonulari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGunSonulari)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.lblAcikMasaDurum);
            this.pnlUst.Controls.Add(this.lblAktifGun);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(960, 48);
            this.pnlUst.TabIndex = 0;
            // 
            // lblAktifGun
            // 
            this.lblAktifGun.Appearance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAktifGun.Appearance.Options.UseFont = true;
            this.lblAktifGun.Location = new System.Drawing.Point(16, 14);
            this.lblAktifGun.Name = "lblAktifGun";
            this.lblAktifGun.Size = new System.Drawing.Size(260, 20);
            this.lblAktifGun.Text = "Aktif İş Günü: 22.12.2026";
            // 
            // lblAcikMasaDurum
            // 
            this.lblAcikMasaDurum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAcikMasaDurum.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblAcikMasaDurum.Appearance.Options.UseFont = true;
            this.lblAcikMasaDurum.Appearance.Options.UseTextOptions = true;
            this.lblAcikMasaDurum.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblAcikMasaDurum.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblAcikMasaDurum.Location = new System.Drawing.Point(520, 15);
            this.lblAcikMasaDurum.Name = "lblAcikMasaDurum";
            this.lblAcikMasaDurum.Size = new System.Drawing.Size(420, 20);
            this.lblAcikMasaDurum.Text = "● Açık Masa Yok";
            // 
            // grpOzet
            // 
            this.grpOzet.Controls.Add(this.btnKapat);
            this.grpOzet.Controls.Add(this.btnGunuBitir);
            this.grpOzet.Controls.Add(this.txtGunNotu);
            this.grpOzet.Controls.Add(this.lblNotBaslik);
            this.grpOzet.Controls.Add(this.lblDetayOzet);
            this.grpOzet.Controls.Add(this.pnlSon30Kart);
            this.grpOzet.Controls.Add(this.pnlBugunKart);
            this.grpOzet.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpOzet.Location = new System.Drawing.Point(0, 48);
            this.grpOzet.Name = "grpOzet";
            this.grpOzet.Padding = new System.Windows.Forms.Padding(12);
            this.grpOzet.Size = new System.Drawing.Size(960, 224);
            this.grpOzet.TabIndex = 1;
            this.grpOzet.Text = "Gün Sonu Özeti ve Kapanış İşlemi";
            // 
            // pnlBugunKart
            // 
            this.pnlBugunKart.Appearance.BackColor = System.Drawing.Color.FromArgb(33, 140, 91);
            this.pnlBugunKart.Appearance.Options.UseBackColor = true;
            this.pnlBugunKart.Controls.Add(this.lblBugunCiroDeger);
            this.pnlBugunKart.Controls.Add(this.lblBugunBaslik);
            this.pnlBugunKart.Location = new System.Drawing.Point(16, 36);
            this.pnlBugunKart.Name = "pnlBugunKart";
            this.pnlBugunKart.Size = new System.Drawing.Size(260, 82);
            this.pnlBugunKart.TabIndex = 0;
            // 
            // lblBugunBaslik
            // 
            this.lblBugunBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblBugunBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblBugunBaslik.Appearance.Options.UseFont = true;
            this.lblBugunBaslik.Appearance.Options.UseForeColor = true;
            this.lblBugunBaslik.Location = new System.Drawing.Point(14, 10);
            this.lblBugunBaslik.Name = "lblBugunBaslik";
            this.lblBugunBaslik.Size = new System.Drawing.Size(140, 17);
            this.lblBugunBaslik.Text = "BUGÜNÜN CİROSU";
            // 
            // lblBugunCiroDeger
            // 
            this.lblBugunCiroDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBugunCiroDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblBugunCiroDeger.Appearance.Options.UseFont = true;
            this.lblBugunCiroDeger.Appearance.Options.UseForeColor = true;
            this.lblBugunCiroDeger.Location = new System.Drawing.Point(14, 34);
            this.lblBugunCiroDeger.Name = "lblBugunCiroDeger";
            this.lblBugunCiroDeger.Size = new System.Drawing.Size(160, 36);
            this.lblBugunCiroDeger.Text = "0,00₺";
            // 
            // pnlSon30Kart
            // 
            this.pnlSon30Kart.Appearance.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlSon30Kart.Appearance.Options.UseBackColor = true;
            this.pnlSon30Kart.Controls.Add(this.lblSon30CiroDeger);
            this.pnlSon30Kart.Controls.Add(this.lblSon30Baslik);
            this.pnlSon30Kart.Location = new System.Drawing.Point(290, 36);
            this.pnlSon30Kart.Name = "pnlSon30Kart";
            this.pnlSon30Kart.Size = new System.Drawing.Size(260, 82);
            this.pnlSon30Kart.TabIndex = 1;
            // 
            // lblSon30Baslik
            // 
            this.lblSon30Baslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblSon30Baslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblSon30Baslik.Appearance.Options.UseFont = true;
            this.lblSon30Baslik.Appearance.Options.UseForeColor = true;
            this.lblSon30Baslik.Location = new System.Drawing.Point(14, 10);
            this.lblSon30Baslik.Name = "lblSon30Baslik";
            this.lblSon30Baslik.Size = new System.Drawing.Size(160, 17);
            this.lblSon30Baslik.Text = "SON 30 GÜN CİROSU";
            // 
            // lblSon30CiroDeger
            // 
            this.lblSon30CiroDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblSon30CiroDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblSon30CiroDeger.Appearance.Options.UseFont = true;
            this.lblSon30CiroDeger.Appearance.Options.UseForeColor = true;
            this.lblSon30CiroDeger.Location = new System.Drawing.Point(14, 34);
            this.lblSon30CiroDeger.Name = "lblSon30CiroDeger";
            this.lblSon30CiroDeger.Size = new System.Drawing.Size(160, 36);
            this.lblSon30CiroDeger.Text = "0,00₺";
            // 
            // lblDetayOzet
            // 
            this.lblDetayOzet.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDetayOzet.Appearance.Options.UseFont = true;
            this.lblDetayOzet.Location = new System.Drawing.Point(16, 130);
            this.lblDetayOzet.Name = "lblDetayOzet";
            this.lblDetayOzet.Size = new System.Drawing.Size(520, 36);
            this.lblDetayOzet.Text = "Ödenen Sipariş: 0   |   İptal: 0";
            // 
            // lblNotBaslik
            // 
            this.lblNotBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F);
            this.lblNotBaslik.Appearance.Options.UseFont = true;
            this.lblNotBaslik.Location = new System.Drawing.Point(16, 180);
            this.lblNotBaslik.Name = "lblNotBaslik";
            this.lblNotBaslik.Size = new System.Drawing.Size(96, 16);
            this.lblNotBaslik.Text = "Gün Sonu Notu:";
            // 
            // txtGunNotu
            // 
            this.txtGunNotu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtGunNotu.Location = new System.Drawing.Point(122, 176);
            this.txtGunNotu.Name = "txtGunNotu";
            this.txtGunNotu.Properties.NullValuePrompt = "İsteğe bağlı Z-Raporu notu (örn: Hafta sonu, kasa tam)...";
            this.txtGunNotu.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtGunNotu.Size = new System.Drawing.Size(428, 26);
            this.txtGunNotu.TabIndex = 2;
            // 
            // btnGunuBitir
            // 
            this.btnGunuBitir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGunuBitir.Location = new System.Drawing.Point(574, 36);
            this.btnGunuBitir.Name = "btnGunuBitir";
            this.btnGunuBitir.Size = new System.Drawing.Size(366, 82);
            this.btnGunuBitir.TabIndex = 3;
            this.btnGunuBitir.Text = "GÜNÜ BİTİR && Z-RAPORU AL";
            this.btnGunuBitir.Click += new System.EventHandler(this.btnGunuBitir_Click);
            // 
            // btnKapat
            // 
            this.btnKapat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnKapat.Location = new System.Drawing.Point(574, 168);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(366, 36);
            this.btnKapat.TabIndex = 4;
            this.btnKapat.Text = "ANASAYFAYA DÖN";
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // grpGecmis
            // 
            this.grpGecmis.Controls.Add(this.gcGunSonulari);
            this.grpGecmis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGecmis.Location = new System.Drawing.Point(0, 272);
            this.grpGecmis.Name = "grpGecmis";
            this.grpGecmis.Padding = new System.Windows.Forms.Padding(10);
            this.grpGecmis.Size = new System.Drawing.Size(960, 328);
            this.grpGecmis.TabIndex = 2;
            this.grpGecmis.Text = "Kapanan Günler (Geçmiş Z-Raporları)";
            // 
            // gcGunSonulari
            // 
            this.gcGunSonulari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcGunSonulari.Location = new System.Drawing.Point(12, 33);
            this.gcGunSonulari.MainView = this.gvGunSonulari;
            this.gcGunSonulari.Name = "gcGunSonulari";
            this.gcGunSonulari.Size = new System.Drawing.Size(936, 283);
            this.gcGunSonulari.TabIndex = 0;
            this.gcGunSonulari.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGunSonulari});
            // 
            // gvGunSonulari
            // 
            this.gvGunSonulari.GridControl = this.gcGunSonulari;
            this.gvGunSonulari.Name = "gvGunSonulari";
            this.gvGunSonulari.OptionsBehavior.Editable = false;
            this.gvGunSonulari.OptionsView.ShowFooter = true;
            this.gvGunSonulari.OptionsView.ShowGroupPanel = false;
            // 
            // GunSonuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.grpGecmis);
            this.Controls.Add(this.grpOzet);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(880, 520);
            this.Name = "GunSonuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Gün Sonu İşlemleri (Z-Raporu)";
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpOzet)).EndInit();
            this.grpOzet.ResumeLayout(false);
            this.grpOzet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlBugunKart)).EndInit();
            this.pnlBugunKart.ResumeLayout(false);
            this.pnlBugunKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlSon30Kart)).EndInit();
            this.pnlSon30Kart.ResumeLayout(false);
            this.pnlSon30Kart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtGunNotu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpGecmis)).EndInit();
            this.grpGecmis.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcGunSonulari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGunSonulari)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblAktifGun;
        private DevExpress.XtraEditors.LabelControl lblAcikMasaDurum;
        private DevExpress.XtraEditors.GroupControl grpOzet;
        private DevExpress.XtraEditors.PanelControl pnlBugunKart;
        private DevExpress.XtraEditors.LabelControl lblBugunBaslik;
        private DevExpress.XtraEditors.LabelControl lblBugunCiroDeger;
        private DevExpress.XtraEditors.PanelControl pnlSon30Kart;
        private DevExpress.XtraEditors.LabelControl lblSon30Baslik;
        private DevExpress.XtraEditors.LabelControl lblSon30CiroDeger;
        private DevExpress.XtraEditors.LabelControl lblDetayOzet;
        private DevExpress.XtraEditors.LabelControl lblNotBaslik;
        private DevExpress.XtraEditors.TextEdit txtGunNotu;
        private DevExpress.XtraEditors.SimpleButton btnGunuBitir;
        private DevExpress.XtraEditors.SimpleButton btnKapat;
        private DevExpress.XtraEditors.GroupControl grpGecmis;
        private DevExpress.XtraGrid.GridControl gcGunSonulari;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGunSonulari;
    }
}
