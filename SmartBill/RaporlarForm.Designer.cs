namespace SmartBill
{
    partial class RaporlarForm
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
            this.tlpKartlar = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCiro = new DevExpress.XtraEditors.PanelControl();
            this.lblCiroBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblCiroDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblCiroAlt = new DevExpress.XtraEditors.LabelControl();
            this.pnlOdenen = new DevExpress.XtraEditors.PanelControl();
            this.lblOdenenBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblOdenenDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblSon30Alt = new DevExpress.XtraEditors.LabelControl();
            this.pnlIptal = new DevExpress.XtraEditors.PanelControl();
            this.lblIptalBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblIptalDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblSiparisAlt = new DevExpress.XtraEditors.LabelControl();
            this.pnlOrtalama = new DevExpress.XtraEditors.PanelControl();
            this.lblOrtalamaBaslik = new DevExpress.XtraEditors.LabelControl();
            this.lblOrtalamaDeger = new DevExpress.XtraEditors.LabelControl();
            this.lblOrtalamaAlt = new DevExpress.XtraEditors.LabelControl();
            this.splitAna = new DevExpress.XtraEditors.SplitContainerControl();
            this.splitGrafikler = new DevExpress.XtraEditors.SplitContainerControl();
            this.chartUrunler = new DevExpress.XtraCharts.ChartControl();
            this.chartOdeme = new DevExpress.XtraCharts.ChartControl();
            this.pnlAltUst = new DevExpress.XtraEditors.PanelControl();
            this.lblTabloBaslik = new DevExpress.XtraEditors.LabelControl();
            this.btnExcelAktar = new DevExpress.XtraEditors.SimpleButton();
            this.btnPdfAktar = new DevExpress.XtraEditors.SimpleButton();
            this.tabAlt = new DevExpress.XtraTab.XtraTabControl();
            this.tpUrunler = new DevExpress.XtraTab.XtraTabPage();
            this.gcUrunRapor = new DevExpress.XtraGrid.GridControl();
            this.gvUrunRapor = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tpSon30Gun = new DevExpress.XtraTab.XtraTabPage();
            this.chartSon30Gun = new DevExpress.XtraCharts.ChartControl();
            this.tpGunSonu = new DevExpress.XtraTab.XtraTabPage();
            this.gcGunSonuRapor = new DevExpress.XtraGrid.GridControl();
            this.gvGunSonuRapor = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.tlpKartlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlCiro)).BeginInit();
            this.pnlCiro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOdenen)).BeginInit();
            this.pnlOdenen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlIptal)).BeginInit();
            this.pnlIptal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOrtalama)).BeginInit();
            this.pnlOrtalama.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).BeginInit();
            this.splitAna.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitGrafikler)).BeginInit();
            this.splitGrafikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartUrunler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOdeme)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAltUst)).BeginInit();
            this.pnlAltUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabAlt)).BeginInit();
            this.tabAlt.SuspendLayout();
            this.tpUrunler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcUrunRapor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUrunRapor)).BeginInit();
            this.tpSon30Gun.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSon30Gun)).BeginInit();
            this.tpGunSonu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcGunSonuRapor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGunSonuRapor)).BeginInit();
            this.SuspendLayout();
            // 
            // tlpKartlar
            // 
            this.tlpKartlar.ColumnCount = 4;
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKartlar.Controls.Add(this.pnlCiro, 0, 0);
            this.tlpKartlar.Controls.Add(this.pnlOdenen, 1, 0);
            this.tlpKartlar.Controls.Add(this.pnlIptal, 2, 0);
            this.tlpKartlar.Controls.Add(this.pnlOrtalama, 3, 0);
            this.tlpKartlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKartlar.Location = new System.Drawing.Point(0, 0);
            this.tlpKartlar.Name = "tlpKartlar";
            this.tlpKartlar.Padding = new System.Windows.Forms.Padding(8);
            this.tlpKartlar.RowCount = 1;
            this.tlpKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKartlar.Size = new System.Drawing.Size(1120, 108);
            this.tlpKartlar.TabIndex = 0;
            // 
            // pnlCiro (Bugünün Cirosu)
            // 
            this.pnlCiro.Appearance.BackColor = System.Drawing.Color.FromArgb(33, 140, 91);
            this.pnlCiro.Appearance.Options.UseBackColor = true;
            this.pnlCiro.Controls.Add(this.lblCiroAlt);
            this.pnlCiro.Controls.Add(this.lblCiroDeger);
            this.pnlCiro.Controls.Add(this.lblCiroBaslik);
            this.pnlCiro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCiro.Location = new System.Drawing.Point(13, 13);
            this.pnlCiro.Margin = new System.Windows.Forms.Padding(5);
            this.pnlCiro.Name = "pnlCiro";
            this.pnlCiro.Size = new System.Drawing.Size(266, 82);
            this.pnlCiro.TabIndex = 0;
            // 
            // lblCiroBaslik
            // 
            this.lblCiroBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblCiroBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblCiroBaslik.Appearance.Options.UseFont = true;
            this.lblCiroBaslik.Appearance.Options.UseForeColor = true;
            this.lblCiroBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblCiroBaslik.Name = "lblCiroBaslik";
            this.lblCiroBaslik.Size = new System.Drawing.Size(120, 17);
            this.lblCiroBaslik.Text = "BUGÜNÜN CİROSU";
            // 
            // lblCiroDeger
            // 
            this.lblCiroDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblCiroDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblCiroDeger.Appearance.Options.UseFont = true;
            this.lblCiroDeger.Appearance.Options.UseForeColor = true;
            this.lblCiroDeger.Location = new System.Drawing.Point(12, 26);
            this.lblCiroDeger.Name = "lblCiroDeger";
            this.lblCiroDeger.Size = new System.Drawing.Size(100, 32);
            this.lblCiroDeger.Text = "0,00₺";
            // 
            // lblCiroAlt
            // 
            this.lblCiroAlt.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblCiroAlt.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblCiroAlt.Appearance.Options.UseFont = true;
            this.lblCiroAlt.Appearance.Options.UseForeColor = true;
            this.lblCiroAlt.Location = new System.Drawing.Point(12, 60);
            this.lblCiroAlt.Name = "lblCiroAlt";
            this.lblCiroAlt.Size = new System.Drawing.Size(220, 14);
            this.lblCiroAlt.Text = "İş Günü: —";
            // 
            // pnlOdenen (Son 30 Gün Cirosu)
            // 
            this.pnlOdenen.Appearance.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.pnlOdenen.Appearance.Options.UseBackColor = true;
            this.pnlOdenen.Controls.Add(this.lblSon30Alt);
            this.pnlOdenen.Controls.Add(this.lblOdenenDeger);
            this.pnlOdenen.Controls.Add(this.lblOdenenBaslik);
            this.pnlOdenen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOdenen.Location = new System.Drawing.Point(289, 13);
            this.pnlOdenen.Margin = new System.Windows.Forms.Padding(5);
            this.pnlOdenen.Name = "pnlOdenen";
            this.pnlOdenen.Size = new System.Drawing.Size(266, 82);
            this.pnlOdenen.TabIndex = 1;
            // 
            // lblOdenenBaslik
            // 
            this.lblOdenenBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblOdenenBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblOdenenBaslik.Appearance.Options.UseFont = true;
            this.lblOdenenBaslik.Appearance.Options.UseForeColor = true;
            this.lblOdenenBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblOdenenBaslik.Name = "lblOdenenBaslik";
            this.lblOdenenBaslik.Size = new System.Drawing.Size(140, 17);
            this.lblOdenenBaslik.Text = "SON 30 GÜN CİROSU";
            // 
            // lblOdenenDeger
            // 
            this.lblOdenenDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblOdenenDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblOdenenDeger.Appearance.Options.UseFont = true;
            this.lblOdenenDeger.Appearance.Options.UseForeColor = true;
            this.lblOdenenDeger.Location = new System.Drawing.Point(12, 26);
            this.lblOdenenDeger.Name = "lblOdenenDeger";
            this.lblOdenenDeger.Size = new System.Drawing.Size(100, 32);
            this.lblOdenenDeger.Text = "0,00₺";
            // 
            // lblSon30Alt
            // 
            this.lblSon30Alt.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSon30Alt.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSon30Alt.Appearance.Options.UseFont = true;
            this.lblSon30Alt.Appearance.Options.UseForeColor = true;
            this.lblSon30Alt.Location = new System.Drawing.Point(12, 60);
            this.lblSon30Alt.Name = "lblSon30Alt";
            this.lblSon30Alt.Size = new System.Drawing.Size(220, 14);
            this.lblSon30Alt.Text = "Net: 0,00₺";
            // 
            // pnlIptal (Ödenen / İptal Siparişler)
            // 
            this.pnlIptal.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.pnlIptal.Appearance.Options.UseBackColor = true;
            this.pnlIptal.Controls.Add(this.lblSiparisAlt);
            this.pnlIptal.Controls.Add(this.lblIptalDeger);
            this.pnlIptal.Controls.Add(this.lblIptalBaslik);
            this.pnlIptal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIptal.Location = new System.Drawing.Point(565, 13);
            this.pnlIptal.Margin = new System.Windows.Forms.Padding(5);
            this.pnlIptal.Name = "pnlIptal";
            this.pnlIptal.Size = new System.Drawing.Size(266, 82);
            this.pnlIptal.TabIndex = 2;
            // 
            // lblIptalBaslik
            // 
            this.lblIptalBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblIptalBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblIptalBaslik.Appearance.Options.UseFont = true;
            this.lblIptalBaslik.Appearance.Options.UseForeColor = true;
            this.lblIptalBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblIptalBaslik.Name = "lblIptalBaslik";
            this.lblIptalBaslik.Size = new System.Drawing.Size(140, 17);
            this.lblIptalBaslik.Text = "ÖDENEN SİPARİŞLER";
            // 
            // lblIptalDeger
            // 
            this.lblIptalDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblIptalDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblIptalDeger.Appearance.Options.UseFont = true;
            this.lblIptalDeger.Appearance.Options.UseForeColor = true;
            this.lblIptalDeger.Location = new System.Drawing.Point(12, 26);
            this.lblIptalDeger.Name = "lblIptalDeger";
            this.lblIptalDeger.Size = new System.Drawing.Size(60, 32);
            this.lblIptalDeger.Text = "0";
            // 
            // lblSiparisAlt
            // 
            this.lblSiparisAlt.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblSiparisAlt.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSiparisAlt.Appearance.Options.UseFont = true;
            this.lblSiparisAlt.Appearance.Options.UseForeColor = true;
            this.lblSiparisAlt.Location = new System.Drawing.Point(12, 60);
            this.lblSiparisAlt.Name = "lblSiparisAlt";
            this.lblSiparisAlt.Size = new System.Drawing.Size(220, 14);
            this.lblSiparisAlt.Text = "İptal Edilen: 0";
            // 
            // pnlOrtalama
            // 
            this.pnlOrtalama.Appearance.BackColor = System.Drawing.Color.FromArgb(124, 58, 237);
            this.pnlOrtalama.Appearance.Options.UseBackColor = true;
            this.pnlOrtalama.Controls.Add(this.lblOrtalamaAlt);
            this.pnlOrtalama.Controls.Add(this.lblOrtalamaDeger);
            this.pnlOrtalama.Controls.Add(this.lblOrtalamaBaslik);
            this.pnlOrtalama.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlOrtalama.Location = new System.Drawing.Point(841, 13);
            this.pnlOrtalama.Margin = new System.Windows.Forms.Padding(5);
            this.pnlOrtalama.Name = "pnlOrtalama";
            this.pnlOrtalama.Size = new System.Drawing.Size(266, 82);
            this.pnlOrtalama.TabIndex = 3;
            // 
            // lblOrtalamaBaslik
            // 
            this.lblOrtalamaBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.lblOrtalamaBaslik.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblOrtalamaBaslik.Appearance.Options.UseFont = true;
            this.lblOrtalamaBaslik.Appearance.Options.UseForeColor = true;
            this.lblOrtalamaBaslik.Location = new System.Drawing.Point(12, 8);
            this.lblOrtalamaBaslik.Name = "lblOrtalamaBaslik";
            this.lblOrtalamaBaslik.Size = new System.Drawing.Size(140, 17);
            this.lblOrtalamaBaslik.Text = "ORTALAMA ADİSYON";
            // 
            // lblOrtalamaDeger
            // 
            this.lblOrtalamaDeger.Appearance.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblOrtalamaDeger.Appearance.ForeColor = System.Drawing.Color.White;
            this.lblOrtalamaDeger.Appearance.Options.UseFont = true;
            this.lblOrtalamaDeger.Appearance.Options.UseForeColor = true;
            this.lblOrtalamaDeger.Location = new System.Drawing.Point(12, 26);
            this.lblOrtalamaDeger.Name = "lblOrtalamaDeger";
            this.lblOrtalamaDeger.Size = new System.Drawing.Size(100, 32);
            this.lblOrtalamaDeger.Text = "0,00₺";
            // 
            // lblOrtalamaAlt
            // 
            this.lblOrtalamaAlt.Appearance.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblOrtalamaAlt.Appearance.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblOrtalamaAlt.Appearance.Options.UseFont = true;
            this.lblOrtalamaAlt.Appearance.Options.UseForeColor = true;
            this.lblOrtalamaAlt.Location = new System.Drawing.Point(12, 60);
            this.lblOrtalamaAlt.Name = "lblOrtalamaAlt";
            this.lblOrtalamaAlt.Size = new System.Drawing.Size(220, 14);
            this.lblOrtalamaAlt.Text = "Kapanan Gün (Z-Raporu): 0";
            // 
            // splitAna
            // 
            this.splitAna.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitAna.Horizontal = false;
            this.splitAna.Location = new System.Drawing.Point(0, 108);
            this.splitAna.Name = "splitAna";
            this.splitAna.Panel1.Controls.Add(this.splitGrafikler);
            this.splitAna.Panel2.Controls.Add(this.tabAlt);
            this.splitAna.Panel2.Controls.Add(this.pnlAltUst);
            this.splitAna.Size = new System.Drawing.Size(1120, 582);
            this.splitAna.SplitterPosition = 290;
            this.splitAna.TabIndex = 1;
            // 
            // splitGrafikler
            // 
            this.splitGrafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitGrafikler.Location = new System.Drawing.Point(0, 0);
            this.splitGrafikler.Name = "splitGrafikler";
            this.splitGrafikler.Panel1.Controls.Add(this.chartUrunler);
            this.splitGrafikler.Panel2.Controls.Add(this.chartOdeme);
            this.splitGrafikler.Size = new System.Drawing.Size(1120, 290);
            this.splitGrafikler.SplitterPosition = 600;
            this.splitGrafikler.TabIndex = 0;
            // 
            // chartUrunler
            // 
            this.chartUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartUrunler.Location = new System.Drawing.Point(0, 0);
            this.chartUrunler.Name = "chartUrunler";
            this.chartUrunler.Size = new System.Drawing.Size(600, 290);
            this.chartUrunler.TabIndex = 0;
            // 
            // chartOdeme
            // 
            this.chartOdeme.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartOdeme.Location = new System.Drawing.Point(0, 0);
            this.chartOdeme.Name = "chartOdeme";
            this.chartOdeme.Size = new System.Drawing.Size(515, 290);
            this.chartOdeme.TabIndex = 0;
            // 
            // pnlAltUst
            // 
            this.pnlAltUst.Controls.Add(this.btnPdfAktar);
            this.pnlAltUst.Controls.Add(this.btnExcelAktar);
            this.pnlAltUst.Controls.Add(this.lblTabloBaslik);
            this.pnlAltUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlAltUst.Location = new System.Drawing.Point(0, 0);
            this.pnlAltUst.Name = "pnlAltUst";
            this.pnlAltUst.Size = new System.Drawing.Size(1120, 42);
            this.pnlAltUst.TabIndex = 0;
            // 
            // lblTabloBaslik
            // 
            this.lblTabloBaslik.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTabloBaslik.Appearance.Options.UseFont = true;
            this.lblTabloBaslik.Location = new System.Drawing.Point(12, 12);
            this.lblTabloBaslik.Name = "lblTabloBaslik";
            this.lblTabloBaslik.Size = new System.Drawing.Size(260, 19);
            this.lblTabloBaslik.Text = "Detaylı Satış, 30 Günlük Trend ve Z-Raporları";
            // 
            // btnExcelAktar
            // 
            this.btnExcelAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcelAktar.Location = new System.Drawing.Point(826, 6);
            this.btnExcelAktar.Name = "btnExcelAktar";
            this.btnExcelAktar.Size = new System.Drawing.Size(138, 30);
            this.btnExcelAktar.TabIndex = 1;
            this.btnExcelAktar.Text = "Excel'e Aktar";
            this.btnExcelAktar.Click += new System.EventHandler(this.btnExcelAktar_Click);
            // 
            // btnPdfAktar
            // 
            this.btnPdfAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPdfAktar.Location = new System.Drawing.Point(972, 6);
            this.btnPdfAktar.Name = "btnPdfAktar";
            this.btnPdfAktar.Size = new System.Drawing.Size(136, 30);
            this.btnPdfAktar.TabIndex = 2;
            this.btnPdfAktar.Text = "PDF'e Aktar";
            this.btnPdfAktar.Click += new System.EventHandler(this.btnPdfAktar_Click);
            // 
            // tabAlt
            // 
            this.tabAlt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAlt.Location = new System.Drawing.Point(0, 42);
            this.tabAlt.Name = "tabAlt";
            this.tabAlt.SelectedTabPage = this.tpUrunler;
            this.tabAlt.Size = new System.Drawing.Size(1120, 245);
            this.tabAlt.TabIndex = 1;
            this.tabAlt.TabPages.AddRange(new DevExpress.XtraTab.XtraTabPage[] {
            this.tpUrunler,
            this.tpSon30Gun,
            this.tpGunSonu});
            // 
            // tpUrunler
            // 
            this.tpUrunler.Controls.Add(this.gcUrunRapor);
            this.tpUrunler.Name = "tpUrunler";
            this.tpUrunler.Size = new System.Drawing.Size(1114, 215);
            this.tpUrunler.Text = "Ürün Bazlı Satış Özeti";
            // 
            // gcUrunRapor
            // 
            this.gcUrunRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcUrunRapor.Location = new System.Drawing.Point(0, 0);
            this.gcUrunRapor.MainView = this.gvUrunRapor;
            this.gcUrunRapor.Name = "gcUrunRapor";
            this.gcUrunRapor.Size = new System.Drawing.Size(1114, 215);
            this.gcUrunRapor.TabIndex = 0;
            this.gcUrunRapor.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvUrunRapor});
            // 
            // gvUrunRapor
            // 
            this.gvUrunRapor.GridControl = this.gcUrunRapor;
            this.gvUrunRapor.Name = "gvUrunRapor";
            this.gvUrunRapor.OptionsBehavior.Editable = false;
            this.gvUrunRapor.OptionsFind.AlwaysVisible = true;
            this.gvUrunRapor.OptionsView.ShowFooter = true;
            this.gvUrunRapor.OptionsView.ShowGroupPanel = false;
            // 
            // tpSon30Gun
            // 
            this.tpSon30Gun.Controls.Add(this.chartSon30Gun);
            this.tpSon30Gun.Name = "tpSon30Gun";
            this.tpSon30Gun.Size = new System.Drawing.Size(1114, 215);
            this.tpSon30Gun.Text = "Son 30 Gün Ciro Grafiği";
            // 
            // chartSon30Gun
            // 
            this.chartSon30Gun.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSon30Gun.Location = new System.Drawing.Point(0, 0);
            this.chartSon30Gun.Name = "chartSon30Gun";
            this.chartSon30Gun.Size = new System.Drawing.Size(1114, 215);
            this.chartSon30Gun.TabIndex = 0;
            // 
            // tpGunSonu
            // 
            this.tpGunSonu.Controls.Add(this.gcGunSonuRapor);
            this.tpGunSonu.Name = "tpGunSonu";
            this.tpGunSonu.Size = new System.Drawing.Size(1114, 215);
            this.tpGunSonu.Text = "Kapanan Günler (Z-Raporları)";
            // 
            // gcGunSonuRapor
            // 
            this.gcGunSonuRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcGunSonuRapor.Location = new System.Drawing.Point(0, 0);
            this.gcGunSonuRapor.MainView = this.gvGunSonuRapor;
            this.gcGunSonuRapor.Name = "gcGunSonuRapor";
            this.gcGunSonuRapor.Size = new System.Drawing.Size(1114, 215);
            this.gcGunSonuRapor.TabIndex = 0;
            this.gcGunSonuRapor.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvGunSonuRapor});
            // 
            // gvGunSonuRapor
            // 
            this.gvGunSonuRapor.GridControl = this.gcGunSonuRapor;
            this.gvGunSonuRapor.Name = "gvGunSonuRapor";
            this.gvGunSonuRapor.OptionsBehavior.Editable = false;
            this.gvGunSonuRapor.OptionsView.ShowFooter = true;
            this.gvGunSonuRapor.OptionsView.ShowGroupPanel = false;
            // 
            // RaporlarForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1120, 690);
            this.Controls.Add(this.splitAna);
            this.Controls.Add(this.tlpKartlar);
            this.MinimumSize = new System.Drawing.Size(920, 580);
            this.Name = "RaporlarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Ciro Raporları, Son 30 Gün Analizi ve Z-Raporları (DevExpress Charts)";
            this.tlpKartlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlCiro)).EndInit();
            this.pnlCiro.ResumeLayout(false);
            this.pnlCiro.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOdenen)).EndInit();
            this.pnlOdenen.ResumeLayout(false);
            this.pnlOdenen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlIptal)).EndInit();
            this.pnlIptal.ResumeLayout(false);
            this.pnlIptal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlOrtalama)).EndInit();
            this.pnlOrtalama.ResumeLayout(false);
            this.pnlOrtalama.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitAna)).EndInit();
            this.splitAna.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitGrafikler)).EndInit();
            this.splitGrafikler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartUrunler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOdeme)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAltUst)).EndInit();
            this.pnlAltUst.ResumeLayout(false);
            this.pnlAltUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tabAlt)).EndInit();
            this.tabAlt.ResumeLayout(false);
            this.tpUrunler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcUrunRapor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvUrunRapor)).EndInit();
            this.tpSon30Gun.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSon30Gun)).EndInit();
            this.tpGunSonu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcGunSonuRapor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvGunSonuRapor)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tlpKartlar;
        private DevExpress.XtraEditors.PanelControl pnlCiro;
        private DevExpress.XtraEditors.LabelControl lblCiroBaslik;
        private DevExpress.XtraEditors.LabelControl lblCiroDeger;
        private DevExpress.XtraEditors.LabelControl lblCiroAlt;
        private DevExpress.XtraEditors.PanelControl pnlOdenen;
        private DevExpress.XtraEditors.LabelControl lblOdenenBaslik;
        private DevExpress.XtraEditors.LabelControl lblOdenenDeger;
        private DevExpress.XtraEditors.LabelControl lblSon30Alt;
        private DevExpress.XtraEditors.PanelControl pnlIptal;
        private DevExpress.XtraEditors.LabelControl lblIptalBaslik;
        private DevExpress.XtraEditors.LabelControl lblIptalDeger;
        private DevExpress.XtraEditors.LabelControl lblSiparisAlt;
        private DevExpress.XtraEditors.PanelControl pnlOrtalama;
        private DevExpress.XtraEditors.LabelControl lblOrtalamaBaslik;
        private DevExpress.XtraEditors.LabelControl lblOrtalamaDeger;
        private DevExpress.XtraEditors.LabelControl lblOrtalamaAlt;
        private DevExpress.XtraEditors.SplitContainerControl splitAna;
        private DevExpress.XtraEditors.SplitContainerControl splitGrafikler;
        private DevExpress.XtraCharts.ChartControl chartUrunler;
        private DevExpress.XtraCharts.ChartControl chartOdeme;
        private DevExpress.XtraEditors.PanelControl pnlAltUst;
        private DevExpress.XtraEditors.LabelControl lblTabloBaslik;
        private DevExpress.XtraEditors.SimpleButton btnExcelAktar;
        private DevExpress.XtraEditors.SimpleButton btnPdfAktar;
        private DevExpress.XtraTab.XtraTabControl tabAlt;
        private DevExpress.XtraTab.XtraTabPage tpUrunler;
        private DevExpress.XtraGrid.GridControl gcUrunRapor;
        private DevExpress.XtraGrid.Views.Grid.GridView gvUrunRapor;
        private DevExpress.XtraTab.XtraTabPage tpSon30Gun;
        private DevExpress.XtraCharts.ChartControl chartSon30Gun;
        private DevExpress.XtraTab.XtraTabPage tpGunSonu;
        private DevExpress.XtraGrid.GridControl gcGunSonuRapor;
        private DevExpress.XtraGrid.Views.Grid.GridView gvGunSonuRapor;
    }
}
