using DevExpress.Data;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SmartBill.Data;
using SmartBill.Data.AI;

namespace SmartBill
{
    public partial class SiparisForm : XtraForm
    {
        private readonly KafeVeri db;
        private readonly Siparis siparis;
        private readonly IYapayZekaServisi _aiServisi;
        private readonly BindingList<SiparisDetay> blSiparisDetaylar;

        public event Action<int, int> MasaTasindi;

        public SiparisForm(KafeVeri kafeVeri, Siparis siparis, IYapayZekaServisi aiServisi = null)
        {
            db = kafeVeri;
            this.siparis = siparis;
            _aiServisi = aiServisi ?? new HibritYapayZekaServisi();
            blSiparisDetaylar = new BindingList<SiparisDetay>(siparis.siparisDetaylar);
            blSiparisDetaylar.ListChanged += BlSiparisDetaylar_ListChanged;

            InitializeComponent();
            StilUygula();

            Text = "Masa " + siparis.MasaNo + " - Sipariş Ekranı";
            lblMasaNo.Text = string.Format("MASA\n{0:00}", siparis.MasaNo);
            txtSiparisNotu.Text = siparis.Not ?? string.Empty;
            nudIndirim.Value = siparis.IndirimOrani;

            KategorileriYukle();
            OdemeYontemleriniYukle();
            MasaNolariYukle();

            gcSiparisDetaylar.DataSource = blSiparisDetaylar;
            gvSiparisDetaylar.PopulateColumns();
            KolonBasliklariniAyarla();
            TutarlariGuncelle();
            NotDuygusunuGuncelle();
        }

