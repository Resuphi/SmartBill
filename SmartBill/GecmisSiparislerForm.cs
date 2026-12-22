using DevExpress.Data;
using DevExpress.Export;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartBill.Data;

namespace SmartBill
{
    public partial class GecmisSiparislerForm : XtraForm
    {
        private readonly KafeVeri db;

        public GecmisSiparislerForm(KafeVeri kafeVeri)
        {
            db = kafeVeri;
            InitializeComponent();
            StilUygula();

            cboDurumFiltre.Properties.Items.AddRange(new object[] { "Tüm Siparişler", "Ödendi", "İptal Edildi" });
            cboDurumFiltre.SelectedIndex = 0;

            ListeyiYenile();
        }

        private void StilUygula()
        {
            UiStil.GridStilUygula(gvSiparisler);
            UiStil.GridStilUygula(gvSiparisDetaylari);
            UiStil.ButonStilAyarla(btnExcelAktar, "svgimages/export/exporttoxlsx.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnPdfAktar, "svgimages/export/exporttopdf.svg", UiStil.Kirmizi, 18);
            gvSiparisler.RowCellStyle += GvSiparisler_RowCellStyle;
        }

        private void GvSiparisler_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column != null && e.Column.FieldName == "Durum" && e.CellValue is SiparisDurum durum)
            {
                e.Appearance.Font = new Font("Segoe UI Semibold", 9.5F);
                e.Appearance.ForeColor = durum == SiparisDurum.Odendi ? UiStil.Yesil : UiStil.Kirmizi;
            }
        }

        private void ListeyiYenile()
        {
            IEnumerable<Siparis> sorgu = db.GecmisSiparisler;

            if (cboDurumFiltre.SelectedIndex == 1)
                sorgu = sorgu.Where(x => x.Durum == SiparisDurum.Odendi);
            else if (cboDurumFiltre.SelectedIndex == 2)
                sorgu = sorgu.Where(x => x.Durum == SiparisDurum.Iptal);

            var liste = sorgu.OrderByDescending(x => x.KapanisZamani).ToList();
            gcSiparisler.DataSource = liste;
            gvSiparisler.PopulateColumns();
            KolonlariAyarla();

            if (liste.Count == 0)
            {
                gcSiparisDetaylari.DataSource = null;
            }
            else if (gvSiparisler.GetRow(0) is Siparis ilk)
            {
                DetaylariGoster(ilk);
            }
        }

