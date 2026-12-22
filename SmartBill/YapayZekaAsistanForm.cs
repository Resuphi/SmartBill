using DevExpress.XtraEditors;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SmartBill.Data;
using SmartBill.Data.AI;

namespace SmartBill
{
    public partial class YapayZekaAsistanForm : XtraForm
    {
        private readonly KafeVeri _db;
        private readonly IYapayZekaServisi _aiServisi;

        public YapayZekaAsistanForm(KafeVeri db, IYapayZekaServisi aiServisi)
        {
            _db = db;
            _aiServisi = aiServisi ?? new HibritYapayZekaServisi();
            InitializeComponent();
            StilUygula();
            MotorDurumunuGuncelle();

            SohbeteEkle("Sistem",
                "Yapay Zeka Adisyon Asistanına hoş geldiniz!\r\n" +
                "• Google Gemini API anahtarınızı üstteki 'Gemini API Anahtarı Ayarla' butonundan güvenli şekilde girebilirsiniz (yerel appsettings.local.json dosyasında saklanır, GitHub'a yüklenmez).\r\n" +
                "• Anahtar girmeseniz bile Microsoft ML.NET yerel yapay zeka motoru anında ve çevrimdışı çalışır.");
        }

        private void StilUygula()
        {
            UiStil.ButonStilAyarla(btnApiAyarla, "svgimages/icon builder/security_key.svg", UiStil.Mor, 18);
            UiStil.ButonStilAyarla(btnGonder, "svgimages/icon builder/actions_send.svg", UiStil.Yesil, 18);
            UiStil.ButonStilAyarla(btnDuyguAnaliz, "svgimages/icon builder/actions_checkcircled.svg", UiStil.Mavi, 18);
            UiStil.ButonStilAyarla(btnGunSonu, "svgimages/icon builder/business_barchart.svg", null, 16);
            UiStil.ButonStilAyarla(btnKampanya, "svgimages/icon builder/shopping_percent.svg", null, 16);
            UiStil.ButonStilAyarla(btnEnKarli, "svgimages/icon builder/shopping_favorites.svg", null, 16);
            UiStil.ButonStilAyarla(btnNotTarama, "svgimages/icon builder/actions_comment.svg", null, 16);
        }

        private void MotorDurumunuGuncelle()
        {
            lblMotorDurum.Text = "Aktif Motor: " + _aiServisi.ServisAdi;
            if (_aiServisi.BulutAktifMi)
            {
                lblMotorDurum.Appearance.ForeColor = Color.FromArgb(46, 139, 87);
            }
            else
            {
                lblMotorDurum.Appearance.ForeColor = Color.FromArgb(2, 117, 216);
            }
        }

        private void SohbeteEkle(string gonderen, string mesaj)
        {
            if (txtSohbet.Text.Length > 0)
                txtSohbet.Text += "\r\n\r\n";

            txtSohbet.Text += string.Format("[{0:HH:mm}] {1}:\r\n{2}", DateTime.Now, gonderen, mesaj);
            txtSohbet.SelectionStart = txtSohbet.Text.Length;
            txtSohbet.ScrollToCaret();
        }

        private async Task SorguCalistirAsync(string baslik, Func<Task<string>> islem)
        {
            ButonlariAyarla(false);
            SohbeteEkle("Siz", baslik);
            try
            {
                string yanit = await islem();
                SohbeteEkle("AI Asistan", yanit);
            }
            catch (Exception ex)
            {
                SohbeteEkle("Hata", "Yanıt üretilemedi: " + ex.Message);
            }
            finally
            {
                ButonlariAyarla(true);
            }
        }

        private void ButonlariAyarla(bool aktif)
        {
            btnGonder.Enabled = aktif;
            btnGunSonu.Enabled = aktif;
            btnKampanya.Enabled = aktif;
            btnEnKarli.Enabled = aktif;
            btnNotTarama.Enabled = aktif;
            btnGonder.Text = aktif ? "Gönder" : "Düşünüyor...";
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            string soru = txtSoru.Text.Trim();
            if (string.IsNullOrEmpty(soru))
                return;

            txtSoru.Text = string.Empty;
            await SorguCalistirAsync(soru, () => _aiServisi.SoruSorAsync(soru, _db));
        }

