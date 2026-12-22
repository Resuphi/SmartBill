using DevExpress.Data;
using DevExpress.Export;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SmartBill.Data;

namespace SmartBill
{
    public partial class RaporlarForm : XtraForm
    {
        private readonly KafeVeri db;

        public RaporlarForm(KafeVeri kafeVeri)
        {
            db = kafeVeri;
            InitializeComponent();
            StilUygula();
            RaporlariYukle();
        }

        private void StilUygula()
        {
            UiStil.KartStilUygula(pnlCiro, UiStil.Yesil);
            UiStil.KartStilUygula(pnlOdenen, UiStil.Mavi);
            UiStil.KartStilUygula(pnlIptal, UiStil.Turuncu);
            UiStil.KartStilUygula(pnlOrtalama, UiStil.Mor);

            UiStil.GridStilUygula(gvUrunRapor);
            UiStil.GridStilUygula(gvGunSonuRapor);
            UiStil.ButonStilAyarla(btnExcelAktar, "svgimages/export/exporttoxlsx.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnPdfAktar, "svgimages/export/exporttopdf.svg", UiStil.Kirmizi, 18);

            chartUrunler.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartOdeme.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartSon30Gun.BorderOptions.Visibility = DevExpress.Utils.DefaultBoolean.False;
            chartUrunler.PaletteName = "Office 2013";
            chartOdeme.PaletteName = "Office 2013";
            chartSon30Gun.PaletteName = "Office 2013";
        }

        private void RaporlariYukle()
        {
            decimal bugunCiro = db.BugununCirosu();
            decimal son30Ciro = db.Son30GunCirosu();
            decimal son30Komisyon = db.Son30GunKomisyonu();
            int odenen = db.OdenenSiparisSayisi();
            int iptal = db.IptalSiparisSayisi();
            decimal ortalama = db.OrtalamaAdisyonTutari();

            lblCiroDeger.Text = string.Format("{0:N2}₺", bugunCiro);
            lblCiroAlt.Text = string.Format("İş Günü: {0:dd.MM.yyyy} ({1} ödenen)", db.AktifIsGunu, db.BugununOdenenSayisi());

            lblOdenenDeger.Text = string.Format("{0:N2}₺", son30Ciro);
            lblSon30Alt.Text = string.Format("Net: {0:N2}₺ (Komisyon: {1:N2}₺)", son30Ciro - son30Komisyon, son30Komisyon);

            lblIptalDeger.Text = odenen.ToString();
            lblSiparisAlt.Text = string.Format("İptal Edilen: {0}  •  Tüm Ciro: {1:N2}₺", iptal, db.ToplamCiro());

            lblOrtalamaDeger.Text = string.Format("{0:N2}₺", ortalama);
            lblOrtalamaAlt.Text = string.Format("Kapanan Gün (Z-Raporu): {0}", db.GunSonuKayitlari.Count);

            List<UrunSatisRaporu> urunSatislar = db.EnCokSatilanUrunler();
            List<OdemeDagilimRaporu> odemeDagilim = db.OdemeYontemiDagilimi();
            List<GunlukCiroRaporu> gunlukTrend = db.Son30GunGunlukTrend();

            UrunGrafiginiOlustur(urunSatislar);
            OdemeGrafiginiOlustur(odemeDagilim);
            Son30GunGrafiginiOlustur(gunlukTrend);
            TabloyuYukle(urunSatislar);
            GunSonuTablosunuYukle();
        }

        private void UrunGrafiginiOlustur(List<UrunSatisRaporu> veriler)
        {
            chartUrunler.Series.Clear();
            chartUrunler.Titles.Clear();
            chartUrunler.Titles.Add(new ChartTitle
            {
                Text = "En Çok Satılan Ürünler (Adet)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            });

            Series seri = new Series("Satış Adedi", ViewType.Bar);
            foreach (UrunSatisRaporu item in veriler.Take(8))
            {
                seri.Points.Add(new SeriesPoint(item.UrunAd, item.ToplamAdet));
            }
            seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            if (seri.View is SideBySideBarSeriesView barView)
            {
                barView.ColorEach = true;
            }

            chartUrunler.Series.Add(seri);
            chartUrunler.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
            if (chartUrunler.Diagram is XYDiagram xy)
            {
                xy.AxisY.NumericScaleOptions.AutoGrid = false;
                xy.AxisY.NumericScaleOptions.GridSpacing = 1;
                xy.AxisY.Label.TextPattern = "{V:N0}";
            }
        }

        private void OdemeGrafiginiOlustur(List<OdemeDagilimRaporu> veriler)
        {
            chartOdeme.Series.Clear();
            chartOdeme.Titles.Clear();
            chartOdeme.Titles.Add(new ChartTitle
            {
                Text = "Ödeme Yöntemi Dağılımı (₺)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            });

            Series seri = new Series("Ödeme Yöntemleri", ViewType.Doughnut);
            foreach (OdemeDagilimRaporu item in veriler)
            {
                seri.Points.Add(new SeriesPoint(item.OdemeTipi, item.ToplamTutar));
            }

            seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            seri.Label.TextPattern = "{A}: {VP:P0} ({V:N2}₺)";
            seri.LegendTextPattern = "{A} ({V:N2}₺)";

            chartOdeme.Series.Add(seri);
            chartOdeme.Legend.Visibility = DevExpress.Utils.DefaultBoolean.True;
        }

        private void Son30GunGrafiginiOlustur(List<GunlukCiroRaporu> veriler)
        {
            chartSon30Gun.Series.Clear();
            chartSon30Gun.Titles.Clear();
            chartSon30Gun.Titles.Add(new ChartTitle
            {
                Text = "Son 30 Gün Günlük Ciro Grafiği (₺)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            });

            Series seri = new Series("Günlük Ciro", ViewType.Bar);
            foreach (GunlukCiroRaporu item in veriler)
            {
                seri.Points.Add(new SeriesPoint(item.TarihEtiketi, item.ToplamCiro));
            }

            seri.LabelsVisibility = DevExpress.Utils.DefaultBoolean.True;
            seri.Label.TextPattern = "{V:N0}₺";
            chartSon30Gun.Series.Add(seri);
            chartSon30Gun.Legend.Visibility = DevExpress.Utils.DefaultBoolean.False;
        }

        private void TabloyuYukle(List<UrunSatisRaporu> veriler)
        {
            gcUrunRapor.DataSource = veriler;
            gvUrunRapor.PopulateColumns();

            if (gvUrunRapor.Columns["UrunAd"] != null)
                gvUrunRapor.Columns["UrunAd"].Caption = "Ürün Adı";
            if (gvUrunRapor.Columns["ToplamAdet"] != null)
            {
                gvUrunRapor.Columns["ToplamAdet"].Caption = "Satılan Adet";
                gvUrunRapor.Columns["ToplamAdet"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvUrunRapor.Columns["ToplamAdet"].SummaryItem.DisplayFormat = "Toplam: {0} adet";
            }
            if (gvUrunRapor.Columns["ToplamTutar"] != null)
            {
                gvUrunRapor.Columns["ToplamTutar"].Caption = "Toplam Ciro (₺)";
                gvUrunRapor.Columns["ToplamTutar"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gvUrunRapor.Columns["ToplamTutar"].DisplayFormat.FormatString = "N2";
                gvUrunRapor.Columns["ToplamTutar"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvUrunRapor.Columns["ToplamTutar"].SummaryItem.DisplayFormat = "Genel Toplam: {0:N2}₺";
            }
        }

        private void GunSonuTablosunuYukle()
        {
            gcGunSonuRapor.DataSource = db.GunSonuKayitlari
                .OrderByDescending(x => x.IsGunuTarihi)
                .ThenByDescending(x => x.Id)
                .ToList();
            gvGunSonuRapor.PopulateColumns();

            if (gvGunSonuRapor.Columns["AcilisZamani"] != null)
                gvGunSonuRapor.Columns["AcilisZamani"].Visible = false;
            if (gvGunSonuRapor.Columns["Id"] != null)
                gvGunSonuRapor.Columns["Id"].Caption = "Z No";
            if (gvGunSonuRapor.Columns["IsGunuTarihi"] != null)
            {
                gvGunSonuRapor.Columns["IsGunuTarihi"].Caption = "İş Günü";
                gvGunSonuRapor.Columns["IsGunuTarihi"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                gvGunSonuRapor.Columns["IsGunuTarihi"].DisplayFormat.FormatString = "dd.MM.yyyy";
            }
            if (gvGunSonuRapor.Columns["KapanisZamani"] != null)
                gvGunSonuRapor.Columns["KapanisZamani"].Caption = "Kapanış";
            if (gvGunSonuRapor.Columns["OdenenSiparisSayisi"] != null)
                gvGunSonuRapor.Columns["OdenenSiparisSayisi"].Caption = "Ödenen";
            if (gvGunSonuRapor.Columns["IptalSiparisSayisi"] != null)
                gvGunSonuRapor.Columns["IptalSiparisSayisi"].Caption = "İptal";

            string[] paraKolonlar = { "NakitCiro", "KrediKartiCiro", "YemekKartiCiro", "ToplamKomisyon", "ToplamCiro", "NetCiro" };
            string[] basliklar = { "Nakit (₺)", "Kart (₺)", "Yemek K. (₺)", "Komisyon (₺)", "Toplam Ciro (₺)", "Net Ciro (₺)" };
            for (int i = 0; i < paraKolonlar.Length; i++)
            {
                var col = gvGunSonuRapor.Columns[paraKolonlar[i]];
                if (col != null)
                {
                    col.Caption = basliklar[i];
                    col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    col.DisplayFormat.FormatString = "N2";
                }
            }

            if (gvGunSonuRapor.Columns["ToplamCiro"] != null)
            {
                gvGunSonuRapor.Columns["ToplamCiro"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvGunSonuRapor.Columns["ToplamCiro"].SummaryItem.DisplayFormat = "Toplam: {0:N2}₺";
            }
            if (gvGunSonuRapor.Columns["NetCiro"] != null)
            {
                gvGunSonuRapor.Columns["NetCiro"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvGunSonuRapor.Columns["NetCiro"].SummaryItem.DisplayFormat = "Net: {0:N2}₺";
            }
            if (gvGunSonuRapor.Columns["Not"] != null)
                gvGunSonuRapor.Columns["Not"].Caption = "Not";
        }

        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            bool gunTabi = tabAlt.SelectedTabPage == tpGunSonu;
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = gunTabi ? "Gun_Sonu_Raporlari.xlsx" : "Satis_Raporu.xlsx"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var grid = gunTabi ? gcGunSonuRapor : gcUrunRapor;
                    grid.ExportToXlsx(sfd.FileName, new XlsxExportOptionsEx { ExportType = ExportType.WYSIWYG });
                    XtraMessageBox.Show("Rapor Excel dosyasına aktarıldı.", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnPdfAktar_Click(object sender, EventArgs e)
        {
            bool gunTabi = tabAlt.SelectedTabPage == tpGunSonu;
            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Dosyası (*.pdf)|*.pdf",
                FileName = gunTabi ? "Gun_Sonu_Raporlari.pdf" : "Satis_Raporu.pdf"
            })
            {
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    var grid = gunTabi ? gcGunSonuRapor : gcUrunRapor;
                    grid.ExportToPdf(sfd.FileName);
                    XtraMessageBox.Show("Rapor PDF dosyasına aktarıldı.", "Dışa Aktarma", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
