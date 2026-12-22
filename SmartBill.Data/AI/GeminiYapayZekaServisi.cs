using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace SmartBill.Data.AI
{
    /// <summary>
    /// Google Gemini REST API'yi HttpClient ile çağıran bulut yapay zeka servisi.
    /// </summary>
    public class GeminiYapayZekaServisi : IYapayZekaServisi
    {
        private static readonly HttpClient _http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };
        private readonly AiAyarlari _ayarlar;
        private readonly MlNetYapayZekaServisi _mlNet;

        public GeminiYapayZekaServisi(AiAyarlari ayarlar, MlNetYapayZekaServisi mlNet)
        {
            _ayarlar = ayarlar ?? new AiAyarlari();
            _mlNet = mlNet ?? new MlNetYapayZekaServisi();
        }

        public string ServisAdi => "Google Gemini API (" + (_ayarlar.GeminiModel ?? "gemini-2.5-flash") + ")";
        public bool BulutAktifMi => _ayarlar.ApiAnahtariVarMi;

        public DuyguAnaliziSonucu NotDuyguAnaliziYap(string metin)
        {
            return _mlNet.NotDuyguAnaliziYap(metin);
        }

        public Task<string> SoruSorAsync(string kullaniciSorusu, KafeVeri veri)
        {
            string baglam = IsletmeBaglamiOlustur(veri);
            string prompt = "Sen bir kafe ve restoran adisyon sistemi yapay zeka asistanısın. " +
                            "Aşağıdaki güncel işletme verilerine dayanarak Türkçe, net, kısa ve faydalı yanıt ver.\n\n" +
                            baglam + "\n\nKullanıcı Sorusu: " + kullaniciSorusu;
            return GeminiCagirAsync(prompt);
        }

        public Task<string> UrunOnerisiGetirAsync(Siparis aktifSiparis, KafeVeri veri)
        {
            string menu = string.Join(", ", veri.Urunler.Select(u => string.Format("{0} ({1}, {2:N2}₺)", u.UrunAd, u.KategoriAd, u.BirimFiyat)));
            string siparisOzet = aktifSiparis == null || aktifSiparis.BosMu
                ? "Masada henüz ürün yok."
                : string.Join(", ", aktifSiparis.siparisDetaylar.Select(d => string.Format("{0} x{1}", d.UrunAd, d.Adet)));

            string prompt = "Sen bir restoran garson asistanısın. Sadece aşağıdaki menüden seçim yaparak bu masaya 3 tamamlayıcı ürün öner ve her biri için 1 kısa neden yaz (Türkçe).\n" +
                            "Menü: " + menu + "\n" +
                            "Mevcut Masa Siparişi: " + siparisOzet + "\n" +
                            (string.IsNullOrWhiteSpace(aktifSiparis?.Not) ? "" : "Sipariş Notu: " + aktifSiparis.Not);

            return GeminiCagirAsync(prompt);
        }

        public Task<string> GunSonuAnaliziUretAsync(KafeVeri veri)
        {
            string baglam = IsletmeBaglamiOlustur(veri);
            string prompt = "Aşağıdaki restoran gün sonu verilerini analiz et. Türkçe olarak 4-5 maddede:\n" +
                            "1) Ciro ve ödeme dağılımı değerlendirmesi,\n" +
                            "2) En çok satanlar ve satılmayan ürünler için kampanya önerisi,\n" +
                            "3) Operasyonel iyileştirme tavsiyesi sun.\n\n" + baglam;
            return GeminiCagirAsync(prompt);
        }

        private string IsletmeBaglamiOlustur(KafeVeri veri)
        {
            var sb = new StringBuilder();
            sb.AppendLine("--- GÜNCEL İŞLETME VERİLERİ ---");
            sb.AppendLine(string.Format("Aktif İş Günü: {0:dd.MM.yyyy} | Bugünün Cirosu: {1:N2}₺ ({2} ödenen, {3} iptal)",
                veri.AktifIsGunu, veri.BugununCirosu(), veri.BugununOdenenSayisi(), veri.BugununIptalSayisi()));
            sb.AppendLine(string.Format("Son 30 Gün Cirosu: {0:N2}₺ | Kapanan Gün (Z-Raporu) Sayısı: {1}",
                veri.Son30GunCirosu(), veri.GunSonuKayitlari.Count));
            sb.AppendLine(string.Format("Tüm Zamanlar Ciro: {0:N2}₺ | Komisyon: {1:N2}₺ | Net: {2:N2}₺",
                veri.ToplamCiro(), veri.ToplamKomisyon(), veri.ToplamCiro() - veri.ToplamKomisyon()));
            sb.AppendLine(string.Format("Ödenen Sipariş: {0} | İptal: {1} | Aktif Masa: {2} | Ortalama Adisyon: {3:N2}₺",
                veri.OdenenSiparisSayisi(), veri.IptalSiparisSayisi(), veri.AktifSiparisler.Count, veri.OrtalamaAdisyonTutari()));

            var urunler = string.Join(", ", veri.Urunler.Select(u => string.Format("{0} ({1}, {2:N2}₺)", u.UrunAd, u.KategoriAd, u.BirimFiyat)));
            sb.AppendLine("Menü: " + urunler);

            var topUrunler = veri.EnCokSatilanUrunler().Take(5)
                .Select(u => string.Format("{0}: {1} adet ({2:N2}₺)", u.UrunAd, u.ToplamAdet, u.ToplamTutar));
            sb.AppendLine("En Çok Satanlar: " + (topUrunler.Any() ? string.Join("; ", topUrunler) : "Henüz satış yok"));

            var odemeler = veri.OdemeYontemiDagilimi()
                .Select(o => string.Format("{0}: {1} sipariş ({2:N2}₺)", o.OdemeTipi, o.SiparisSayisi, o.ToplamTutar));
            sb.AppendLine("Ödeme Dağılımı: " + (odemeler.Any() ? string.Join("; ", odemeler) : "Henüz ödeme yok"));

            var notlar = veri.GecmisSiparisler.Concat(veri.AktifSiparisler)
                .Where(s => !string.IsNullOrWhiteSpace(s.Not))
                .Take(5)
                .Select(s => string.Format("Masa {0}: {1}", s.MasaNo, s.Not));
            if (notlar.Any())
                sb.AppendLine("Son Sipariş Notları: " + string.Join(" | ", notlar));

            return sb.ToString();
        }

        private async Task<string> GeminiCagirAsync(string prompt)
        {
            string apiKey = _ayarlar.EtkinApiAnahtariGetir();
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Gemini API anahtarı tanımlı değil.");

            string[] modeller = new[]
            {
                string.IsNullOrWhiteSpace(_ayarlar.GeminiModel) ? "gemini-2.5-flash" : _ayarlar.GeminiModel,
                "gemini-2.0-flash"
            }.Distinct().ToArray();

            Exception sonHata = null;
            foreach (string model in modeller)
            {
                try
                {
                    string url = string.Format(
                        "https://generativelanguage.googleapis.com/v1beta/models/{0}:generateContent?key={1}",
                        model, Uri.EscapeDataString(apiKey));

                    var payload = new
                    {
                        contents = new[]
                        {
                            new
                            {
                                parts = new[] { new { text = prompt } }
                            }
                        }
                    };

                    string jsonBody = JsonConvert.SerializeObject(payload);
                    using (var content = new StringContent(jsonBody, Encoding.UTF8, "application/json"))
                    using (var response = await _http.PostAsync(url, content).ConfigureAwait(false))
                    {
                        string respBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                        if (!response.IsSuccessStatusCode)
                        {
                            throw new HttpRequestException("Gemini HTTP " + (int)response.StatusCode + ": " + respBody);
                        }

                        JObject obj = JObject.Parse(respBody);
                        string metin = obj["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                        if (!string.IsNullOrWhiteSpace(metin))
                            return "[Google Gemini AI • " + model + "]\r\n" + metin.Trim();
                    }
                }
                catch (Exception ex)
                {
                    sonHata = ex;
                }
            }

            throw sonHata ?? new InvalidOperationException("Gemini API yanıt döndürmedi.");
        }
    }
}
