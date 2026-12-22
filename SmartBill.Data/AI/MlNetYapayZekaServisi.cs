using Microsoft.ML;
using Microsoft.ML.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartBill.Data.AI
{
    /// <summary>
    /// Microsoft ML.NET ile tamamen yerel (çevrimdışı) çalışan yapay zeka servisi.
    /// 1) SdcaLogisticRegression ile Türkçe sipariş notu / müşteri geri bildirimi duygu analizi
    /// 2) Birliktelik (Market Basket) + kategori tamamlayıcılığı tabanlı akıllı ürün önerisi
    /// 3) Veri tabanlı doğal dil sorgu yanıtı ve gün sonu analizi
    /// </summary>
    public class MlNetYapayZekaServisi : IYapayZekaServisi
    {
        private readonly object _lock = new object();
        private MLContext _mlContext;
        private ITransformer _duyguModeli;

        public string ServisAdi => "ML.NET Yerel Yapay Zeka";
        public bool BulutAktifMi => false;

        private class NotEgitimVerisi
        {
            public string Metin { get; set; }
            public bool Label { get; set; }
        }

        private class NotTahminSonucu
        {
            [ColumnName("PredictedLabel")]
            public bool OlumluMu { get; set; }
            public float Probability { get; set; }
            public float Score { get; set; }
        }

        private void ModeliHazirla()
        {
            if (_duyguModeli != null)
                return;

            lock (_lock)
            {
                if (_duyguModeli != null)
                    return;

                _mlContext = new MLContext(seed: 42);

                var egitimVerisi = new List<NotEgitimVerisi>
                {
                    // Olumlu / Memnuniyet ifadeleri (Label = true)
                    new NotEgitimVerisi { Metin = "yemekler harika çok lezzetli teşekkürler", Label = true },
                    new NotEgitimVerisi { Metin = "çok beğendik ellerinize sağlık harika servis", Label = true },
                    new NotEgitimVerisi { Metin = "mükemmel tat hızlı servis güler yüzlü personel", Label = true },
                    new NotEgitimVerisi { Metin = "çay çok taze kahve nefis olmuş teşekkür ederiz", Label = true },
                    new NotEgitimVerisi { Metin = "süper lezzetli sıcak ve taze geldi çok memnunuz", Label = true },
                    new NotEgitimVerisi { Metin = "müşteri çok memnun kaldı ikram çay gönderelim", Label = true },
                    new NotEgitimVerisi { Metin = "en iyi köfte burada yine geleceğiz harika", Label = true },
                    new NotEgitimVerisi { Metin = "tatlı enfes kıvamında çok güzel olmuş", Label = true },
                    new NotEgitimVerisi { Metin = "hızlı servis temiz mekan teşekkürler elinize sağlık", Label = true },
                    new NotEgitimVerisi { Metin = "müşteri çok beğendi bahşiş bıraktı mutlu", Label = true },
                    new NotEgitimVerisi { Metin = "az şekerli olsun teşekkür ederim elinize sağlık", Label = true },
                    new NotEgitimVerisi { Metin = "güzel sıcak taze servis harika", Label = true },
                    new NotEgitimVerisi { Metin = "lezzet şahane porsiyon doyurucu memnun kaldık", Label = true },
                    new NotEgitimVerisi { Metin = "çok kaliteli ürün her şey mükemmeldi", Label = true },
                    new NotEgitimVerisi { Metin = "künefe sıcak çıtır çok iyiydi teşekkürler", Label = true },
                    new NotEgitimVerisi { Metin = "servis harika memnuniyet üst düzey", Label = true },
                    new NotEgitimVerisi { Metin = "tost çıtır lezzetli çok beğendim", Label = true },
                    new NotEgitimVerisi { Metin = "kahve köpüklü enfes olmuş süper", Label = true },

                    // Olumsuz / Şikayet / Acil dikkat ifadeleri (Label = false)
                    new NotEgitimVerisi { Metin = "çok geç geldi yemek buz gibi soğuk", Label = false },
                    new NotEgitimVerisi { Metin = "yanık geldi tadı kötü beğenmedik", Label = false },
                    new NotEgitimVerisi { Metin = "servis çok yavaş uzun süredir bekliyoruz acele", Label = false },
                    new NotEgitimVerisi { Metin = "yanlış sipariş getirdiniz eksik ürün var", Label = false },
                    new NotEgitimVerisi { Metin = "tuzlu ve kuru olmuş hiç beğenmedim", Label = false },
                    new NotEgitimVerisi { Metin = "müşteri şikayetçi soğuk gelmesin acil hazırlansın", Label = false },
                    new NotEgitimVerisi { Metin = "berbat hizmet masa kirli çok bekledik", Label = false },
                    new NotEgitimVerisi { Metin = "hesap hatalı fiyat pahalı memnun değilim", Label = false },
                    new NotEgitimVerisi { Metin = "sipariş iptal edilecek çok gecikti sinirli müşteri", Label = false },
                    new NotEgitimVerisi { Metin = "bayat ekmek soğuk çay hiç iyi değil", Label = false },
                    new NotEgitimVerisi { Metin = "acil yetişmesi lazım müşteri acele ediyor geç kalmasın", Label = false },
                    new NotEgitimVerisi { Metin = "köfte çiğ kalmış tekrar pişsin sorun var", Label = false },
                    new NotEgitimVerisi { Metin = "çok kötü deneyim bir daha gelmem rezalet", Label = false },
                    new NotEgitimVerisi { Metin = "eksik servis geldi çatal bıçak yok şikayet", Label = false },
                    new NotEgitimVerisi { Metin = "alerji var kesinlikle fıstık koymayın dikkat", Label = false },
                    new NotEgitimVerisi { Metin = "yağlı ve ağır olmuş mideme dokundu kötü", Label = false },
                    new NotEgitimVerisi { Metin = "garson ilgisiz sipariş unutuldu gecikme", Label = false },
                    new NotEgitimVerisi { Metin = "soğuk servis tatsız hayal kırıklığı", Label = false }
                };

                IDataView dataView = _mlContext.Data.LoadFromEnumerable(egitimVerisi);

                var pipeline = _mlContext.Transforms.Text
                    .FeaturizeText("Features", nameof(NotEgitimVerisi.Metin))
                    .Append(_mlContext.BinaryClassification.Trainers.SdcaLogisticRegression(
                        labelColumnName: nameof(NotEgitimVerisi.Label),
                        featureColumnName: "Features"));

                _duyguModeli = pipeline.Fit(dataView);
            }
        }

        public DuyguAnaliziSonucu NotDuyguAnaliziYap(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return new DuyguAnaliziSonucu
                {
                    Metin = string.Empty,
                    OlumluMu = true,
                    Etiket = "Nötr",
                    GuvenSkoru = 0.5f,
                    Aciklama = "Analiz edilecek not girilmedi."
                };
            }

            ModeliHazirla();

            var engine = _mlContext.Model.CreatePredictionEngine<NotEgitimVerisi, NotTahminSonucu>(_duyguModeli);
            var tahmin = engine.Predict(new NotEgitimVerisi { Metin = metin.ToLowerInvariant() });

            float olumluOlasilik = tahmin.Probability;
            string etiket;
            string aciklama;
            float guven;

            if (olumluOlasilik >= 0.62f)
            {
                etiket = "Olumlu";
                guven = olumluOlasilik;
                aciklama = "ML.NET sınıflandırması: Memnuniyet / olumlu geri bildirim tespit edildi.";
            }
            else if (olumluOlasilik <= 0.42f)
            {
                etiket = "Dikkat / Öncelikli";
                guven = 1f - olumluOlasilik;
                aciklama = "ML.NET sınıflandırması: Şikayet, hassasiyet veya aciliyet içeriyor — mutfak/servis dikkat etmeli.";
            }
            else
            {
                etiket = "Nötr / Standart Not";
                guven = Math.Max(olumluOlasilik, 1f - olumluOlasilik);
                aciklama = "ML.NET sınıflandırması: Standart sipariş tercihi / nötr not.";
            }

            return new DuyguAnaliziSonucu
            {
                Metin = metin,
                OlumluMu = olumluOlasilik >= 0.5f,
                Etiket = etiket,
                GuvenSkoru = guven,
                Aciklama = aciklama
            };
        }

        public Task<string> UrunOnerisiGetirAsync(Siparis aktifSiparis, KafeVeri veri)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[ML.NET Yerel Öneri Motoru]");

            if (veri == null || veri.Urunler.Count == 0)
            {
                sb.AppendLine("Menüde ürün bulunmadığı için öneri üretilemedi.");
                return Task.FromResult(sb.ToString());
            }

            var mevcutAdlar = new HashSet<string>(
                aktifSiparis?.siparisDetaylar.Select(d => d.UrunAd) ?? Enumerable.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

            // 1) Geçmiş siparişlerden birliktelik (Market Basket Co-occurrence) skoru
            var birliktelikSkoru = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var gecmis in veri.GecmisSiparisler.Where(s => s.Durum == SiparisDurum.Odendi))
            {
                bool ortakVar = gecmis.siparisDetaylar.Any(d => mevcutAdlar.Contains(d.UrunAd));
                if (!ortakVar && mevcutAdlar.Count > 0)
                    continue;

                foreach (var detay in gecmis.siparisDetaylar)
                {
                    if (mevcutAdlar.Contains(detay.UrunAd))
                        continue;

                    if (!birliktelikSkoru.ContainsKey(detay.UrunAd))
                        birliktelikSkoru[detay.UrunAd] = 0;
                    birliktelikSkoru[detay.UrunAd] += detay.Adet;
                }
            }

            // 2) Kategori tamamlayıcılığı skoru
            var mevcutKategoriler = new HashSet<UrunKategori>(
                veri.Urunler.Where(u => mevcutAdlar.Contains(u.UrunAd)).Select(u => u.Kategori));

            bool yemekVar = mevcutKategoriler.Contains(UrunKategori.AnaYemek) || mevcutKategoriler.Contains(UrunKategori.FastFood);
            bool icecekVar = mevcutKategoriler.Contains(UrunKategori.SicakIcecek) || mevcutKategoriler.Contains(UrunKategori.SogukIcecek);
            bool tatliVar = mevcutKategoriler.Contains(UrunKategori.Tatli);

            var adaylar = veri.Urunler
                .Where(u => !mevcutAdlar.Contains(u.UrunAd))
                .Select(u =>
                {
                    int skor = birliktelikSkoru.TryGetValue(u.UrunAd, out int bSkor) ? bSkor * 10 : 0;
                    string sebep = bSkor > 0 ? "Geçmişte birlikte sık tercih edildi" : "Menü tamamlayıcısı";

                    if (yemekVar && !icecekVar && UrunKategoriYardimcisi.IcecekMi(u.Kategori))
                    {
                        skor += 25;
                        sebep = "Yemek yanına içecek tamamlayıcısı";
                    }
                    else if ((yemekVar || icecekVar) && !tatliVar && u.Kategori == UrunKategori.Tatli)
                    {
                        skor += 18;
                        sebep = "Yemek sonrası tatlı önerisi";
                    }
                    else if (!yemekVar && (u.Kategori == UrunKategori.AnaYemek || u.Kategori == UrunKategori.FastFood))
                    {
                        skor += 15;
                        sebep = "Ana öğün / popüler yemek önerisi";
                    }
                    else if (yemekVar && u.Kategori == UrunKategori.Atistirmalik)
                    {
                        skor += 12;
                        sebep = "Paylaşımlık yan ürün";
                    }

                    return new { Urun = u, Skor = skor, Sebep = sebep };
                })
                .OrderByDescending(x => x.Skor)
                .ThenBy(x => x.Urun.BirimFiyat)
                .Take(3)
                .ToList();

            if (adaylar.Count == 0)
            {
                sb.AppendLine("Bu masada menüdeki tüm ürünler zaten sipariş edilmiş görünüyor!");
            }
            else
            {
                sb.AppendLine(string.Format("Masa {0} için önerilen tamamlayıcı ürünler:", aktifSiparis?.MasaNo ?? 0));
                int sira = 1;
                foreach (var a in adaylar)
                {
                    sb.AppendLine(string.Format("{0}. {1} ({2:N2}₺) — {3}", sira++, a.Urun.UrunAd, a.Urun.BirimFiyat, a.Sebep));
                }
            }

            if (aktifSiparis != null && !string.IsNullOrWhiteSpace(aktifSiparis.Not))
            {
                var duygu = NotDuyguAnaliziYap(aktifSiparis.Not);
                sb.AppendLine();
                sb.AppendLine(string.Format("Sipariş Notu ML.NET Analizi: {0} (%{1:0})", duygu.Etiket, duygu.GuvenSkoru * 100f));
            }

            return Task.FromResult(sb.ToString());
        }

        public Task<string> GunSonuAnaliziUretAsync(KafeVeri veri)
        {
            var sb = new StringBuilder();
            sb.AppendLine("[ML.NET Yerel Gün Sonu Analizi]");
            sb.AppendLine("----------------------------------------");

            decimal bugunCiro = veri.BugununCirosu();
            decimal son30Ciro = veri.Son30GunCirosu();
            decimal ciro = veri.ToplamCiro();
            decimal komisyon = veri.ToplamKomisyon();
            int odenen = veri.OdenenSiparisSayisi();
            int iptal = veri.IptalSiparisSayisi();
            decimal ort = veri.OrtalamaAdisyonTutari();

            sb.AppendLine(string.Format("• Aktif İş Günü ({0:dd.MM.yyyy}) Cirosu: {1:N2}₺ ({2} ödenen, {3} iptal)",
                veri.AktifIsGunu, bugunCiro, veri.BugununOdenenSayisi(), veri.BugununIptalSayisi()));
            sb.AppendLine(string.Format("• Son 30 Gün Cirosu: {0:N2}₺  |  Kapanan Gün Sayısı: {1}",
                son30Ciro, veri.GunSonuKayitlari.Count));
            sb.AppendLine(string.Format("• Tüm Zamanlar Ciro: {0:N2}₺ (Komisyon sonrası net: {1:N2}₺)", ciro, ciro - komisyon));
            sb.AppendLine(string.Format("• Tamamlanan Sipariş: {0}  |  İptal: {1}  |  Aktif Masa: {2}", odenen, iptal, veri.AktifSiparisler.Count));
            sb.AppendLine(string.Format("• Ortalama Adisyon Tutarı: {0:N2}₺", ort));

            var enCok = veri.EnCokSatilanUrunler().Take(3).ToList();
            if (enCok.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("En Çok Satan Ürünler:");
                foreach (var u in enCok)
                    sb.AppendLine(string.Format("  - {0}: {1} adet ({2:N2}₺)", u.UrunAd, u.ToplamAdet, u.ToplamTutar));
            }

            // Satılmayan menü ürünleri (kampanya önerisi)
            var satilanAdlar = new HashSet<string>(veri.EnCokSatilanUrunler().Select(x => x.UrunAd), StringComparer.OrdinalIgnoreCase);
            var hicSatilmayan = veri.Urunler.Where(u => !satilanAdlar.Contains(u.UrunAd)).Take(3).ToList();
            if (hicSatilmayan.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Kampanya / Öne Çıkarma Önerisi (Henüz satılmayanlar):");
                foreach (var u in hicSatilmayan)
                    sb.AppendLine(string.Format("  - {0} ({1:N2}₺) için %10-15 menü indirimi değerlendirilebilir.", u.UrunAd, u.BirimFiyat));
            }

            // Notların ML.NET duygu analizi
            var notluSiparisler = veri.GecmisSiparisler
                .Concat(veri.AktifSiparisler)
                .Where(s => !string.IsNullOrWhiteSpace(s.Not))
                .ToList();

            if (notluSiparisler.Count > 0)
            {
                int dikkatSayisi = 0;
                int olumluSayisi = 0;
                foreach (var s in notluSiparisler)
                {
                    var d = NotDuyguAnaliziYap(s.Not);
                    if (d.Etiket.StartsWith("Dikkat")) dikkatSayisi++;
                    else if (d.Etiket == "Olumlu") olumluSayisi++;
                }
                sb.AppendLine();
                sb.AppendLine(string.Format("ML.NET Sipariş Notu Taraması ({0} not): {1} olumlu, {2} dikkat/öncelik gerektiren not.",
                    notluSiparisler.Count, olumluSayisi, dikkatSayisi));
            }

            return Task.FromResult(sb.ToString());
        }

        public Task<string> SoruSorAsync(string kullaniciSorusu, KafeVeri veri)
        {
            if (string.IsNullOrWhiteSpace(kullaniciSorusu))
                return Task.FromResult("Lütfen bir soru yazınız.");

            string q = kullaniciSorusu.ToLowerInvariant();

            if (q.Contains("gün sonu") || q.Contains("özet") || q.Contains("rapor") || q.Contains("ciro"))
                return GunSonuAnaliziUretAsync(veri);

            if (q.Contains("duygu") || q.Contains("not"))
            {
                var notlar = veri.GecmisSiparisler.Concat(veri.AktifSiparisler)
                    .Where(s => !string.IsNullOrWhiteSpace(s.Not)).ToList();

                if (notlar.Count == 0)
                    return Task.FromResult("[ML.NET] Şu an analiz edilecek sipariş notu bulunmuyor. Sipariş ekranından not ekleyebilir veya sağdaki ML.NET test kutusunu kullanabilirsiniz.");

                var sb = new StringBuilder();
                sb.AppendLine("[ML.NET Sipariş Notları Duygu Analizi]");
                foreach (var s in notlar.Take(10))
                {
                    var r = NotDuyguAnaliziYap(s.Not);
                    sb.AppendLine(string.Format("• Masa {0}: \"{1}\" -> {2} (%{3:0})", s.MasaNo, s.Not, r.Etiket, r.GuvenSkoru * 100f));
                }
                return Task.FromResult(sb.ToString());
            }

            if (q.Contains("kampanya") || q.Contains("öneri") || q.Contains("menü"))
            {
                var sb = new StringBuilder();
                sb.AppendLine("[ML.NET Menü & Kampanya Önerileri]");
                var satilanlar = veri.EnCokSatilanUrunler();
                var enCok = satilanlar.FirstOrDefault();
                if (enCok != null)
                {
                    var icecek = veri.Urunler.FirstOrDefault(u => UrunKategoriYardimcisi.IcecekMi(u.Kategori));
                    sb.AppendLine(string.Format("1. En popüler ürününüz '{0}' ({1} adet satıldı).", enCok.UrunAd, enCok.ToplamAdet));
                    if (icecek != null)
                        sb.AppendLine(string.Format("2. '{0} + {1}' şeklinde ikili menü kampanyası ortalama adisyonu artırabilir.", enCok.UrunAd, icecek.UrunAd));
                }
                else
                {
                    sb.AppendLine("Henüz tamamlanan satış verisi yok. Başlangıç için Ana Yemek + Soğuk İçecek ikili menüsünde %10 indirim önerebilirsiniz.");
                }
                sb.AppendLine(string.Format("3. Menüde toplam {0} ürün bulunuyor (ortalama fiyat: {1:N2}₺).",
                    veri.Urunler.Count, veri.Urunler.Count > 0 ? veri.Urunler.Average(u => u.BirimFiyat) : 0m));
                return Task.FromResult(sb.ToString());
            }

            if (q.Contains("en çok") || q.Contains("karlı") || q.Contains("kârlı") || q.Contains("sat"))
            {
                var liste = veri.EnCokSatilanUrunler().Take(5).ToList();
                if (liste.Count == 0)
                    return Task.FromResult("[ML.NET] Henüz ödenmiş sipariş kaydı bulunmuyor. Masa açıp ödeme aldıktan sonra en çok satan ürünleri görebilirsiniz.");

                var sb = new StringBuilder();
                sb.AppendLine("[ML.NET Satış Performansı]");
                int i = 1;
                foreach (var u in liste)
                    sb.AppendLine(string.Format("{0}. {1} — {2} adet | {3:N2}₺ ciro", i++, u.UrunAd, u.ToplamAdet, u.ToplamTutar));
                return Task.FromResult(sb.ToString());
            }

            // Genel durum yanıtı
            return GunSonuAnaliziUretAsync(veri);
        }
    }
}
