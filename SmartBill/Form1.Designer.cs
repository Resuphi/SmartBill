namespace SmartBill
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.bbiUrunler = new DevExpress.XtraBars.BarButtonItem();
            this.bbiGecmisSiparisler = new DevExpress.XtraBars.BarButtonItem();
            this.bbiRaporlar = new DevExpress.XtraBars.BarButtonItem();
            this.bbiGunSonu = new DevExpress.XtraBars.BarButtonItem();
            this.bbiYapayZeka = new DevExpress.XtraBars.BarButtonItem();
            this.bbiMasaSayisi = new DevExpress.XtraBars.BarButtonItem();
            this.bbiEkranKlavyesi = new DevExpress.XtraBars.BarButtonItem();
            this.bbiYenile = new DevExpress.XtraBars.BarButtonItem();
            this.skinDropDownButtonItem1 = new DevExpress.XtraBars.SkinDropDownButtonItem();
            this.bciKoyuTema = new DevExpress.XtraBars.BarCheckItem();
            this.bsiMasaDurum = new DevExpress.XtraBars.BarStaticItem();
            this.bsiAktifTutar = new DevExpress.XtraBars.BarStaticItem();
            this.bsiVeritabaniDurum = new DevExpress.XtraBars.BarStaticItem();
            this.bsiGunlukCiro = new DevExpress.XtraBars.BarStaticItem();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.rpgIslemler = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgYapayZeka = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgAraclar = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.rpgGorunum = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.ribbonStatusBar1 = new DevExpress.XtraBars.Ribbon.RibbonStatusBar();
            this.pnlFiltreBar = new DevExpress.XtraEditors.PanelControl();
            this.btnFiltreTumu = new DevExpress.XtraEditors.SimpleButton();
            this.btnFiltreDolu = new DevExpress.XtraEditors.SimpleButton();
            this.btnFiltreBos = new DevExpress.XtraEditors.SimpleButton();
            this.txtMasaAra = new DevExpress.XtraEditors.TextEdit();
            this.lblOzetBant = new DevExpress.XtraEditors.LabelControl();
            this.tileMasalar = new DevExpress.XtraEditors.TileControl();
            this.tileGroupMasalar = new DevExpress.XtraEditors.TileGroup();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFiltreBar)).BeginInit();
            this.pnlFiltreBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMasaAra.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.bbiUrunler,
            this.bbiGecmisSiparisler,
            this.bbiRaporlar,
            this.bbiGunSonu,
            this.bbiYapayZeka,
            this.bbiMasaSayisi,
            this.bbiEkranKlavyesi,
            this.bbiYenile,
            this.skinDropDownButtonItem1,
            this.bciKoyuTema,
            this.bsiMasaDurum,
            this.bsiAktifTutar,
            this.bsiVeritabaniDurum,
            this.bsiGunlukCiro});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 20;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonControlStyle.Office2019;
            this.ribbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False;
            this.ribbonControl1.Size = new System.Drawing.Size(1200, 142);
            this.ribbonControl1.StatusBar = this.ribbonStatusBar1;
            // 
            // bbiUrunler
            // 
            this.bbiUrunler.Caption = "Ürünler / Menü";
            this.bbiUrunler.Id = 1;
            this.bbiUrunler.Name = "bbiUrunler";
            this.bbiUrunler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiUrunler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiUrunler_ItemClick);
            // 
            // bbiGecmisSiparisler
            // 
            this.bbiGecmisSiparisler.Caption = "Geçmiş Siparişler";
            this.bbiGecmisSiparisler.Id = 2;
            this.bbiGecmisSiparisler.Name = "bbiGecmisSiparisler";
            this.bbiGecmisSiparisler.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiGecmisSiparisler.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiGecmisSiparisler_ItemClick);
            // 
            // bbiRaporlar
            // 
            this.bbiRaporlar.Caption = "Raporlar && Grafikler";
            this.bbiRaporlar.Id = 3;
            this.bbiRaporlar.Name = "bbiRaporlar";
            this.bbiRaporlar.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiRaporlar.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiRaporlar_ItemClick);
            // 
            // bbiGunSonu
            // 
            this.bbiGunSonu.Caption = "Gün Sonu\n(Z-Raporu)";
            this.bbiGunSonu.Id = 14;
            this.bbiGunSonu.Name = "bbiGunSonu";
            this.bbiGunSonu.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiGunSonu.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiGunSonu_ItemClick);
            // 
            // bbiYapayZeka
            // 
            this.bbiYapayZeka.Caption = "AI Asistan\n(Gemini + ML.NET)";
            this.bbiYapayZeka.Id = 11;
            this.bbiYapayZeka.Name = "bbiYapayZeka";
            this.bbiYapayZeka.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiYapayZeka.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYapayZeka_ItemClick);
            // 
            // bbiMasaSayisi
            // 
            this.bbiMasaSayisi.Caption = "Masa Sayısı";
            this.bbiMasaSayisi.Id = 13;
            this.bbiMasaSayisi.Name = "bbiMasaSayisi";
            this.bbiMasaSayisi.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bbiMasaSayisi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiMasaSayisi_ItemClick);
            // 
            // bbiEkranKlavyesi
            // 
            this.bbiEkranKlavyesi.Caption = "Ekran Klavyesi";
            this.bbiEkranKlavyesi.Id = 4;
            this.bbiEkranKlavyesi.Name = "bbiEkranKlavyesi";
            this.bbiEkranKlavyesi.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiEkranKlavyesi_ItemClick);
            // 
            // bbiYenile
            // 
            this.bbiYenile.Caption = "Masaları Yenile";
            this.bbiYenile.Id = 5;
            this.bbiYenile.Name = "bbiYenile";
            this.bbiYenile.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.bbiYenile_ItemClick);
            // 
            // skinDropDownButtonItem1
            // 
            this.skinDropDownButtonItem1.Caption = "Tema Seç";
            this.skinDropDownButtonItem1.Id = 6;
            this.skinDropDownButtonItem1.Name = "skinDropDownButtonItem1";
            this.skinDropDownButtonItem1.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            // 
            // bciKoyuTema
            // 
            this.bciKoyuTema.Caption = "Koyu Tema";
            this.bciKoyuTema.Id = 7;
            this.bciKoyuTema.Name = "bciKoyuTema";
            this.bciKoyuTema.RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large;
            this.bciKoyuTema.CheckedChanged += new DevExpress.XtraBars.ItemClickEventHandler(this.bciKoyuTema_CheckedChanged);
            // 
            // bsiMasaDurum
            // 
            this.bsiMasaDurum.Caption = "Masalar: 50  |  Dolu: 0  |  Boş: 50";
            this.bsiMasaDurum.Id = 8;
            this.bsiMasaDurum.Name = "bsiMasaDurum";
            // 
            // bsiAktifTutar
            // 
            this.bsiAktifTutar.Caption = "Aktif Toplam: 0,00₺";
            this.bsiAktifTutar.Id = 9;
            this.bsiAktifTutar.Name = "bsiAktifTutar";
            // 
            // bsiVeritabaniDurum
            // 
            this.bsiVeritabaniDurum.Caption = "SQLite (EF Core)";
            this.bsiVeritabaniDurum.Id = 12;
            this.bsiVeritabaniDurum.Name = "bsiVeritabaniDurum";
            // 
            // bsiGunlukCiro
            // 
            this.bsiGunlukCiro.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Right;
            this.bsiGunlukCiro.Caption = "Ciro: 0,00₺";
            this.bsiGunlukCiro.Id = 10;
            this.bsiGunlukCiro.Name = "bsiGunlukCiro";
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.rpgIslemler,
            this.rpgYapayZeka,
            this.rpgAraclar,
            this.rpgGorunum});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Adisyon Yönetimi";
            // 
            // rpgIslemler
            // 
            this.rpgIslemler.ItemLinks.Add(this.bbiUrunler);
            this.rpgIslemler.ItemLinks.Add(this.bbiGecmisSiparisler);
            this.rpgIslemler.ItemLinks.Add(this.bbiRaporlar);
            this.rpgIslemler.ItemLinks.Add(this.bbiGunSonu);
            this.rpgIslemler.Name = "rpgIslemler";
            this.rpgIslemler.Text = "İşlemler";
            // 
            // rpgYapayZeka
            // 
            this.rpgYapayZeka.ItemLinks.Add(this.bbiYapayZeka);
            this.rpgYapayZeka.Name = "rpgYapayZeka";
            this.rpgYapayZeka.Text = "Yapay Zeka (AI)";
            // 
            // rpgAraclar
            // 
            this.rpgAraclar.ItemLinks.Add(this.bbiMasaSayisi);
            this.rpgAraclar.ItemLinks.Add(this.bbiYenile);
            this.rpgAraclar.ItemLinks.Add(this.bbiEkranKlavyesi);
            this.rpgAraclar.Name = "rpgAraclar";
            this.rpgAraclar.Text = "Araçlar";
            // 
            // rpgGorunum
            // 
            this.rpgGorunum.ItemLinks.Add(this.skinDropDownButtonItem1);
            this.rpgGorunum.ItemLinks.Add(this.bciKoyuTema);
            this.rpgGorunum.Name = "rpgGorunum";
            this.rpgGorunum.Text = "Görünüm / Tema";
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.ItemLinks.Add(this.bsiMasaDurum);
            this.ribbonStatusBar1.ItemLinks.Add(this.bsiAktifTutar);
            this.ribbonStatusBar1.ItemLinks.Add(this.bsiVeritabaniDurum);
            this.ribbonStatusBar1.ItemLinks.Add(this.bsiGunlukCiro);
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 690);
            this.ribbonStatusBar1.Name = "ribbonStatusBar1";
            this.ribbonStatusBar1.Ribbon = this.ribbonControl1;
            this.ribbonStatusBar1.Size = new System.Drawing.Size(1200, 30);
            // 
            // pnlFiltreBar
            // 
            this.pnlFiltreBar.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple;
            this.pnlFiltreBar.Controls.Add(this.lblOzetBant);
            this.pnlFiltreBar.Controls.Add(this.txtMasaAra);
            this.pnlFiltreBar.Controls.Add(this.btnFiltreBos);
            this.pnlFiltreBar.Controls.Add(this.btnFiltreDolu);
            this.pnlFiltreBar.Controls.Add(this.btnFiltreTumu);
            this.pnlFiltreBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltreBar.Location = new System.Drawing.Point(0, 142);
            this.pnlFiltreBar.Name = "pnlFiltreBar";
            this.pnlFiltreBar.Size = new System.Drawing.Size(1200, 54);
            this.pnlFiltreBar.TabIndex = 1;
            // 
            // btnFiltreTumu
            // 
            this.btnFiltreTumu.Location = new System.Drawing.Point(20, 10);
            this.btnFiltreTumu.Name = "btnFiltreTumu";
            this.btnFiltreTumu.Size = new System.Drawing.Size(155, 34);
            this.btnFiltreTumu.TabIndex = 0;
            this.btnFiltreTumu.Text = "Tüm Masalar (50)";
            this.btnFiltreTumu.Click += new System.EventHandler(this.btnFiltreTumu_Click);
            // 
            // btnFiltreDolu
            // 
            this.btnFiltreDolu.Location = new System.Drawing.Point(184, 10);
            this.btnFiltreDolu.Name = "btnFiltreDolu";
            this.btnFiltreDolu.Size = new System.Drawing.Size(115, 34);
            this.btnFiltreDolu.TabIndex = 1;
            this.btnFiltreDolu.Text = "Dolu (0)";
            this.btnFiltreDolu.Click += new System.EventHandler(this.btnFiltreDolu_Click);
            // 
            // btnFiltreBos
            // 
            this.btnFiltreBos.Location = new System.Drawing.Point(308, 10);
            this.btnFiltreBos.Name = "btnFiltreBos";
            this.btnFiltreBos.Size = new System.Drawing.Size(115, 34);
            this.btnFiltreBos.TabIndex = 2;
            this.btnFiltreBos.Text = "Boş (50)";
            this.btnFiltreBos.Click += new System.EventHandler(this.btnFiltreBos_Click);
            // 
            // txtMasaAra
            // 
            this.txtMasaAra.Location = new System.Drawing.Point(438, 13);
            this.txtMasaAra.Name = "txtMasaAra";
            this.txtMasaAra.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMasaAra.Properties.Appearance.Options.UseFont = true;
            this.txtMasaAra.Properties.NullValuePrompt = "Masa no ara (örn: 12)...";
            this.txtMasaAra.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtMasaAra.Size = new System.Drawing.Size(190, 28);
            this.txtMasaAra.TabIndex = 3;
            this.txtMasaAra.EditValueChanged += new System.EventHandler(this.txtMasaAra_EditValueChanged);
            // 
            // lblOzetBant
            // 
            this.lblOzetBant.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblOzetBant.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblOzetBant.Appearance.Options.UseFont = true;
            this.lblOzetBant.Appearance.Options.UseTextOptions = true;
            this.lblOzetBant.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.lblOzetBant.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.None;
            this.lblOzetBant.Location = new System.Drawing.Point(610, 17);
            this.lblOzetBant.Name = "lblOzetBant";
            this.lblOzetBant.Size = new System.Drawing.Size(570, 20);
            this.lblOzetBant.TabIndex = 4;
            this.lblOzetBant.Text = "İş Günü: 22.12.2026   •   Bugün: 0,00₺   •   Son 30 Gün: 0,00₺";
            // 
            // tileMasalar
            // 
            this.tileMasalar.AllowDrag = false;
            this.tileMasalar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tileMasalar.Groups.Add(this.tileGroupMasalar);
            this.tileMasalar.IndentBetweenItems = 14;
            this.tileMasalar.ItemSize = 104;
            this.tileMasalar.Location = new System.Drawing.Point(0, 196);
            this.tileMasalar.Name = "tileMasalar";
            this.tileMasalar.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.tileMasalar.Padding = new System.Windows.Forms.Padding(20, 14, 20, 20);
            this.tileMasalar.ScrollMode = DevExpress.XtraEditors.TileControlScrollMode.ScrollBar;
            this.tileMasalar.ShowGroupText = true;
            this.tileMasalar.AppearanceGroupText.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.tileMasalar.AppearanceGroupText.Options.UseFont = true;
            this.tileMasalar.Size = new System.Drawing.Size(1200, 494);
            this.tileMasalar.TabIndex = 2;
            this.tileMasalar.Text = "Masalar";
            this.tileMasalar.ItemClick += new DevExpress.XtraEditors.TileItemClickEventHandler(this.tileMasalar_ItemClick);
            // 
            // tileGroupMasalar
            // 
            this.tileGroupMasalar.Name = "tileGroupMasalar";
            this.tileGroupMasalar.Text = "Salon Masaları — Sipariş açmak veya düzenlemek için masaya tıklayın";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.tileMasalar);
            this.Controls.Add(this.pnlFiltreBar);
            this.Controls.Add(this.ribbonStatusBar1);
            this.Controls.Add(this.ribbonControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Ribbon = this.ribbonControl1;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.StatusBar = this.ribbonStatusBar1;
            this.Text = "SmartBill — Akıllı Adisyon Sistemi";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFiltreBar)).EndInit();
            this.pnlFiltreBar.ResumeLayout(false);
            this.pnlFiltreBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtMasaAra.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.BarButtonItem bbiUrunler;
        private DevExpress.XtraBars.BarButtonItem bbiGecmisSiparisler;
        private DevExpress.XtraBars.BarButtonItem bbiRaporlar;
        private DevExpress.XtraBars.BarButtonItem bbiGunSonu;
        private DevExpress.XtraBars.BarButtonItem bbiYapayZeka;
        private DevExpress.XtraBars.BarButtonItem bbiMasaSayisi;
        private DevExpress.XtraBars.BarButtonItem bbiEkranKlavyesi;
        private DevExpress.XtraBars.BarButtonItem bbiYenile;
        private DevExpress.XtraBars.SkinDropDownButtonItem skinDropDownButtonItem1;
        private DevExpress.XtraBars.BarCheckItem bciKoyuTema;
        private DevExpress.XtraBars.BarStaticItem bsiMasaDurum;
        private DevExpress.XtraBars.BarStaticItem bsiAktifTutar;
        private DevExpress.XtraBars.BarStaticItem bsiVeritabaniDurum;
        private DevExpress.XtraBars.BarStaticItem bsiGunlukCiro;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgIslemler;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgYapayZeka;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgAraclar;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup rpgGorunum;
        private DevExpress.XtraBars.Ribbon.RibbonStatusBar ribbonStatusBar1;
        private DevExpress.XtraEditors.PanelControl pnlFiltreBar;
        private DevExpress.XtraEditors.SimpleButton btnFiltreTumu;
        private DevExpress.XtraEditors.SimpleButton btnFiltreDolu;
        private DevExpress.XtraEditors.SimpleButton btnFiltreBos;
        private DevExpress.XtraEditors.TextEdit txtMasaAra;
        private DevExpress.XtraEditors.LabelControl lblOzetBant;
        private DevExpress.XtraEditors.TileControl tileMasalar;
        private DevExpress.XtraEditors.TileGroup tileGroupMasalar;
    }
}
