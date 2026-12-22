using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartBill.Data
{
    public class KafeVeri
    {
        private int _masaSayisi = 50;

        public KafeVeri()
        {
            AktifIsGunu = DateTime.Today;
            Urunler = new List<Urun>();
            AktifSiparisler = new List<Siparis>();
            GecmisSiparisler = new List<Siparis>();
            GunSonuKayitlari = new List<GunSonuKaydi>();
        }

        public DateTime AktifIsGunu { get; set; } = DateTime.Today;

        public int MasaSayisi
        {
            get => _masaSayisi;
            set
            {
                if (value < 1 || value > 200)
                    throw new ArgumentOutOfRangeException(nameof(value), "Masa sayısı 1 ile 200 arasında olmalıdır.");
                _masaSayisi = value;
            }
        }

        public List<Urun> Urunler { get; set; }

        public List<Siparis> AktifSiparisler { get; set; }

        public List<Siparis> GecmisSiparisler { get; set; }

        public List<GunSonuKaydi> GunSonuKayitlari { get; set; }

        public bool MasaDoluMu(int masaNo)
        {
            return AktifSiparisler.Any(x => x.MasaNo == masaNo);
        }

        public Siparis SiparisBul(int masaNo)
        {
            return AktifSiparisler.FirstOrDefault(x => x.MasaNo == masaNo);
        }

        public int EnYuksekDoluMasaNo()
        {
            return AktifSiparisler.Count == 0 ? 0 : AktifSiparisler.Max(x => x.MasaNo);
        }

        public void MasaSayisiGuncelle(int yeniMasaSayisi)
        {
            if (yeniMasaSayisi < 1 || yeniMasaSayisi > 200)
                throw new ArgumentOutOfRangeException(nameof(yeniMasaSayisi), "Masa sayısı 1 ile 200 arasında olmalıdır.");

            int enYuksekDolu = EnYuksekDoluMasaNo();
            if (yeniMasaSayisi < enYuksekDolu)
                throw new InvalidOperationException(string.Format(
                    "Masa {0} şu an aktif sipariş içeriyor. Masa sayısını en az {0} yapabilir veya önce o masayı kapatıp/taşıyabilirsiniz.",
                    enYuksekDolu));

            MasaSayisi = yeniMasaSayisi;
        }

        public bool UrunVarMi(string urunAd, Urun haricUrun = null)
        {
            if (string.IsNullOrWhiteSpace(urunAd))
                return false;
            string aranan = urunAd.Trim();
            return Urunler.Any(x =>
                !ReferenceEquals(x, haricUrun) &&
                string.Equals(x.UrunAd, aranan, StringComparison.OrdinalIgnoreCase));
        }

        public Urun UrunEkle(string urunAd, decimal birimFiyat, UrunKategori kategori)
        {
            if (UrunVarMi(urunAd))
                throw new InvalidOperationException("Bu isimde bir ürün menüde zaten kayıtlı.");

            Urun yeni = Urun.Olustur(urunAd, birimFiyat, kategori);
            Urunler.Add(yeni);
            return yeni;
        }

        public Urun UrunGuncelle(Urun mevcut, string yeniAd, decimal yeniFiyat, UrunKategori yeniKategori)
        {
            if (mevcut == null)
                throw new ArgumentNullException(nameof(mevcut));
            if (UrunVarMi(yeniAd, mevcut))
                throw new InvalidOperationException("Bu isimde başka bir ürün menüde zaten kayıtlı.");

            int index = Urunler.IndexOf(mevcut);
            if (index < 0)
                throw new InvalidOperationException("Güncellenecek ürün bulunamadı.");

            // Kategori değiştiyse doğru alt sınıfı (Icecek/Yiyecek) oluştur ve veritabanı Id'sini koru
            Urun guncel = Urun.Olustur(yeniAd, yeniFiyat, yeniKategori);
            guncel.Id = mevcut.Id;
            Urunler[index] = guncel;
            return guncel;
        }

        public void BosSiparisleriTemizle()
        {
            AktifSiparisler.RemoveAll(x => x.Durum == SiparisDurum.Aktif && x.BosMu);
        }

        public void MasayiKapat(int masaNo, SiparisDurum durum, IOdemeYontemi odemeYontemi = null)
        {
            Siparis siparis = SiparisBul(masaNo);
            if (siparis == null)
                return;

            siparis.Durum = durum;
            siparis.KapanisZamani = DateTime.Now;
            siparis.IsGunuTarihi = AktifIsGunu.Date;
            siparis.GunSonuId = null;
            AktifSiparisler.Remove(siparis);
            GecmisSiparisler.Add(siparis);

            if (durum == SiparisDurum.Odendi)
            {
                IOdemeYontemi yontem = odemeYontemi ?? new NakitOdeme();
                decimal tutar = siparis.TutarHesapla();
                siparis.OdenenTutar = tutar;
                siparis.OdemeTipi = yontem.Ad;
                siparis.KomisyonTutari = yontem.KomisyonTutariHesapla(tutar);
                siparis.OdemeOzeti = yontem.OdemeOzetiOlustur(tutar);
            }
            else
            {
                siparis.OdenenTutar = 0m;
                siparis.KomisyonTutari = 0m;
                siparis.OdemeTipi = "İptal";
                siparis.OdemeOzeti = "Sipariş iptal edildi.";
            }
        }

        // --- Günlük / Son 30 Gün & Gün Sonu (Z-Raporu) Metotları ---

        public List<Siparis> BugununSiparisleri()
        {
            return GecmisSiparisler
                .Where(x => !x.GunSonuId.HasValue)
                .ToList();
        }

        public decimal BugununCirosu()
        {
            return BugununSiparisleri()
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .Sum(x => x.OdenenTutar);
        }

        public decimal BugununKomisyonu()
        {
            return BugununSiparisleri()
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .Sum(x => x.KomisyonTutari);
        }

        public int BugununOdenenSayisi()
        {
            return BugununSiparisleri().Count(x => x.Durum == SiparisDurum.Odendi);
        }

        public int BugununIptalSayisi()
        {
            return BugununSiparisleri().Count(x => x.Durum == SiparisDurum.Iptal);
        }

        public decimal Son30GunCirosu()
        {
            DateTime baslangic = AktifIsGunu.Date.AddDays(-29);
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi && x.IsGunuTarihi.Date >= baslangic)
                .Sum(x => x.OdenenTutar);
        }

        public decimal Son30GunKomisyonu()
        {
            DateTime baslangic = AktifIsGunu.Date.AddDays(-29);
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi && x.IsGunuTarihi.Date >= baslangic)
                .Sum(x => x.KomisyonTutari);
        }

        public List<GunlukCiroRaporu> Son30GunGunlukTrend()
        {
            DateTime baslangic = AktifIsGunu.Date.AddDays(-29);
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi && x.IsGunuTarihi.Date >= baslangic)
                .GroupBy(x => x.IsGunuTarihi.Date)
                .Select(g => new GunlukCiroRaporu
                {
                    Tarih = g.Key,
                    SiparisSayisi = g.Count(),
                    ToplamCiro = g.Sum(x => x.OdenenTutar)
                })
                .OrderBy(r => r.Tarih)
                .ToList();
        }

        /// <summary>
        /// Aktif iş gününü kapatarak Z-Raporu (GunSonuKaydi) oluşturur ve yeni iş gününe geçer.
        /// </summary>
        public GunSonuKaydi GunSonuYap(string gunNotu = "")
        {
            BosSiparisleriTemizle();

            if (AktifSiparisler.Count > 0)
            {
                throw new InvalidOperationException(string.Format(
                    "Gün sonu alınabilmesi için önce açık olan {0} masanın hesabını kapatmalı veya iptal etmelisiniz.",
                    AktifSiparisler.Count));
            }

            var bugununSiparisleri = BugununSiparisleri();
            var odenenler = bugununSiparisleri.Where(x => x.Durum == SiparisDurum.Odendi).ToList();
            var iptaller = bugununSiparisleri.Where(x => x.Durum == SiparisDurum.Iptal).ToList();

            decimal ciro = odenenler.Sum(x => x.OdenenTutar);
            decimal komisyon = odenenler.Sum(x => x.KomisyonTutari);

            var kayit = new GunSonuKaydi
            {
                IsGunuTarihi = AktifIsGunu.Date,
                AcilisZamani = bugununSiparisleri.Count > 0 && bugununSiparisleri.Min(x => x.AcilisZamani).HasValue
                    ? bugununSiparisleri.Min(x => x.AcilisZamani).Value
                    : AktifIsGunu.Date,
                KapanisZamani = DateTime.Now,
                OdenenSiparisSayisi = odenenler.Count,
                IptalSiparisSayisi = iptaller.Count,
                ToplamCiro = ciro,
                ToplamKomisyon = komisyon,
                NetCiro = ciro - komisyon,
                NakitCiro = odenenler.Where(x => x.OdemeTipi == "Nakit").Sum(x => x.OdenenTutar),
                KrediKartiCiro = odenenler.Where(x => x.OdemeTipi == "Kredi Kartı").Sum(x => x.OdenenTutar),
                YemekKartiCiro = odenenler.Where(x => x.OdemeTipi == "Yemek Kartı").Sum(x => x.OdenenTutar),
                Not = string.IsNullOrWhiteSpace(gunNotu) ? string.Empty : gunNotu.Trim()
            };

            GunSonuKayitlari.Add(kayit);

            // Geçici negatif Id ile bu günün siparişlerini yeni Z-Raporuna bağla (EF Core kaydederken gerçek Id'ye eşlenir)
            int geciciId = -(GunSonuKayitlari.Count);
            kayit.Id = geciciId;
            foreach (var sip in bugununSiparisleri)
            {
                sip.GunSonuId = geciciId;
            }

            // Yeni iş gününe geç (Bugünün cirosu sıfırlanır, Son 30 gün cirosu korunur)
            AktifIsGunu = AktifIsGunu.Date.AddDays(1);
            return kayit;
        }

        // --- Raporlama & Analiz Metotları ---

        public decimal ToplamCiro()
        {
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .Sum(x => x.OdenenTutar);
        }

        public decimal ToplamKomisyon()
        {
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .Sum(x => x.KomisyonTutari);
        }

        public int OdenenSiparisSayisi()
        {
            return GecmisSiparisler.Count(x => x.Durum == SiparisDurum.Odendi);
        }

        public int IptalSiparisSayisi()
        {
            return GecmisSiparisler.Count(x => x.Durum == SiparisDurum.Iptal);
        }

        public decimal OrtalamaAdisyonTutari()
        {
            int odenenSayisi = OdenenSiparisSayisi();
            return odenenSayisi == 0 ? 0m : Math.Round(ToplamCiro() / odenenSayisi, 2);
        }

        public List<UrunSatisRaporu> EnCokSatilanUrunler()
        {
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .SelectMany(x => x.siparisDetaylar)
                .GroupBy(d => d.UrunAd)
                .Select(g => new UrunSatisRaporu
                {
                    UrunAd = g.Key,
                    ToplamAdet = g.Sum(d => d.Adet),
                    ToplamTutar = g.Sum(d => d.TutarHesapla())
                })
                .OrderByDescending(r => r.ToplamAdet)
                .ThenByDescending(r => r.ToplamTutar)
                .ToList();
        }

        public List<OdemeDagilimRaporu> OdemeYontemiDagilimi()
        {
            return GecmisSiparisler
                .Where(x => x.Durum == SiparisDurum.Odendi)
                .GroupBy(x => string.IsNullOrWhiteSpace(x.OdemeTipi) || x.OdemeTipi == "-" ? "Nakit" : x.OdemeTipi)
                .Select(g => new OdemeDagilimRaporu
                {
                    OdemeTipi = g.Key,
                    SiparisSayisi = g.Count(),
                    ToplamTutar = g.Sum(x => x.OdenenTutar),
                    KomisyonTutari = g.Sum(x => x.KomisyonTutari)
                })
                .OrderByDescending(r => r.ToplamTutar)
                .ToList();
        }
    }
}