        private void KolonlariAyarla()
        {
            string[] gizlenecekler = { "BosMu", "ToplamUrunAdedi", "OdemeOzeti", "ToplamTutarTL", "GunSonuId" };
            foreach (string col in gizlenecekler)
            {
                if (gvSiparisler.Columns[col] != null)
                    gvSiparisler.Columns[col].Visible = false;
            }

            if (gvSiparisler.Columns["Id"] != null)
                gvSiparisler.Columns["Id"].Caption = "Sipariş No";
            if (gvSiparisler.Columns["IsGunuTarihi"] != null)
            {
                gvSiparisler.Columns["IsGunuTarihi"].Caption = "İş Günü";
                gvSiparisler.Columns["IsGunuTarihi"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                gvSiparisler.Columns["IsGunuTarihi"].DisplayFormat.FormatString = "dd.MM.yyyy";
            }
            if (gvSiparisler.Columns["MasaNo"] != null)
            {
                gvSiparisler.Columns["MasaNo"].Caption = "Masa No";
                gvSiparisler.Columns["MasaNo"].SummaryItem.SummaryType = SummaryItemType.Count;
                gvSiparisler.Columns["MasaNo"].SummaryItem.DisplayFormat = "Toplam: {0} sipariş";
            }
            if (gvSiparisler.Columns["AcilisZamani"] != null)
                gvSiparisler.Columns["AcilisZamani"].Caption = "Açılış Zamanı";
            if (gvSiparisler.Columns["KapanisZamani"] != null)
                gvSiparisler.Columns["KapanisZamani"].Caption = "Kapanış Zamanı";
            if (gvSiparisler.Columns["Durum"] != null)
                gvSiparisler.Columns["Durum"].Caption = "Durum";
            if (gvSiparisler.Columns["OdemeTipi"] != null)
                gvSiparisler.Columns["OdemeTipi"].Caption = "Ödeme Yöntemi";
            if (gvSiparisler.Columns["IndirimOrani"] != null)
                gvSiparisler.Columns["IndirimOrani"].Caption = "İndirim (%)";
            if (gvSiparisler.Columns["Not"] != null)
                gvSiparisler.Columns["Not"].Caption = "Sipariş Notu";
            if (gvSiparisler.Columns["OdenenTutar"] != null)
            {
                gvSiparisler.Columns["OdenenTutar"].Caption = "Ödenen Tutar (₺)";
                gvSiparisler.Columns["OdenenTutar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gvSiparisler.Columns["OdenenTutar"].DisplayFormat.FormatString = "N2";
                gvSiparisler.Columns["OdenenTutar"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvSiparisler.Columns["OdenenTutar"].SummaryItem.DisplayFormat = "Ciro: {0:N2}₺";
            }
            if (gvSiparisler.Columns["KomisyonTutari"] != null)
            {
                gvSiparisler.Columns["KomisyonTutari"].Caption = "Komisyon (₺)";
                gvSiparisler.Columns["KomisyonTutari"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gvSiparisler.Columns["KomisyonTutari"].DisplayFormat.FormatString = "N2";
                gvSiparisler.Columns["KomisyonTutari"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvSiparisler.Columns["KomisyonTutari"].SummaryItem.DisplayFormat = "Komisyon: {0:N2}₺";
            }
        }

        private void DetaylariGoster(Siparis siparis)
        {
            gcSiparisDetaylari.DataSource = siparis.siparisDetaylar;
            gvSiparisDetaylari.PopulateColumns();
            if (gvSiparisDetaylari.Columns["Id"] != null)
                gvSiparisDetaylari.Columns["Id"].Visible = false;
            if (gvSiparisDetaylari.Columns["UrunId"] != null)
                gvSiparisDetaylari.Columns["UrunId"].Visible = false;
            if (gvSiparisDetaylari.Columns["UrunAd"] != null)
                gvSiparisDetaylari.Columns["UrunAd"].Caption = "Ürün Adı";
            if (gvSiparisDetaylari.Columns["KategoriAd"] != null)
                gvSiparisDetaylari.Columns["KategoriAd"].Caption = "Kategori";
            if (gvSiparisDetaylari.Columns["BirimFiyat"] != null)
                gvSiparisDetaylari.Columns["BirimFiyat"].Caption = "Birim Fiyat (₺)";
            if (gvSiparisDetaylari.Columns["Adet"] != null)
            {
                gvSiparisDetaylari.Columns["Adet"].Caption = "Adet";
                gvSiparisDetaylari.Columns["Adet"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvSiparisDetaylari.Columns["Adet"].SummaryItem.DisplayFormat = "Toplam: {0}";
            }
            if (gvSiparisDetaylari.Columns["TutarTL"] != null)
                gvSiparisDetaylari.Columns["TutarTL"].Caption = "Tutar";
        }

        private void gvSiparisler_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            if (gvSiparisler.GetRow(e.FocusedRowHandle) is Siparis siparis)
            {
                DetaylariGoster(siparis);
            }
        }

        private void cboDurumFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = "Gecmis_Siparisler.xlsx"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    gcSiparisler.ExportToXlsx(sfd.FileName, new XlsxExportOptionsEx { ExportType = ExportType.WYSIWYG });
                    XtraMessageBox.Show("Geçmiş siparişler Excel dosyasına aktarıldı.", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPdfAktar_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = "Gecmis_Siparisler.pdf"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    gcSiparisler.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("Geçmiş siparişler PDF dosyasına aktarıldı.", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
