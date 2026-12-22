namespace SmartBill
{
    partial class YapayZekaAsistanForm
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
            this.lblMotorDurum = new DevExpress.XtraEditors.LabelControl();
            this.btnApiAyarla = new DevExpress.XtraEditors.SimpleButton();
            this.splitMain = new DevExpress.XtraEditors.SplitContainerControl();
            this.grpSohbet = new DevExpress.XtraEditors.GroupControl();
            this.pnlHizliButonlar = new System.Windows.Forms.FlowLayoutPanel();
            this.btnGunSonu = new DevExpress.XtraEditors.SimpleButton();
            this.btnKampanya = new DevExpress.XtraEditors.SimpleButton();
            this.btnEnKarli = new DevExpress.XtraEditors.SimpleButton();
            this.btnNotTarama = new DevExpress.XtraEditors.SimpleButton();
            this.txtSohbet = new DevExpress.XtraEditors.MemoEdit();
            this.pnlAltGirdi = new DevExpress.XtraEditors.PanelControl();
            this.txtSoru = new DevExpress.XtraEditors.TextEdit();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.grpMlNet = new DevExpress.XtraEditors.GroupControl();
            this.lblMlAciklama = new DevExpress.XtraEditors.LabelControl();
            this.txtDuyguGirdi = new DevExpress.XtraEditors.MemoEdit();
            this.btnDuyguAnaliz = new DevExpress.XtraEditors.SimpleButton();
            this.lblDuyguSonuc = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).BeginInit();
            this.pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grpSohbet)).BeginInit();
            this.grpSohbet.SuspendLayout();
            this.pnlHizliButonlar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSohbet.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAltGirdi)).BeginInit();
            this.pnlAltGirdi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlNet)).BeginInit();
            this.grpMlNet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDuyguGirdi.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.Controls.Add(this.btnApiAyarla);
            this.pnlUst.Controls.Add(this.lblMotorDurum);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1020, 48);
            this.pnlUst.TabIndex = 0;
            // 
            // lblMotorDurum
            // 
            this.lblMotorDurum.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMotorDurum.Appearance.Options.UseFont = true;
            this.lblMotorDurum.Location = new System.Drawing.Point(14, 15);
            this.lblMotorDurum.Name = "lblMotorDurum";
            this.lblMotorDurum.Size = new System.Drawing.Size(260, 19);
            this.lblMotorDurum.Text = "Aktif Motor: ML.NET Yerel Mod";
            // 
            // btnApiAyarla
            // 
            this.btnApiAyarla.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApiAyarla.Appearance.BackColor = System.Drawing.Color.FromArgb(111, 66, 193);
            this.btnApiAyarla.Appearance.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnApiAyarla.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnApiAyarla.Appearance.Options.UseBackColor = true;
            this.btnApiAyarla.Appearance.Options.UseFont = true;
            this.btnApiAyarla.Appearance.Options.UseForeColor = true;
            this.btnApiAyarla.Location = new System.Drawing.Point(796, 8);
            this.btnApiAyarla.Name = "btnApiAyarla";
            this.btnApiAyarla.Size = new System.Drawing.Size(210, 32);
            this.btnApiAyarla.TabIndex = 1;
            this.btnApiAyarla.Text = "Gemini API Anahtarı Ayarla";
            this.btnApiAyarla.Click += new System.EventHandler(this.btnApiAyarla_Click);
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 48);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.grpSohbet);
            this.splitMain.Panel2.Controls.Add(this.grpMlNet);
            this.splitMain.Size = new System.Drawing.Size(1020, 562);
            this.splitMain.SplitterPosition = 685;
            this.splitMain.TabIndex = 1;
            // 
            // grpSohbet
            // 
            this.grpSohbet.Controls.Add(this.txtSohbet);
            this.grpSohbet.Controls.Add(this.pnlAltGirdi);
            this.grpSohbet.Controls.Add(this.pnlHizliButonlar);
            this.grpSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpSohbet.Location = new System.Drawing.Point(0, 0);
            this.grpSohbet.Name = "grpSohbet";
            this.grpSohbet.Padding = new System.Windows.Forms.Padding(8);
            this.grpSohbet.Size = new System.Drawing.Size(685, 562);
            this.grpSohbet.TabIndex = 0;
            this.grpSohbet.Text = "Yapay Zeka İşletme ve Adisyon Asistanı (Gemini + ML.NET)";
            // 
            // pnlHizliButonlar
            // 
            this.pnlHizliButonlar.Controls.Add(this.btnGunSonu);
            this.pnlHizliButonlar.Controls.Add(this.btnKampanya);
            this.pnlHizliButonlar.Controls.Add(this.btnEnKarli);
            this.pnlHizliButonlar.Controls.Add(this.btnNotTarama);
            this.pnlHizliButonlar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHizliButonlar.Location = new System.Drawing.Point(10, 31);
            this.pnlHizliButonlar.Name = "pnlHizliButonlar";
            this.pnlHizliButonlar.Size = new System.Drawing.Size(665, 46);
            this.pnlHizliButonlar.TabIndex = 0;
            // 
            // btnGunSonu
            // 
            this.btnGunSonu.Size = new System.Drawing.Size(152, 34);
            this.btnGunSonu.Text = "Gün Sonu Analizi";
            this.btnGunSonu.Click += new System.EventHandler(this.btnGunSonu_Click);
            // 
            // btnKampanya
            // 
            this.btnKampanya.Size = new System.Drawing.Size(162, 34);
            this.btnKampanya.Text = "Kampanya Önerisi";
            this.btnKampanya.Click += new System.EventHandler(this.btnKampanya_Click);
            // 
            // btnEnKarli
            // 
            this.btnEnKarli.Size = new System.Drawing.Size(155, 34);
            this.btnEnKarli.Text = "En Çok Satanlar";
            this.btnEnKarli.Click += new System.EventHandler(this.btnEnKarli_Click);
            // 
            // btnNotTarama
            // 
            this.btnNotTarama.Size = new System.Drawing.Size(175, 34);
            this.btnNotTarama.Text = "Notlar Duygu Analizi";
            this.btnNotTarama.Click += new System.EventHandler(this.btnNotTarama_Click);
            // 
            // txtSohbet
            // 
            this.txtSohbet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSohbet.Location = new System.Drawing.Point(10, 73);
            this.txtSohbet.Name = "txtSohbet";
            this.txtSohbet.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.txtSohbet.Properties.Appearance.Options.UseFont = true;
            this.txtSohbet.Properties.ReadOnly = true;
            this.txtSohbet.Properties.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSohbet.Size = new System.Drawing.Size(665, 429);
            this.txtSohbet.TabIndex = 1;
            // 
            // pnlAltGirdi
            // 
            this.pnlAltGirdi.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
            this.pnlAltGirdi.Controls.Add(this.btnGonder);
            this.pnlAltGirdi.Controls.Add(this.txtSoru);
            this.pnlAltGirdi.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAltGirdi.Location = new System.Drawing.Point(10, 502);
            this.pnlAltGirdi.Name = "pnlAltGirdi";
            this.pnlAltGirdi.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.pnlAltGirdi.Size = new System.Drawing.Size(665, 50);
            this.pnlAltGirdi.TabIndex = 2;
            // 
            // txtSoru
            // 
            this.txtSoru.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSoru.Location = new System.Drawing.Point(0, 10);
            this.txtSoru.Name = "txtSoru";
            this.txtSoru.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoru.Properties.Appearance.Options.UseFont = true;
            this.txtSoru.Properties.NullValuePrompt = "İşletmeniz hakkında doğal dilde bir soru sorun...";
            this.txtSoru.Properties.NullValuePromptShowForEmptyValue = true;
            this.txtSoru.Size = new System.Drawing.Size(540, 28);
            this.txtSoru.TabIndex = 0;
            this.txtSoru.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSoru_KeyDown);
            // 
            // btnGonder
            // 
            this.btnGonder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGonder.Appearance.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
            this.btnGonder.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnGonder.Appearance.Options.UseBackColor = true;
            this.btnGonder.Appearance.Options.UseFont = true;
            this.btnGonder.Appearance.Options.UseForeColor = true;
            this.btnGonder.Location = new System.Drawing.Point(550, 9);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(115, 30);
            this.btnGonder.TabIndex = 1;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // grpMlNet
            // 
            this.grpMlNet.Controls.Add(this.lblDuyguSonuc);
            this.grpMlNet.Controls.Add(this.btnDuyguAnaliz);
            this.grpMlNet.Controls.Add(this.txtDuyguGirdi);
            this.grpMlNet.Controls.Add(this.lblMlAciklama);
            this.grpMlNet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMlNet.Location = new System.Drawing.Point(0, 0);
            this.grpMlNet.Name = "grpMlNet";
            this.grpMlNet.Padding = new System.Windows.Forms.Padding(10);
            this.grpMlNet.Size = new System.Drawing.Size(330, 562);
            this.grpMlNet.TabIndex = 0;
            this.grpMlNet.Text = "ML.NET Yerel Duygu Analizi";
            // 
            // lblMlAciklama
            // 
            this.lblMlAciklama.Appearance.Options.UseTextOptions = true;
            this.lblMlAciklama.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblMlAciklama.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblMlAciklama.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMlAciklama.Location = new System.Drawing.Point(12, 33);
            this.lblMlAciklama.Name = "lblMlAciklama";
            this.lblMlAciklama.Padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this.lblMlAciklama.Size = new System.Drawing.Size(306, 65);
            this.lblMlAciklama.Text = "Microsoft ML.NET (SdcaLogisticRegression) modeli bilgisayarınızda çevrimdışı çalışır. Bir müşteri yorumu veya sipariş notu girerek anında sınıflandırabilirsiniz:";
            // 
            // txtDuyguGirdi
            // 
            this.txtDuyguGirdi.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDuyguGirdi.EditValue = "Yemekler harika çok lezzetliydi, teşekkürler!";
            this.txtDuyguGirdi.Location = new System.Drawing.Point(12, 112);
            this.txtDuyguGirdi.Name = "txtDuyguGirdi";
            this.txtDuyguGirdi.Properties.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDuyguGirdi.Properties.Appearance.Options.UseFont = true;
            this.txtDuyguGirdi.Size = new System.Drawing.Size(304, 110);
            this.txtDuyguGirdi.TabIndex = 1;
            // 
            // btnDuyguAnaliz
            // 
            this.btnDuyguAnaliz.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDuyguAnaliz.Appearance.BackColor = System.Drawing.Color.FromArgb(2, 117, 216);
            this.btnDuyguAnaliz.Appearance.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDuyguAnaliz.Appearance.ForeColor = System.Drawing.Color.White;
            this.btnDuyguAnaliz.Appearance.Options.UseBackColor = true;
            this.btnDuyguAnaliz.Appearance.Options.UseFont = true;
            this.btnDuyguAnaliz.Appearance.Options.UseForeColor = true;
            this.btnDuyguAnaliz.Location = new System.Drawing.Point(12, 232);
            this.btnDuyguAnaliz.Name = "btnDuyguAnaliz";
            this.btnDuyguAnaliz.Size = new System.Drawing.Size(304, 38);
            this.btnDuyguAnaliz.TabIndex = 2;
            this.btnDuyguAnaliz.Text = "ML.NET ile Analiz Et";
            this.btnDuyguAnaliz.Click += new System.EventHandler(this.btnDuyguAnaliz_Click);
            // 
            // lblDuyguSonuc
            // 
            this.lblDuyguSonuc.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDuyguSonuc.Appearance.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDuyguSonuc.Appearance.Options.UseFont = true;
            this.lblDuyguSonuc.Appearance.Options.UseTextOptions = true;
            this.lblDuyguSonuc.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.lblDuyguSonuc.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.lblDuyguSonuc.Location = new System.Drawing.Point(12, 286);
            this.lblDuyguSonuc.Name = "lblDuyguSonuc";
            this.lblDuyguSonuc.Size = new System.Drawing.Size(304, 60);
            this.lblDuyguSonuc.Text = "Henüz analiz çalıştırılmadı.";
            // 
            // YapayZekaAsistanForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 610);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlUst);
            this.MinimumSize = new System.Drawing.Size(880, 520);
            this.Name = "YapayZekaAsistanForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Yapay Zeka (AI) Adisyon Asistanı — Gemini & ML.NET";
            ((System.ComponentModel.ISupportInitialize)(this.pnlUst)).EndInit();
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grpSohbet)).EndInit();
            this.grpSohbet.ResumeLayout(false);
            this.pnlHizliButonlar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSohbet.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pnlAltGirdi)).EndInit();
            this.pnlAltGirdi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.txtSoru.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.grpMlNet)).EndInit();
            this.grpMlNet.ResumeLayout(false);
            this.grpMlNet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txtDuyguGirdi.Properties)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private DevExpress.XtraEditors.PanelControl pnlUst;
        private DevExpress.XtraEditors.LabelControl lblMotorDurum;
        private DevExpress.XtraEditors.SimpleButton btnApiAyarla;
        private DevExpress.XtraEditors.SplitContainerControl splitMain;
        private DevExpress.XtraEditors.GroupControl grpSohbet;
        private System.Windows.Forms.FlowLayoutPanel pnlHizliButonlar;
        private DevExpress.XtraEditors.SimpleButton btnGunSonu;
        private DevExpress.XtraEditors.SimpleButton btnKampanya;
        private DevExpress.XtraEditors.SimpleButton btnEnKarli;
        private DevExpress.XtraEditors.SimpleButton btnNotTarama;
        private DevExpress.XtraEditors.MemoEdit txtSohbet;
        private DevExpress.XtraEditors.PanelControl pnlAltGirdi;
        private DevExpress.XtraEditors.TextEdit txtSoru;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
        private DevExpress.XtraEditors.GroupControl grpMlNet;
        private DevExpress.XtraEditors.LabelControl lblMlAciklama;
        private DevExpress.XtraEditors.MemoEdit txtDuyguGirdi;
        private DevExpress.XtraEditors.SimpleButton btnDuyguAnaliz;
        private DevExpress.XtraEditors.LabelControl lblDuyguSonuc;
    }
}
