using DevExpress.Data;
using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SmartBill.Data;

namespace SmartBill
{
    public partial class GunSonuForm : XtraForm
    {
        private readonly KafeVeri _db;
        private readonly IVeriDeposu _veriDeposu;

        public bool GunKapatildi { get; private set; }

        public GunSonuForm(KafeVeri db, IVeriDeposu veriDeposu)
        {
            _db = db;
            _veriDeposu = veriDeposu;
            InitializeComponent();
            StilUygula();
            BilgileriYukle();
        }

        private void StilUygula()
        {
            UiStil.KartStilUygula(pnlBugunKart, UiStil.Yesil);
            UiStil.KartStilUygula(pnlSon30Kart, UiStil.Mavi);
            UiStil.GridStilUygula(gvGunSonulari);
            UiStil.ButonStilAyarla(btnGunuBitir, "svgimages/icon builder/actions_checkcircled.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnKapat, "svgimages/icon builder/actions_home.svg", null, 18);
        }

        private void BilgileriYukle()
        {
            _db.BosSiparisleriTemizle();

            lblAktifGun.Text = string.Format("Aktif İş Günü: {0:dd.MM.yyyy (dddd)}", _db.AktifIsGunu);

            int acikMasa = _db.AktifSiparisler.Count;
            if (acikMasa == 0)
            {
                lblAcikMasaDurum.Text = "● Açık Masa Yok — Gün sonu almaya hazır";
                lblAcikMasaDurum.Appearance.ForeColor = UiStil.Yesil;
                btnGunuBitir.Enabled = true;
            }
            else
            {
                lblAcikMasaDurum.Text = string.Format("⚠ Açık Masa: {0} — Önce açık masaları kapatın!", acikMasa);
                lblAcikMasaDurum.Appearance.ForeColor = UiStil.Kirmizi;
                btnGunuBitir.Enabled = false;
            }

            var bugunOdenenler = _db.BugununSiparisleri().Where(x => x.Durum == SiparisDurum.Odendi).ToList();
            decimal bugunCiro = _db.BugununCirosu();
            decimal bugunKomisyon = _db.BugununKomisyonu();
            decimal son30Ciro = _db.Son30GunCirosu();
            decimal nakit = bugunOdenenler.Where(x => x.OdemeTipi == "Nakit").Sum(x => x.OdenenTutar);
            decimal kart = bugunOdenenler.Where(x => x.OdemeTipi == "Kredi Kartı").Sum(x => x.OdenenTutar);
            decimal yemekKarti = bugunOdenenler.Where(x => x.OdemeTipi == "Yemek Kartı").Sum(x => x.OdenenTutar);

            lblBugunCiroDeger.Text = string.Format("{0:N2}₺", bugunCiro);
            lblSon30CiroDeger.Text = string.Format("{0:N2}₺", son30Ciro);
            lblDetayOzet.Text = string.Format(
                "Ödenen Sipariş: {0}   |   İptal: {1}   |   Net Kazanç: {2:N2}₺ (Komisyon: {3:N2}₺)\r\n" +
                "Nakit: {4:N2}₺   |   Kredi Kartı: {5:N2}₺   |   Yemek Kartı: {6:N2}₺",
                _db.BugununOdenenSayisi(),
                _db.BugununIptalSayisi(),
                bugunCiro - bugunKomisyon,
                bugunKomisyon,
                nakit, kart, yemekKarti);

            gcGunSonulari.DataSource = _db.GunSonuKayitlari
                .OrderByDescending(x => x.IsGunuTarihi)
                .ThenByDescending(x => x.Id)
                .ToList();

            gvGunSonulari.PopulateColumns();
            KolonlariAyarla();
        }

        private void KolonlariAyarla()
        {
            if (gvGunSonulari.Columns["AcilisZamani"] != null)
                gvGunSonulari.Columns["AcilisZamani"].Visible = false;

            if (gvGunSonulari.Columns["Id"] != null)
                gvGunSonulari.Columns["Id"].Caption = "Z No";
            if (gvGunSonulari.Columns["IsGunuTarihi"] != null)
            {
                gvGunSonulari.Columns["IsGunuTarihi"].Caption = "İş Günü";
                gvGunSonulari.Columns["IsGunuTarihi"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
                gvGunSonulari.Columns["IsGunuTarihi"].DisplayFormat.FormatString = "dd.MM.yyyy";
                gvGunSonulari.Columns["IsGunuTarihi"].SummaryItem.SummaryType = SummaryItemType.Count;
                gvGunSonulari.Columns["IsGunuTarihi"].SummaryItem.DisplayFormat = "{0} gün";
            }
            if (gvGunSonulari.Columns["KapanisZamani"] != null)
                gvGunSonulari.Columns["KapanisZamani"].Caption = "Kapanış Saati";
            if (gvGunSonulari.Columns["OdenenSiparisSayisi"] != null)
                gvGunSonulari.Columns["OdenenSiparisSayisi"].Caption = "Ödenen";
            if (gvGunSonulari.Columns["IptalSiparisSayisi"] != null)
                gvGunSonulari.Columns["IptalSiparisSayisi"].Caption = "İptal";

            string[] paraKolonlar = { "NakitCiro", "KrediKartiCiro", "YemekKartiCiro", "ToplamKomisyon", "ToplamCiro", "NetCiro" };
            string[] basliklar = { "Nakit (₺)", "Kart (₺)", "Yemek K. (₺)", "Komisyon (₺)", "Toplam Ciro (₺)", "Net Ciro (₺)" };
            for (int i = 0; i < paraKolonlar.Length; i++)
            {
                var col = gvGunSonulari.Columns[paraKolonlar[i]];
                if (col != null)
                {
                    col.Caption = basliklar[i];
                    col.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    col.DisplayFormat.FormatString = "N2";
                }
            }

            if (gvGunSonulari.Columns["ToplamCiro"] != null)
            {
                gvGunSonulari.Columns["ToplamCiro"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvGunSonulari.Columns["ToplamCiro"].SummaryItem.DisplayFormat = "{0:N2}₺";
            }
            if (gvGunSonulari.Columns["NetCiro"] != null)
            {
                gvGunSonulari.Columns["NetCiro"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvGunSonulari.Columns["NetCiro"].SummaryItem.DisplayFormat = "{0:N2}₺";
            }
            if (gvGunSonulari.Columns["Not"] != null)
                gvGunSonulari.Columns["Not"].Caption = "Gün Notu";
        }

        private void btnGunuBitir_Click(object sender, EventArgs e)
        {
            string onayMesaji = string.Format(
                "{0:dd.MM.yyyy} iş günü kapatılacak:\r\n\r\n" +
                "• Ödenen Sipariş: {1}\r\n" +
                "• Bugünün Cirosu: {2:N2}₺\r\n" +
                "• Yeni İş Günü: {3:dd.MM.yyyy}\r\n\r\n" +
                "Gün sonu alınıp Z-Raporu kaydedilsin mi?",
                _db.AktifIsGunu,
                _db.BugununOdenenSayisi(),
                _db.BugununCirosu(),
                _db.AktifIsGunu.AddDays(1));

            DialogResult dr = XtraMessageBox.Show(
                onayMesaji,
                "Gün Sonu Onayı (Z-Raporu)",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (dr != DialogResult.Yes)
                return;

            try
            {
                GunSonuKaydi kayit = _db.GunSonuYap(txtGunNotu.Text);
                _veriDeposu?.Kaydet(_db);
                GunKapatildi = true;
                ZRaporuDosyaYaz(kayit);

                txtGunNotu.Text = string.Empty;
                BilgileriYukle();

                XtraMessageBox.Show(
                    string.Format(
                        "Gün sonu tamamlandı!\r\n\r\n" +
                        "Kapanan Gün: {0:dd.MM.yyyy}\r\n" +
                        "Gün Cirosu: {1:N2}₺ (Net: {2:N2}₺)\r\n" +
                        "Yeni Aktif İş Günü: {3:dd.MM.yyyy}\r\n" +
                        "Z-Raporu dosyası oluşturuldu: z_raporu_{0:yyyyMMdd}.txt",
                        kayit.IsGunuTarihi, kayit.ToplamCiro, kayit.NetCiro, _db.AktifIsGunu),
                    "Z-Raporu Kaydedildi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Gün Sonu Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ZRaporuDosyaYaz(GunSonuKaydi k)
        {
            try
            {
                string dosya = string.Format("z_raporu_{0:yyyyMMdd}.txt", k.IsGunuTarihi);
                var sb = new StringBuilder();
                sb.AppendLine("============ Z-RAPORU (GÜN SONU) ============");
                sb.AppendLine("İş Günü Tarihi  : " + k.IsGunuTarihi.ToString("dd.MM.yyyy"));
                sb.AppendLine("Kapanış Zamanı  : " + k.KapanisZamani.ToString("dd.MM.yyyy HH:mm"));
                sb.AppendLine("---------------------------------------------");
                sb.AppendLine("Ödenen Sipariş  : " + k.OdenenSiparisSayisi);
                sb.AppendLine("İptal Sipariş   : " + k.IptalSiparisSayisi);
                sb.AppendLine("---------------------------------------------");
                sb.AppendLine(string.Format("Nakit Ciro      : {0:N2}₺", k.NakitCiro));
                sb.AppendLine(string.Format("Kredi Kartı     : {0:N2}₺", k.KrediKartiCiro));
                sb.AppendLine(string.Format("Yemek Kartı     : {0:N2}₺", k.YemekKartiCiro));
                sb.AppendLine("---------------------------------------------");
                sb.AppendLine(string.Format("TOPLAM CİRO     : {0:N2}₺", k.ToplamCiro));
                sb.AppendLine(string.Format("Toplam Komisyon : -{0:N2}₺", k.ToplamKomisyon));
                sb.AppendLine(string.Format("NET KAZANÇ      : {0:N2}₺", k.NetCiro));
                if (!string.IsNullOrWhiteSpace(k.Not))
                    sb.AppendLine("Gün Notu        : " + k.Not);
                sb.AppendLine("=============================================");
                File.WriteAllText(dosya, sb.ToString(), Encoding.UTF8);
            }
            catch (Exception)
            {
            }
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
