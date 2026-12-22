namespace SmartBill
{
    partial class SiparisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SiparisForm));
            this.lblKategori = new DevExpress.XtraEditors.LabelControl();
            this.cboKategori = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label1 = new DevExpress.XtraEditors.LabelControl();
            this.cboUrunler = new DevExpress.XtraEditors.ComboBoxEdit();
            this.label2 = new DevExpress.XtraEditors.LabelControl();
            this.nudUrunAdet = new DevExpress.XtraEditors.SpinEdit();
            this.btnSiparisDetayEkle = new DevExpress.XtraEditors.SimpleButton();
            this.gcSiparisDetaylar = new DevExpress.XtraGrid.GridControl();
            this.gvSiparisDetaylar = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.lblNot = new DevExpress.XtraEditors.LabelControl();
            this.txtSiparisNotu = new DevExpress.XtraEditors.TextEdit();
            this.lblNotDuygu = new DevExpress.XtraEditors.LabelControl();
            this.grpMasaIslemleri = new DevExpress.XtraEditors.GroupControl();
            this.lblMasaNo = new DevExpress.XtraEditors.LabelControl();
            this.label3 = new DevExpress.XtraEditors.LabelControl();
            this.cboMasaNolar = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnMasaTasi = new DevExpress.XtraEditors.SimpleButton();
            this.lblIndirim = new DevExpress.XtraEditors.LabelControl();
            this.nudIndirim = new DevExpress.XtraEditors.SpinEdit();
            this.lblOdemeYontemi = new DevExpress.XtraEditors.LabelControl();
            this.cboOdemeYontemi = new DevExpress.XtraEditors.ComboBoxEdit();
            this.lblAraToplam = new DevExpress.XtraEditors.LabelControl();
            this.lblIndirimTutari = new DevExpress.XtraEditors.LabelControl();
            this.label4 = new DevExpress.XtraEditors.LabelControl();
            this.lblOdemeTutari = new DevExpress.XtraEditors.LabelControl();
            this.btnSiparisIptal = new DevExpress.XtraEditors.SimpleButton();
            this.btnOdemeAl = new DevExpress.XtraEditors.SimpleButton();
            this.btnAiOner = new DevExpress.XtraEditors.SimpleButton();
            this.btnSil = new DevExpress.XtraEditors.SimpleButton();
            this.btnYazdir = new DevExpress.XtraEditors.SimpleButton();
            this.btnAnaSayfa = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.cboKategori.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboUrunler.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUrunAdet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisDetaylar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisDetaylar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiparisNotu.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMasaIslemleri)).BeginInit();
            this.grpMasaIslemleri.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboMasaNolar.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIndirim.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboOdemeYontemi.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKategori
            // 
            this.lblKategori.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblKategori.Appearance.Options.UseFont = true;
            this.lblKategori.Location = new System.Drawing.Point(16, 18);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(55, 16);
            this.lblKategori.TabIndex = 0;
            this.lblKategori.Text = "Kategori:";
            // 
            // cboKategori
            // 
            this.cboKategori.Location = new System.Drawing.Point(78, 14);
            this.cboKategori.Name = "cboKategori";
            this.cboKategori.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cboKategori.Properties.Appearance.Options.UseFont = true;
            this.cboKategori.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboKategori.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboKategori.Size = new System.Drawing.Size(155, 24);
            this.cboKategori.TabIndex = 1;
            this.cboKategori.SelectedIndexChanged += new System.EventHandler(this.cboKategori_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.label1.Appearance.Options.UseFont = true;
            this.label1.Location = new System.Drawing.Point(246, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Ürün:";
            // 
            // cboUrunler
            // 
            this.cboUrunler.Location = new System.Drawing.Point(286, 14);
            this.cboUrunler.Name = "cboUrunler";
            this.cboUrunler.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.cboUrunler.Properties.Appearance.Options.UseFont = true;
            this.cboUrunler.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboUrunler.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboUrunler.Size = new System.Drawing.Size(265, 24);
            this.cboUrunler.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.label2.Appearance.Options.UseFont = true;
            this.label2.Location = new System.Drawing.Point(564, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Adet:";
            // 
            // nudUrunAdet
            // 
            this.nudUrunAdet.EditValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudUrunAdet.Location = new System.Drawing.Point(604, 14);
            this.nudUrunAdet.Name = "nudUrunAdet";
            this.nudUrunAdet.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.nudUrunAdet.Properties.Appearance.Options.UseFont = true;
            this.nudUrunAdet.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.nudUrunAdet.Properties.IsFloatValue = false;
            this.nudUrunAdet.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudUrunAdet.Properties.MinValue = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudUrunAdet.Size = new System.Drawing.Size(72, 24);
            this.nudUrunAdet.TabIndex = 5;
            // 
            // btnSiparisDetayEkle
            // 
            this.btnSiparisDetayEkle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiparisDetayEkle.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnSiparisDetayEkle.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSiparisDetayEkle.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSiparisDetayEkle.Appearance.Options.UseBackColor = true;
            this.btnSiparisDetayEkle.Appearance.Options.UseFont = true;
            this.btnSiparisDetayEkle.Appearance.Options.UseForeColor = true;
            this.btnSiparisDetayEkle.Location = new System.Drawing.Point(688, 12);
            this.btnSiparisDetayEkle.Name = "btnSiparisDetayEkle";
            this.btnSiparisDetayEkle.Size = new System.Drawing.Size(180, 28);
            this.btnSiparisDetayEkle.TabIndex = 6;
            this.btnSiparisDetayEkle.Text = "SİPARİŞE EKLE";
            this.btnSiparisDetayEkle.Click += new System.EventHandler(this.btnSiparisDetayEkle_Click);
            // 
            // gcSiparisDetaylar
            // 
            this.gcSiparisDetaylar.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gcSiparisDetaylar.Location = new System.Drawing.Point(16, 54);
            this.gcSiparisDetaylar.MainView = this.gvSiparisDetaylar;
            this.gcSiparisDetaylar.Name = "gcSiparisDetaylar";
            this.gcSiparisDetaylar.Size = new System.Drawing.Size(540, 444);
            this.gcSiparisDetaylar.TabIndex = 7;
            this.gcSiparisDetaylar.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSiparisDetaylar});
            // 
            // gvSiparisDetaylar
            // 
            this.gvSiparisDetaylar.GridControl = this.gcSiparisDetaylar;
            this.gvSiparisDetaylar.Name = "gvSiparisDetaylar";
            this.gvSiparisDetaylar.OptionsBehavior.Editable = false;
            this.gvSiparisDetaylar.OptionsSelection.MultiSelect = true;
            this.gvSiparisDetaylar.OptionsView.ShowFooter = true;
            this.gvSiparisDetaylar.OptionsView.ShowGroupPanel = false;
            // 
            // lblNot
            // 
            this.lblNot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNot.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblNot.Appearance.Options.UseFont = true;
            this.lblNot.Location = new System.Drawing.Point(16, 512);
            this.lblNot.Name = "lblNot";
            this.lblNot.Size = new System.Drawing.Size(78, 16);
            this.lblNot.TabIndex = 8;
            this.lblNot.Text = "Sipariş Notu:";
            // 
            // txtSiparisNotu
            // 
            this.txtSiparisNotu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSiparisNotu.Location = new System.Drawing.Point(104, 508);
            this.txtSiparisNotu.Name = "txtSiparisNotu";
            this.txtSiparisNotu.Properties.NullValuePrompt = "Örn: Az şekerli, müşteri acele ediyor, çok beğendiler...";
            this.txtSiparisNotu.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSiparisNotu.Size = new System.Drawing.Size(452, 24);
            this.txtSiparisNotu.TabIndex = 9;
            this.txtSiparisNotu.EditValueChanged += new System.EventHandler(this.txtSiparisNotu_EditValueChanged);
            // 
            // lblNotDuygu
            // 
            this.lblNotDuygu.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNotDuygu.Appearance.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNotDuygu.Appearance.Options.UseFont = true;
            this.lblNotDuygu.Location = new System.Drawing.Point(104, 536);
            this.lblNotDuygu.Name = "lblNotDuygu";
            this.lblNotDuygu.Size = new System.Drawing.Size(160, 14);
            this.lblNotDuygu.Text = "ML.NET Not Analizi: —";
            // 
            // grpMasaIslemleri
            // 
            this.grpMasaIslemleri.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpMasaIslemleri.Controls.Add(this.lblOdemeTutari);
            this.grpMasaIslemleri.Controls.Add(this.label4);
            this.grpMasaIslemleri.Controls.Add(this.lblIndirimTutari);
            this.grpMasaIslemleri.Controls.Add(this.lblAraToplam);
            this.grpMasaIslemleri.Controls.Add(this.cboOdemeYontemi);
            this.grpMasaIslemleri.Controls.Add(this.lblOdemeYontemi);
            this.grpMasaIslemleri.Controls.Add(this.nudIndirim);
            this.grpMasaIslemleri.Controls.Add(this.lblIndirim);
            this.grpMasaIslemleri.Controls.Add(this.btnMasaTasi);
            this.grpMasaIslemleri.Controls.Add(this.cboMasaNolar);
            this.grpMasaIslemleri.Controls.Add(this.label3);
            this.grpMasaIslemleri.Controls.Add(this.lblMasaNo);
            this.grpMasaIslemleri.Location = new System.Drawing.Point(570, 54);
            this.grpMasaIslemleri.Name = "grpMasaIslemleri";
            this.grpMasaIslemleri.Size = new System.Drawing.Size(298, 254);
            this.grpMasaIslemleri.TabIndex = 10;
            this.grpMasaIslemleri.Text = "Masa ve Ödeme Bilgileri";
            // 
            // lblMasaNo
            // 
            this.lblMasaNo.Appearance.BackColor = System.Drawing.Color.FromArgb(201, 59, 59);
            this.lblMasaNo.Appearance.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblMasaNo.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblMasaNo.Appearance.Options.UseBackColor = true;
            this.lblMasaNo.Appearance.Options.UseFont = true;
            this.lblMasaNo.Appearance.Options.UseForeColor = true;
            this.lblMasaNo.Appearance.Options.UseTextOptions = true;
            this.lblMasaNo.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.lblMasaNo.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
            this.lblMasaNo.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblMasaNo.Location = new System.Drawing.Point(14, 28);
            this.lblMasaNo.Name = "lblMasaNo";
            this.lblMasaNo.Size = new System.Drawing.Size(96, 80);
            this.lblMasaNo.TabIndex = 0;
            this.lblMasaNo.Text = "MASA\n01";
            // 
            // label3
            // 
            this.label3.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.label3.Appearance.Options.UseFont = true;
            this.label3.Location = new System.Drawing.Point(124, 28);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "Hedef Masa:";
            // 
            // cboMasaNolar
            // 
            this.cboMasaNolar.Location = new System.Drawing.Point(124, 48);
            this.cboMasaNolar.Name = "cboMasaNolar";
            this.cboMasaNolar.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboMasaNolar.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboMasaNolar.Size = new System.Drawing.Size(158, 22);
            this.cboMasaNolar.TabIndex = 2;
            // 
            // btnMasaTasi
            // 
            this.btnMasaTasi.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMasaTasi.Appearance.Options.UseFont = true;
            this.btnMasaTasi.Location = new System.Drawing.Point(124, 78);
            this.btnMasaTasi.Name = "btnMasaTasi";
            this.btnMasaTasi.Size = new System.Drawing.Size(158, 30);
            this.btnMasaTasi.TabIndex = 3;
            this.btnMasaTasi.Text = "MASAYI TAŞI";
            this.btnMasaTasi.Click += new System.EventHandler(this.btnMasaTasi_Click);
            // 
            // lblIndirim
            // 
            this.lblIndirim.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIndirim.Appearance.Options.UseFont = true;
            this.lblIndirim.Location = new System.Drawing.Point(14, 122);
            this.lblIndirim.Name = "lblIndirim";
            this.lblIndirim.Size = new System.Drawing.Size(72, 15);
            this.lblIndirim.TabIndex = 4;
            this.lblIndirim.Text = "İndirim (%):";
            // 
            // nudIndirim
            // 
            this.nudIndirim.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudIndirim.Location = new System.Drawing.Point(124, 118);
            this.nudIndirim.Name = "nudIndirim";
            this.nudIndirim.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.nudIndirim.Properties.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.nudIndirim.Properties.IsFloatValue = false;
            this.nudIndirim.Properties.MaxValue = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudIndirim.Properties.MinValue = new decimal(new int[] { 0, 0, 0, 0 });
            this.nudIndirim.Size = new System.Drawing.Size(158, 22);
            this.nudIndirim.TabIndex = 5;
            this.nudIndirim.EditValueChanged += new System.EventHandler(this.nudIndirim_EditValueChanged);
            // 
            // lblOdemeYontemi
            // 
            this.lblOdemeYontemi.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOdemeYontemi.Appearance.Options.UseFont = true;
            this.lblOdemeYontemi.Location = new System.Drawing.Point(14, 152);
            this.lblOdemeYontemi.Name = "lblOdemeYontemi";
            this.lblOdemeYontemi.Size = new System.Drawing.Size(97, 15);
            this.lblOdemeYontemi.TabIndex = 6;
            this.lblOdemeYontemi.Text = "Ödeme Yöntemi:";
            // 
            // cboOdemeYontemi
            // 
            this.cboOdemeYontemi.Location = new System.Drawing.Point(124, 148);
            this.cboOdemeYontemi.Name = "cboOdemeYontemi";
            this.cboOdemeYontemi.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboOdemeYontemi.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboOdemeYontemi.Size = new System.Drawing.Size(158, 22);
            this.cboOdemeYontemi.TabIndex = 7;
            // 
            // lblAraToplam
            // 
            this.lblAraToplam.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAraToplam.Appearance.Options.UseFont = true;
            this.lblAraToplam.Location = new System.Drawing.Point(14, 182);
            this.lblAraToplam.Name = "lblAraToplam";
            this.lblAraToplam.Size = new System.Drawing.Size(120, 15);
            this.lblAraToplam.TabIndex = 8;
            this.lblAraToplam.Text = "Ara Toplam: 0,00₺";
            // 
            // lblIndirimTutari
            // 
            this.lblIndirimTutari.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIndirimTutari.Appearance.ForeColor = System.Drawing.Color.IndianRed;
            this.lblIndirimTutari.Appearance.Options.UseFont = true;
            this.lblIndirimTutari.Appearance.Options.UseForeColor = true;
            this.lblIndirimTutari.Location = new System.Drawing.Point(14, 202);
            this.lblIndirimTutari.Name = "lblIndirimTutari";
            this.lblIndirimTutari.Size = new System.Drawing.Size(120, 15);
            this.lblIndirimTutari.TabIndex = 9;
            this.lblIndirimTutari.Text = "İndirim (%0): -0,00₺";
            // 
            // label4
            // 
            this.label4.Appearance.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.label4.Appearance.Options.UseFont = true;
            this.label4.Location = new System.Drawing.Point(14, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(98, 19);
            this.label4.TabIndex = 10;
            this.label4.Text = "Genel Toplam:";
            // 
            // lblOdemeTutari
            // 
            this.lblOdemeTutari.Appearance.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblOdemeTutari.Appearance.ForeColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.lblOdemeTutari.Appearance.Options.UseFont = true;
            this.lblOdemeTutari.Appearance.Options.UseForeColor = true;
            this.lblOdemeTutari.Location = new System.Drawing.Point(124, 224);
            this.lblOdemeTutari.Name = "lblOdemeTutari";
            this.lblOdemeTutari.Size = new System.Drawing.Size(140, 22);
            this.lblOdemeTutari.TabIndex = 11;
            this.lblOdemeTutari.Text = "0,00₺";
            // 
            // btnSiparisIptal
            // 
            this.btnSiparisIptal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSiparisIptal.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
            this.btnSiparisIptal.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnSiparisIptal.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnSiparisIptal.Appearance.Options.UseBackColor = true;
            this.btnSiparisIptal.Appearance.Options.UseFont = true;
            this.btnSiparisIptal.Appearance.Options.UseForeColor = true;
            this.btnSiparisIptal.Location = new System.Drawing.Point(570, 316);
            this.btnSiparisIptal.Name = "btnSiparisIptal";
            this.btnSiparisIptal.Size = new System.Drawing.Size(144, 46);
            this.btnSiparisIptal.TabIndex = 11;
            this.btnSiparisIptal.Text = "SİPARİŞ İPTAL";
            this.btnSiparisIptal.Click += new System.EventHandler(this.btnSiparisIptal_Click);
            // 
            // btnOdemeAl
            // 
            this.btnOdemeAl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOdemeAl.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnOdemeAl.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnOdemeAl.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnOdemeAl.Appearance.Options.UseBackColor = true;
            this.btnOdemeAl.Appearance.Options.UseFont = true;
            this.btnOdemeAl.Appearance.Options.UseForeColor = true;
            this.btnOdemeAl.Location = new System.Drawing.Point(724, 316);
            this.btnOdemeAl.Name = "btnOdemeAl";
            this.btnOdemeAl.Size = new System.Drawing.Size(144, 46);
            this.btnOdemeAl.TabIndex = 12;
            this.btnOdemeAl.Text = "ÖDEME AL";
            this.btnOdemeAl.Click += new System.EventHandler(this.btnOdemeAl_Click);
            // 
            // btnAiOner
            // 
            this.btnAiOner.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAiOner.Appearance.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnAiOner.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.btnAiOner.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnAiOner.Appearance.Options.UseBackColor = true;
            this.btnAiOner.Appearance.Options.UseFont = true;
            this.btnAiOner.Appearance.Options.UseForeColor = true;
            this.btnAiOner.Location = new System.Drawing.Point(570, 370);
            this.btnAiOner.Name = "btnAiOner";
            this.btnAiOner.Size = new System.Drawing.Size(298, 38);
            this.btnAiOner.TabIndex = 13;
            this.btnAiOner.Text = "AI ÜRÜN ÖNER";
            this.btnAiOner.Click += new System.EventHandler(this.btnAiOner_Click);
            // 
            // btnSil
            // 
            this.btnSil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSil.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSil.Appearance.Options.UseFont = true;
            this.btnSil.Location = new System.Drawing.Point(570, 414);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(298, 36);
            this.btnSil.TabIndex = 14;
            this.btnSil.Text = "SEÇİLİ ÜRÜNÜ SİL";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnYazdir
            // 
            this.btnYazdir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYazdir.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnYazdir.Appearance.Options.UseFont = true;
            this.btnYazdir.Location = new System.Drawing.Point(570, 456);
            this.btnYazdir.Name = "btnYazdir";
            this.btnYazdir.Size = new System.Drawing.Size(298, 36);
            this.btnYazdir.TabIndex = 15;
            this.btnYazdir.Text = "ADİSYON YAZDIR";
            this.btnYazdir.Click += new System.EventHandler(this.btnYazdir_Click);
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnaSayfa.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.Appearance.Options.UseFont = true;
            this.btnAnaSayfa.Location = new System.Drawing.Point(570, 502);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Size = new System.Drawing.Size(298, 44);
            this.btnAnaSayfa.TabIndex = 16;
            this.btnAnaSayfa.Text = "ANASAYFAYA DÖN";
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // SiparisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 562);
            this.Controls.Add(this.btnAnaSayfa);
            this.Controls.Add(this.btnYazdir);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnAiOner);
            this.Controls.Add(this.btnOdemeAl);
            this.Controls.Add(this.btnSiparisIptal);
            this.Controls.Add(this.grpMasaIslemleri);
            this.Controls.Add(this.lblNotDuygu);
            this.Controls.Add(this.txtSiparisNotu);
            this.Controls.Add(this.lblNot);
            this.Controls.Add(this.gcSiparisDetaylar);
            this.Controls.Add(this.btnSiparisDetayEkle);
            this.Controls.Add(this.nudUrunAdet);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboUrunler);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cboKategori);
            this.Controls.Add(this.lblKategori);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(860, 580);
            this.Name = "SiparisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sipariş Ekranı";
            ((System.ComponentModel.ISupportInitialize)(this.cboKategori.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboUrunler.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudUrunAdet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisDetaylar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisDetaylar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtSiparisNotu.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMasaIslemleri)).EndInit();
            this.grpMasaIslemleri.ResumeLayout(false);
            this.grpMasaIslemleri.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboMasaNolar.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudIndirim.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cboOdemeYontemi.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblKategori;
        private DevExpress.XtraEditors.ComboBoxEdit cboKategori;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraEditors.ComboBoxEdit cboUrunler;
        private DevExpress.XtraEditors.LabelControl label2;
        private DevExpress.XtraEditors.SpinEdit nudUrunAdet;
        private DevExpress.XtraEditors.SimpleButton btnSiparisDetayEkle;
        private DevExpress.XtraGrid.GridControl gcSiparisDetaylar;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSiparisDetaylar;
        private DevExpress.XtraEditors.LabelControl lblNot;
        private DevExpress.XtraEditors.TextEdit txtSiparisNotu;
        private DevExpress.XtraEditors.LabelControl lblNotDuygu;
        private DevExpress.XtraEditors.GroupControl grpMasaIslemleri;
        private DevExpress.XtraEditors.LabelControl lblMasaNo;
        private DevExpress.XtraEditors.LabelControl label3;
        private DevExpress.XtraEditors.ComboBoxEdit cboMasaNolar;
        private DevExpress.XtraEditors.SimpleButton btnMasaTasi;
        private DevExpress.XtraEditors.LabelControl lblIndirim;
        private DevExpress.XtraEditors.SpinEdit nudIndirim;
        private DevExpress.XtraEditors.LabelControl lblOdemeYontemi;
        private DevExpress.XtraEditors.ComboBoxEdit cboOdemeYontemi;
        private DevExpress.XtraEditors.LabelControl lblAraToplam;
        private DevExpress.XtraEditors.LabelControl lblIndirimTutari;
        private DevExpress.XtraEditors.LabelControl label4;
        private DevExpress.XtraEditors.LabelControl lblOdemeTutari;
        private DevExpress.XtraEditors.SimpleButton btnSiparisIptal;
        private DevExpress.XtraEditors.SimpleButton btnOdemeAl;
        private DevExpress.XtraEditors.SimpleButton btnAiOner;
        private DevExpress.XtraEditors.SimpleButton btnSil;
        private DevExpress.XtraEditors.SimpleButton btnYazdir;
        private DevExpress.XtraEditors.SimpleButton btnAnaSayfa;
    }
}
