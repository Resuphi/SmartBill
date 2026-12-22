namespace SmartBill
{
    partial class UrunlerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UrunlerForm));
            this.grpUrunBilgi = new DevExpress.XtraEditors.GroupControl();
            this.label1 = new DevExpress.XtraEditors.LabelControl();
            this.txtUrunAd = new DevExpress.XtraEditors.TextEdit();
            this.lblKategori = new DevExpress.XtraEditors.LabelControl();
            this.cboKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label2 = new DevExpress.XtraEditors.LabelControl();
            this.nudBirimFiyat = new DevExpress.XtraEditors.SpinEdit();
            this.btnUrunEkle = new DevExpress.XtraEditors.SimpleButton();
            this.btnUrunGuncelle = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnExcelAktar = new DevExpress.XtraEditors.SimpleButton();
            this.gcUrunler = new DevExpress.XtraGrid.GridControl();
            this.gvUrunler = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.grpUrunBilgi)).BeginInit();
            this.grpUrunBilgi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUrunAd.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirimFiyat.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUrunler)).BeginInit();
            this.SuspendLayout();
            // 
            // grpUrunBilgi
            // 
            this.grpUrunBilgi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpUrunBilgi.Controls.Add(this.btnExcelAktar);
            this.grpUrunBilgi.Controls.Add(this.btnSil);
            this.grpUrunBilgi.Controls.Add(this.btnUrunGuncelle);
            this.grpUrunBilgi.Controls.Add(this.btnUrunEkle);
            this.grpUrunBilgi.Controls.Add(this.nudBirimFiyat);
            this.grpUrunBilgi.Controls.Add(this.label2);
            this.grpUrunBilgi.Controls.Add(this.cboKategori);
            this.grpUrunBilgi.Controls.Add(this.lblKategori);
            this.grpUrunBilgi.Controls.Add(this.txtUrunAd);
            this.grpUrunBilgi.Controls.Add(this.label1);
            this.grpUrunBilgi.Location = new System.Drawing.Point(14, 12);
            this.grpUrunBilgi.Name = "grpUrunBilgi";
            this.grpUrunBilgi.Size = new System.Drawing.Size(740, 118);
            this.grpUrunBilgi.TabIndex = 0;
            this.grpUrunBilgi.Text = "Ürün Ekle / Güncelle";
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(14, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ürün Adı";
            // 
            // txtUrunAd
            // 
            this.txtUrunAd.Location = new System.Drawing.Point(14, 48);
            this.txtUrunAd.Name = "txtUrunAd";
            this.txtUrunAd.Size = new System.Drawing.Size(195, 22);
            this.txtUrunAd.TabIndex = 1;
            // 
            // lblKategori
            // 
            this.lblKategori.Location = new System.Drawing.Point(222, 30);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(42, 13);
            this.lblKategori.TabIndex = 2;
            this.lblKategori.Text = "Kategori";
            // 
            // cboKategori
            // 
            this.cboKategori.Location = new System.Drawing.Point(222, 48);
            this.cboKategori.Name = "cboKategori";
            this.cboKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboKategori.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboKategori.Size = new System.Drawing.Size(150, 22);
            this.cboKategori.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(385, 30);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Birim Fiyatı (₺)";
            // 
            // nudBirimFiyat
            // 
            this.nudBirimFiyat.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudBirimFiyat.Location = new System.Drawing.Point(385, 48);
            this.nudBirimFiyat.Name = "nudBirimFiyat";
            this.nudBirimFiyat.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.nudBirimFiyat.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudBirimFiyat.Properties.Mask.EditMask = "n2";
            this.nudBirimFiyat.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric;
            this.nudBirimFiyat.Properties.MaxValue = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudBirimFiyat.Size = new System.Drawing.Size(120, 22);
            this.nudBirimFiyat.TabIndex = 5;
            // 
            // btnUrunEkle
            // 
            this.btnUrunEkle.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnUrunEkle.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUrunEkle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnUrunEkle.Appearance.Options.UseBackColor = true;
            this.btnUrunEkle.Appearance.Options.UseFont = true;
            this.btnUrunEkle.Appearance.Options.UseForeColor = true;
            this.btnUrunEkle.Location = new System.Drawing.Point(14, 78);
            this.btnUrunEkle.Name = "btnUrunEkle";
            this.btnUrunEkle.Size = new System.Drawing.Size(124, 32);
            this.btnUrunEkle.TabIndex = 6;
            this.btnUrunEkle.Text = "EKLE";
            this.btnUrunEkle.Click += new System.EventHandler(this.btnUrunEkle_Click);
            // 
            // btnUrunGuncelle
            // 
            this.btnUrunGuncelle.Appearance.BackColor = System.Drawing.Color.FromArgb(2, 117, 216);
            this.btnUrunGuncelle.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUrunGuncelle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnUrunGuncelle.Appearance.Options.UseBackColor = true;
            this.btnUrunGuncelle.Appearance.Options.UseFont = true;
            this.btnUrunGuncelle.Appearance.Options.UseForeColor = true;
            this.btnUrunGuncelle.Location = new System.Drawing.Point(146, 78);
            this.btnUrunGuncelle.Name = "btnUrunGuncelle";
            this.btnUrunGuncelle.Size = new System.Drawing.Size(140, 32);
            this.btnUrunGuncelle.TabIndex = 7;
            this.btnUrunGuncelle.Text = "GÜNCELLE";
            this.btnUrunGuncelle.Click += new System.EventHandler(this.btnUrunGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
            this.btnSil.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSil.Appearance.Options.UseBackColor = true;
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.Appearance.Options.UseForeColor = true;
            this.btnSil.Location = new System.Drawing.Point(294, 78);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(114, 32);
            this.btnSil.TabIndex = 8;
            this.btnSil.Text = "SİL";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnExcelAktar
            // 
            this.btnExcelAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcelAktar.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExcelAktar.Appearance.Options.UseFont = true;
            this.btnExcelAktar.Location = new System.Drawing.Point(574, 78);
            this.btnExcelAktar.Name = "btnExcelAktar";
            this.btnExcelAktar.Size = new System.Drawing.Size(150, 32);
            this.btnExcelAktar.TabIndex = 9;
            this.btnExcelAktar.Text = "Excel'e Aktar";
            this.btnExcelAktar.Click += new System.EventHandler(this.btnExcelAktar_Click);
            // 
            // gcUrunler
            // 
            this.gcUrunler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcUrunler.Location = new System.Drawing.Point(14, 140);
            this.gcUrunler.MainView = this.gvUrunler;
            this.gcUrunler.Name = "gcUrunler";
            this.gcUrunler.Size = new System.Drawing.Size(740, 360);
            this.gcUrunler.TabIndex = 1;
            this.gcUrunler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvUrunler});
            // 
            // gvUrunler
            // 
            this.gvUrunler.GridControl = this.gcUrunler;
            this.gvUrunler.Name = "gvUrunler";
            this.gvUrunler.OptionsBehavior.Editable = false;
            this.gvUrunler.OptionsFind.AlwaysVisible = true;
            this.gvUrunler.OptionsSelection.MultiSelect = true;
            this.gvUrunler.OptionsView.ShowGroupPanel = false;
            this.gvUrunler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvUrunler_FocusedRowChanged);
            // 
            // UrunlerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(768, 514);
            this.Controls.Add(this.gcUrunler);
            this.Controls.Add(this.grpUrunBilgi);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(720, 460);
            this.Name = "UrunlerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ürünler ve Menü Yönetimi";
            ((System.ComponentModel.ISupportInitialize)(this.grpUrunBilgi)).EndInit();
            this.grpUrunBilgi.ResumeLayout(false);
            this.grpUrunBilgi.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtUrunAd.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBirimFiyat.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUrunler)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.GroupControl grpUrunBilgi;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.TextEdit txtUrunAd;
        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.ComboBoxEdit cboKategori;
        private DevExpress.XtraEditors.LabelControl label2;
        private DevExpress.XtraEditors.SpinEdit nudBirimFiyat;
        private DevExpress.XtraEditors.SimpleButton btnUrunEkle;
        private DevExpress.XtraEditors.SimpleButton btnUrunGuncelle;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnExcelAktar;
        private DevExpress.XtraGrid.GridControl gcUrunler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvUrunler;
    }
}