        private void txtSoru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnGonder_Click(sender, EventArgs.Empty);
            }
        }

        private async void btnGunSonu_Click(object sender, EventArgs e)
        {
            await SorguCalistirAsync("Gün sonu analizi ve işletme özeti çıkar.", () => _aiServisi.GunSonuAnaliziUretAsync(_db));
        }

        private async void btnKampanya_Click(object sender, EventArgs e)
        {
            await SorguCalistirAsync("Menü ve satış verilerime göre kampanya önerisi ver.", () => _aiServisi.SoruSorAsync("Menü ve satış verilerime göre kampanya önerisi ver.", _db));
        }

        private async void btnEnKarli_Click(object sender, EventArgs e)
        {
            await SorguCalistirAsync("En çok satan ve en çok ciro getiren ürünler hangileri?", () => _aiServisi.SoruSorAsync("En çok satan ve en çok ciro getiren ürünler hangileri?", _db));
        }

        private async void btnNotTarama_Click(object sender, EventArgs e)
        {
            await SorguCalistirAsync("Sipariş notlarının duygu analizini yap.", () => _aiServisi.SoruSorAsync("Sipariş notlarının duygu analizini yap.", _db));
        }

        private void btnDuyguAnaliz_Click(object sender, EventArgs e)
        {
            string metin = txtDuyguGirdi.Text.Trim();
            if (string.IsNullOrEmpty(metin))
            {
                XtraMessageBox.Show("Lütfen analiz edilecek bir müşteri yorumu veya sipariş notu giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DuyguAnaliziSonucu sonuc = _aiServisi.NotDuyguAnaliziYap(metin);
            lblDuyguSonuc.Text = string.Format("Sonuç: {0} (Güven: %{1:0.0})\r\n{2}",
                sonuc.Etiket, sonuc.GuvenSkoru * 100f, sonuc.Aciklama);

            if (sonuc.Etiket == "Olumlu")
                lblDuyguSonuc.Appearance.ForeColor = Color.FromArgb(46, 139, 87);
            else if (sonuc.Etiket.StartsWith("Dikkat"))
                lblDuyguSonuc.Appearance.ForeColor = Color.FromArgb(217, 83, 79);
            else
                lblDuyguSonuc.Appearance.ForeColor = Color.FromArgb(2, 117, 216);
        }

        private void btnApiAyarla_Click(object sender, EventArgs e)
        {
            HibritYapayZekaServisi hibrit = _aiServisi as HibritYapayZekaServisi;
            if (hibrit == null)
                return;

            string mevcut = hibrit.Ayarlar.GeminiApiKey;
            string yeniAnahtar = XtraInputBox.Show(
                "Google AI Studio (aistudio.google.com) üzerinden aldığınız ücretsiz Gemini API anahtarını girin.\r\n" +
                "Not: Anahtar yalnızca yerel 'appsettings.local.json' dosyasına kaydedilir (.gitignore ile GitHub'a yüklenmez).\r\n" +
                "Sadece ML.NET yerel mod için boş bırakıp Tamam'a basın.",
                "Gemini API Anahtarı Ayarları",
                mevcut);

            if (yeniAnahtar == null)
                return;

            hibrit.Ayarlar.GeminiApiKey = yeniAnahtar.Trim();
            hibrit.Ayarlar.Kaydet();
            MotorDurumunuGuncelle();

            XtraMessageBox.Show(
                hibrit.BulutAktifMi
                    ? "Google Gemini API anahtarı kaydedildi ve aktif edildi!"
                    : "API anahtarı temizlendi. ML.NET yerel yapay zeka modu aktif.",
                "AI Ayarları",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
