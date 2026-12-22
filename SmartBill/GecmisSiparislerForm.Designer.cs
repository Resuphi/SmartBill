namespace SmartBill
{
    partial class GecmisSiparislerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GecmisSiparislerForm));
            this.pnlUst = new DevExpress.XtraEditors.PanelControl();
            this.lblFiltre = new DevExpress.XtraEditors.LabelControl();
            this.cboDurumFiltre = new DevExpress.XtraEditors.ComboBoxEdit();
            this.btnExcelAktar = new DevExpress.XtraEditors.SimpleButton();
            this.btnPdfAktar = new DevExpress.XtraEditors.SimpleButton();
            this.splitContainer1 = new DevExpress.XtraEditors.SplitContainerControl();
            this.gcSiparisler = new DevExpress.XtraGrid.GridControl();
            this.gvSiparisler = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label1 = new DevExpress.XtraEditors.LabelControl();
            this.gcSiparisDetaylari = new DevExpress.XtraGrid.GridControl();
            this.gvSiparisDetaylari = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.label2 = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDurumFiltre.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisDetaylari)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisDetaylari)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.btnPdfAktar);
            this.pnlUst.Controls.Add(this.btnExcelAktar);
            this.pnlUst.Controls.Add(this.cboDurumFiltre);
            this.pnlUst.Controls.Add(this.lblFiltre);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(960, 48);
            this.pnlUst.TabIndex = 0;
            // 
            // lblFiltre
            // 
            this.lblFiltre.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Bold);
            this.lblFiltre.Appearance.Options.UseFont = true;
            this.lblFiltre.Location = new System.Drawing.Point(14, 16);
            this.lblFiltre.Name = "lblFiltre";
            this.lblFiltre.Size = new System.Drawing.Size(78, 16);
            this.lblFiltre.TabIndex = 0;
            this.lblFiltre.Text = "Durum Filtresi:";
            // 
            // cboDurumFiltre
            // 
            this.cboDurumFiltre.Location = new System.Drawing.Point(104, 13);
            this.cboDurumFiltre.Name = "cboDurumFiltre";
            this.cboDurumFiltre.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.cboDurumFiltre.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.cboDurumFiltre.Size = new System.Drawing.Size(170, 22);
            this.cboDurumFiltre.TabIndex = 1;
            this.cboDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.cboDurumFiltre_SelectedIndexChanged);
            // 
            // btnExcelAktar
            // 
            this.btnExcelAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExcelAktar.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnExcelAktar.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExcelAktar.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnExcelAktar.Appearance.Options.UseBackColor = true;
            this.btnExcelAktar.Appearance.Options.UseFont = true;
            this.btnExcelAktar.Appearance.Options.UseForeColor = true;
            this.btnExcelAktar.Location = new System.Drawing.Point(680, 9);
            this.btnExcelAktar.Name = "btnExcelAktar";
            this.btnExcelAktar.Size = new System.Drawing.Size(130, 30);
            this.btnExcelAktar.TabIndex = 2;
            this.btnExcelAktar.Text = "Excel'e Aktar";
            this.btnExcelAktar.Click += new System.EventHandler(this.btnExcelAktar_Click);
            // 
            // btnPdfAktar
            // 
            this.btnPdfAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPdfAktar.Appearance.BackColor = System.Drawing.Color.FromArgb(217, 83, 79);
            this.btnPdfAktar.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPdfAktar.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnPdfAktar.Appearance.Options.UseBackColor = true;
            this.btnPdfAktar.Appearance.Options.UseFont = true;
            this.btnPdfAktar.Appearance.Options.UseForeColor = true;
            this.btnPdfAktar.Location = new System.Drawing.Point(818, 9);
            this.btnPdfAktar.Name = "btnPdfAktar";
            this.btnPdfAktar.Size = new System.Drawing.Size(128, 30);
            this.btnPdfAktar.TabIndex = 3;
            this.btnPdfAktar.Text = "PDF'e Aktar";
            this.btnPdfAktar.Click += new System.EventHandler(this.btnPdfAktar_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Horizontal = false;
            this.splitContainer1.Location = new System.Drawing.Point(0, 48);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Panel1.Controls.Add(this.gcSiparisler);
            this.splitContainer1.Panel1.Controls.Add(this.label1);
            this.splitContainer1.Panel1.Text = "Siparişler";
            this.splitContainer1.Panel2.Controls.Add(this.gcSiparisDetaylari);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Text = "Sipariş Detayları";
            this.splitContainer1.Size = new System.Drawing.Size(960, 512);
            this.splitContainer1.SplitterPosition = 285;
            this.splitContainer1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label1.Appearance.Options.UseFont = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(8, 5, 0, 5);
            this.label1.Size = new System.Drawing.Size(960, 27);
            this.label1.TabIndex = 0;
            this.label1.Text = "Geçmiş Siparişler";
            // 
            // gcSiparisler
            // 
            this.gcSiparisler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcSiparisler.Location = new System.Drawing.Point(0, 27);
            this.gcSiparisler.MainView = this.gvSiparisler;
            this.gcSiparisler.Name = "gcSiparisler";
            this.gcSiparisler.Size = new System.Drawing.Size(960, 258);
            this.gcSiparisler.TabIndex = 1;
            this.gcSiparisler.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSiparisler});
            // 
            // gvSiparisler
            // 
            this.gvSiparisler.GridControl = this.gcSiparisler;
            this.gvSiparisler.Name = "gvSiparisler";
            this.gvSiparisler.OptionsBehavior.Editable = false;
            this.gvSiparisler.OptionsFind.AlwaysVisible = true;
            this.gvSiparisler.OptionsView.ShowFooter = true;
            this.gvSiparisler.OptionsView.ShowGroupPanel = false;
            this.gvSiparisler.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gvSiparisler_FocusedRowChanged);
            // 
            // label2
            // 
            this.label2.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Appearance.Options.UseFont = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(8, 5, 0, 5);
            this.label2.Size = new System.Drawing.Size(960, 27);
            this.label2.TabIndex = 0;
            this.label2.Text = "Seçili Sipariş Detayları";
            // 
            // gcSiparisDetaylari
            // 
            this.gcSiparisDetaylari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gcSiparisDetaylari.Location = new System.Drawing.Point(0, 27);
            this.gcSiparisDetaylari.MainView = this.gvSiparisDetaylari;
            this.gcSiparisDetaylari.Name = "gcSiparisDetaylari";
            this.gcSiparisDetaylari.Size = new System.Drawing.Size(960, 195);
            this.gcSiparisDetaylari.TabIndex = 1;
            this.gcSiparisDetaylari.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gvSiparisDetaylari});
            // 
            // gvSiparisDetaylari
            // 
            this.gvSiparisDetaylari.GridControl = this.gcSiparisDetaylari;
            this.gvSiparisDetaylari.Name = "gvSiparisDetaylari";
            this.gvSiparisDetaylari.OptionsBehavior.Editable = false;
            this.gvSiparisDetaylari.OptionsView.ShowFooter = true;
            this.gvSiparisDetaylari.OptionsView.ShowGroupPanel = false;
            // 
            // GecmisSiparislerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 560);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.pnlUst);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 480);
            this.Name = "GecmisSiparislerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Geçmiş Siparişler";
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cboDurumFiltre.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gcSiparisDetaylari)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSiparisDetaylari)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblFiltre;
        private DevExpress.XtraEditors.ComboBoxEdit cboDurumFiltre;
        private DevExpress.XtraEditors.SimpleButton btnExcelAktar;
        private DevExpress.XtraEditors.SimpleButton btnPdfAktar;
        private DevExpress.XtraEditors.SplitContainerControl splitContainer1;
        private DevExpress.XtraGrid.GridControl gcSiparisler;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSiparisler;
        private DevExpress.XtraEditors.LabelControl label1;
        private DevExpress.XtraGrid.GridControl gcSiparisDetaylari;
        private DevExpress.XtraGrid.Views.Grid.GridView gvSiparisDetaylari;
        private DevExpress.XtraEditors.LabelControl label2;
    }
}