        private void StilUygula()
        {
            UiStil.GridStilUygula(gvSiparisDetaylar);
            UiStil.ButonStilAyarla(btnSiparisDetayEkle, "svgimages/icon builder/actions_addcircled.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnOdemeAl, "svgimages/icon builder/business_money.svg", UiStil.Yesil, 20);
            UiStil.ButonStilAyarla(btnSiparisIptal, "svgimages/icon builder/actions_deletecircled.svg", UiStil.Kirmizi, 20);
            UiStil.ButonStilAyarla(btnAiOner, "svgimages/icon builder/business_idea.svg", UiStil.Mor, 18);
            UiStil.ButonStilAyarla(btnMasaTasi, "svgimages/icon builder/actions_arrow1right.svg", UiStil.Mavi, 16);
            UiStil.ButonStilAyarla(btnSil, "svgimages/icon builder/actions_trash.svg", null, 18);
            UiStil.ButonStilAyarla(btnYazdir, "svgimages/icon builder/actions_print.svg", null, 18);
            UiStil.ButonStilAyarla(btnAnaSayfa, "svgimages/icon builder/actions_home.svg", null, 18);
        }

        private void KategorileriYukle()
        {
            cboKategori.Properties.Items.Clear();
            cboKategori.Properties.Items.Add(new KategoriSecenek(null, "Tüm Kategoriler"));
            foreach (KategoriSecenek kat in UrunKategoriYardimcisi.TumKategoriler())
            {
                cboKategori.Properties.Items.Add(kat);
            }
            cboKategori.SelectedIndex = 0;
            UrunleriFiltrele();
        }

        private void UrunleriFiltrele()
        {
            KategoriSecenek seciliKategori = cboKategori.SelectedItem as KategoriSecenek;
            IEnumerable<Urun> urunler = db.Urunler;
            if (seciliKategori != null && seciliKategori.Deger.HasValue)
            {
                urunler = urunler.Where(u => u.Kategori == seciliKategori.Deger.Value);
            }

            cboUrunler.Properties.Items.Clear();
            foreach (Urun urun in urunler)
            {
                cboUrunler.Properties.Items.Add(urun);
            }

            if (cboUrunler.Properties.Items.Count > 0)
                cboUrunler.SelectedIndex = 0;
            else
                cboUrunler.SelectedIndex = -1;
        }

        private void OdemeYontemleriniYukle()
        {
            cboOdemeYontemi.Properties.Items.Clear();
            foreach (IOdemeYontemi yontem in OdemeYontemi.TumYontemler())
            {
                cboOdemeYontemi.Properties.Items.Add(yontem);
            }
            if (cboOdemeYontemi.Properties.Items.Count > 0)
                cboOdemeYontemi.SelectedIndex = 0;
        }

        private void KolonBasliklariniAyarla()
        {
            if (gvSiparisDetaylar.Columns["Id"] != null)
                gvSiparisDetaylar.Columns["Id"].Visible = false;
            if (gvSiparisDetaylar.Columns["UrunId"] != null)
                gvSiparisDetaylar.Columns["UrunId"].Visible = false;

            if (gvSiparisDetaylar.Columns["UrunAd"] != null)
                gvSiparisDetaylar.Columns["UrunAd"].Caption = "Ürün Adı";
            if (gvSiparisDetaylar.Columns["KategoriAd"] != null)
                gvSiparisDetaylar.Columns["KategoriAd"].Caption = "Kategori";
            if (gvSiparisDetaylar.Columns["BirimFiyat"] != null)
            {
                gvSiparisDetaylar.Columns["BirimFiyat"].Caption = "Birim Fiyat";
                gvSiparisDetaylar.Columns["BirimFiyat"].DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                gvSiparisDetaylar.Columns["BirimFiyat"].DisplayFormat.FormatString = "N2";
            }
            if (gvSiparisDetaylar.Columns["Adet"] != null)
            {
                gvSiparisDetaylar.Columns["Adet"].Caption = "Adet";
                gvSiparisDetaylar.Columns["Adet"].SummaryItem.SummaryType = SummaryItemType.Sum;
                gvSiparisDetaylar.Columns["Adet"].SummaryItem.DisplayFormat = "Toplam: {0}";
            }
            if (gvSiparisDetaylar.Columns["TutarTL"] != null)
                gvSiparisDetaylar.Columns["TutarTL"].Caption = "Tutar";
        }

        private void MasaNolariYukle()
        {
            cboMasaNolar.Properties.Items.Clear();
            for (int i = 1; i <= db.MasaSayisi; i++)
            {
                if (!db.MasaDoluMu(i) || i == siparis.MasaNo)
                {
                    cboMasaNolar.Properties.Items.Add(i);
                }
            }
            cboMasaNolar.SelectedItem = siparis.MasaNo;
        }

        private void TutarlariGuncelle()
        {
            decimal araToplam = siparis.AraToplam();
            decimal indirim = siparis.IndirimTutari();
            decimal netTutar = siparis.TutarHesapla();

            lblAraToplam.Text = string.Format("Ara Toplam: {0:N2}₺", araToplam);
            lblIndirimTutari.Text = string.Format("İndirim (%{0:0}): -{1:N2}₺", siparis.IndirimOrani, indirim);
            lblOdemeTutari.Text = string.Format("{0:N2}₺", netTutar);
        }

        private void NotDuygusunuGuncelle()
        {
            string not = txtSiparisNotu.Text.Trim();
            if (string.IsNullOrEmpty(not))
            {
                lblNotDuygu.Text = "ML.NET Not Analizi: —";
                lblNotDuygu.Appearance.ForeColor = Color.Gray;
                return;
            }

            DuyguAnaliziSonucu sonuc = _aiServisi.NotDuyguAnaliziYap(not);
            lblNotDuygu.Text = string.Format("ML.NET: {0} (%{1:0})", sonuc.Etiket, sonuc.GuvenSkoru * 100f);
            if (sonuc.Etiket == "Olumlu")
                lblNotDuygu.Appearance.ForeColor = Color.FromArgb(46, 139, 87);
            else if (sonuc.Etiket.StartsWith("Dikkat"))
                lblNotDuygu.Appearance.ForeColor = Color.FromArgb(217, 83, 79);
            else
                lblNotDuygu.Appearance.ForeColor = Color.FromArgb(2, 117, 216);
        }

        private void BlSiparisDetaylar_ListChanged(object sender, ListChangedEventArgs e)
        {
            TutarlariGuncelle();
            gvSiparisDetaylar.RefreshData();
        }

        private void cboKategori_SelectedIndexChanged(object sender, EventArgs e)
        {
            UrunleriFiltrele();
        }

        private void nudIndirim_EditValueChanged(object sender, EventArgs e)
        {
            siparis.IndirimOrani = nudIndirim.Value;
            TutarlariGuncelle();
        }

        private void txtSiparisNotu_EditValueChanged(object sender, EventArgs e)
        {
            siparis.Not = txtSiparisNotu.Text.Trim();
            NotDuygusunuGuncelle();
        }

        private void btnSiparisDetayEkle_Click(object sender, EventArgs e)
        {
            if (!(cboUrunler.SelectedItem is Urun secili))
            {
                XtraMessageBox.Show("Lütfen menüden bir ürün seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int adet = Convert.ToInt32(nudUrunAdet.Value);
                siparis.UrunEkle(secili, adet);
                blSiparisDetaylar.ResetBindings();
                TutarlariGuncelle();
                nudUrunAdet.Value = 1;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAiOner_Click(object sender, EventArgs e)
        {
            btnAiOner.Enabled = false;
            btnAiOner.Text = "AI Öneri Hazırlıyor...";
            try
            {
                string oneri = await _aiServisi.UrunOnerisiGetirAsync(siparis, db);
                XtraMessageBox.Show(oneri, "AI Akıllı Ürün Önerisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Öneri üretilemedi: " + ex.Message, "AI Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnAiOner.Text = "AI ÜRÜN ÖNER";
                btnAiOner.Enabled = true;
            }
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            siparis.Not = txtSiparisNotu.Text.Trim();
            Close();
        }

        private void btnSiparisIptal_Click(object sender, EventArgs e)
        {
            if (siparis.BosMu)
            {
                Close();
                return;
            }

            DialogResult dr = XtraMessageBox.Show(
                "Bu siparişi iptal etmek istediğinize emin misiniz?",
                "Sipariş İptal Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2
            );

            if (dr == DialogResult.Yes)
            {
                siparis.Not = txtSiparisNotu.Text.Trim();
                db.MasayiKapat(siparis.MasaNo, SiparisDurum.Iptal);
                Close();
            }
        }

        private void btnOdemeAl_Click(object sender, EventArgs e)
        {
            if (siparis.BosMu)
            {
                XtraMessageBox.Show("Ödeme alabilmek için siparişe en az bir ürün eklemelisiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IOdemeYontemi yontem = cboOdemeYontemi.SelectedItem as IOdemeYontemi ?? new NakitOdeme();
            decimal netTutar = siparis.TutarHesapla();
            string odemeOzeti = yontem.OdemeOzetiOlustur(netTutar);

            DialogResult dr = XtraMessageBox.Show(
                odemeOzeti + "\n\nÖdeme tahsil edildiyse sipariş kapatılacaktır. Onaylıyor musunuz?",
                "Ödeme Onayı (" + yontem.Ad + ")",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2
            );

            if (dr == DialogResult.Yes)
            {
                siparis.Not = txtSiparisNotu.Text.Trim();
                db.MasayiKapat(siparis.MasaNo, SiparisDurum.Odendi, yontem);
                Close();
            }
        }

        private void btnMasaTasi_Click(object sender, EventArgs e)
        {
            if (cboMasaNolar.SelectedItem == null)
                return;

            int hedefMasaNo = (int)cboMasaNolar.SelectedItem;
            int kaynakMasaNo = siparis.MasaNo;

            if (hedefMasaNo == kaynakMasaNo)
                return;

            siparis.MasaNo = hedefMasaNo;
            Text = "Masa " + siparis.MasaNo + " - Sipariş Ekranı";
            lblMasaNo.Text = string.Format("MASA\n{0:00}", siparis.MasaNo);

            MasaTasindi?.Invoke(kaynakMasaNo, hedefMasaNo);
            MasaNolariYukle();
        }

        private void btnYazdir_Click(object sender, EventArgs e)
        {
            try
            {
                IOdemeYontemi yontem = cboOdemeYontemi.SelectedItem as IOdemeYontemi ?? new NakitOdeme();

                using (System.IO.StreamWriter file = new System.IO.StreamWriter(@"yazdir.txt", false, Encoding.UTF8))
                {
                    file.WriteLine("========= ADİSYON FİŞİ =========");
                    file.WriteLine("Tarih       : " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    file.WriteLine("Masa No     : " + siparis.MasaNo);
                    file.WriteLine("Ödeme Türü  : " + yontem.Ad);
                    if (!string.IsNullOrWhiteSpace(siparis.Not))
                        file.WriteLine("Sipariş Notu: " + siparis.Not);
                    file.WriteLine("--------------------------------");
                    file.WriteLine(string.Format("{0,-16} {1,4} {2,10}", "Ürün", "Adet", "Tutar"));
                    file.WriteLine("--------------------------------");

                    foreach (var detay in siparis.siparisDetaylar)
                    {
                        file.WriteLine(string.Format("{0,-16} {1,4} {2,10}", detay.UrunAd, detay.Adet, detay.TutarTL));
                    }

                    file.WriteLine("--------------------------------");
                    file.WriteLine(string.Format("Ara Toplam  : {0:N2}₺", siparis.AraToplam()));
                    if (siparis.IndirimOrani > 0)
                        file.WriteLine(string.Format("İndirim (%{0:0}): -{1:N2}₺", siparis.IndirimOrani, siparis.IndirimTutari()));
                    file.WriteLine("GENEL TOPLAM: " + siparis.ToplamTutarTL);
                    file.WriteLine("================================");
                    file.WriteLine("Afiyet Olsun!");
                }

                var pi = new ProcessStartInfo("yazdir.txt")
                {
                    UseShellExecute = true,
                    Verb = "print"
                };
                Process.Start(pi);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Adisyon dosyası (yazdir.txt) oluşturuldu, ancak yazıcıya gönderilemedi: " + ex.Message, "Yazdırma Bilgisi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            int[] seciliSatirlar = gvSiparisDetaylar.GetSelectedRows();
            if (seciliSatirlar.Length > 0)
            {
                List<SiparisDetay> silinecekler = new List<SiparisDetay>();
                foreach (int rowHandle in seciliSatirlar)
                {
                    if (gvSiparisDetaylar.GetRow(rowHandle) is SiparisDetay sd)
                    {
                        silinecekler.Add(sd);
                    }
                }

                foreach (var sd in silinecekler)
                {
                    siparis.UrunCikar(sd);
                }
                blSiparisDetaylar.ResetBindings();
                TutarlariGuncelle();
            }
        }
    }
}
