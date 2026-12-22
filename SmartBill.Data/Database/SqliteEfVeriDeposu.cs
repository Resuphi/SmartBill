using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace SmartBill.Data.Database
{
    /// <summary>
    /// Entity Framework Core + SQLite ile çalışan IVeriDeposu uygulaması.
    /// 6 ilişkili tabloda (Kategoriler, Urunler, Siparisler, SiparisDetaylari, GunSonuKayitlari, Ayarlar) tam CRUD sağlar.
    /// </summary>
    public class SqliteEfVeriDeposu : IVeriDeposu
    {
        public string VeritabaniYolu { get; }

        public SqliteEfVeriDeposu(string veritabaniYolu = "smartbill.db")
        {
            if (string.IsNullOrWhiteSpace(veritabaniYolu))
                throw new ArgumentException("Veritabanı yolu boş olamaz.", nameof(veritabaniYolu));

            VeritabaniYolu = veritabaniYolu;
            using (var ctx = new SmartBillDbContext(VeritabaniYolu))
            {
                ctx.Database.EnsureCreated();
                SemaGuncelle(ctx);
            }
        }

        /// <summary>
        /// Önceden oluşturulmuş bir smartbill.db dosyası varsa yeni tabloları/sütunları veri kaybetmeden ekler.
        /// </summary>
        private void SemaGuncelle(SmartBillDbContext ctx)
        {
            ctx.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"Ayarlar\" (\"Anahtar\" TEXT NOT NULL CONSTRAINT \"PK_Ayarlar\" PRIMARY KEY, \"Deger\" TEXT NOT NULL);");

            ctx.Database.ExecuteSqlRaw(
                "CREATE TABLE IF NOT EXISTS \"GunSonuKayitlari\" (" +
                "\"Id\" INTEGER NOT NULL CONSTRAINT \"PK_GunSonuKayitlari\" PRIMARY KEY AUTOINCREMENT, " +
                "\"IsGunuTarihi\" TEXT NOT NULL, " +
                "\"AcilisZamani\" TEXT NOT NULL, " +
                "\"KapanisZamani\" TEXT NOT NULL, " +
                "\"OdenenSiparisSayisi\" INTEGER NOT NULL, " +
                "\"IptalSiparisSayisi\" INTEGER NOT NULL, " +
                "\"ToplamCiro\" TEXT NOT NULL, " +
                "\"ToplamKomisyon\" TEXT NOT NULL, " +
                "\"NetCiro\" TEXT NOT NULL, " +
                "\"NakitCiro\" TEXT NOT NULL, " +
                "\"KrediKartiCiro\" TEXT NOT NULL, " +
                "\"YemekKartiCiro\" TEXT NOT NULL, " +
                "\"Not\" TEXT NULL);");

            var mevcutSutunlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var conn = ctx.Database.GetDbConnection();
            bool kapat = conn.State != ConnectionState.Open;
            if (kapat)
                conn.Open();
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "PRAGMA table_info('Siparisler');";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            mevcutSutunlar.Add(reader.GetString(1));
                        }
                    }
                }
            }
            finally
            {
                if (kapat)
                    conn.Close();
            }

            if (!mevcutSutunlar.Contains("IsGunuTarihi"))
            {
                ctx.Database.ExecuteSqlRaw("ALTER TABLE \"Siparisler\" ADD COLUMN \"IsGunuTarihi\" TEXT NOT NULL DEFAULT '2026-01-01 00:00:00';");
            }
            if (!mevcutSutunlar.Contains("GunSonuId"))
            {
                ctx.Database.ExecuteSqlRaw("ALTER TABLE \"Siparisler\" ADD COLUMN \"GunSonuId\" INTEGER NULL;");
            }
        }

        private void AyarYaz(SmartBillDbContext ctx, string anahtar, string deger)
        {
            var mevcut = ctx.Ayarlar.FirstOrDefault(a => a.Anahtar == anahtar);
            if (mevcut == null)
                ctx.Ayarlar.Add(new AyarEntity { Anahtar = anahtar, Deger = deger });
            else
                mevcut.Deger = deger;
        }

        public KafeVeri Yukle()
        {
            var veri = new KafeVeri();

            using (var ctx = new SmartBillDbContext(VeritabaniYolu))
            {
                ctx.Database.EnsureCreated();
                SemaGuncelle(ctx);

                var masaAyar = ctx.Ayarlar.FirstOrDefault(a => a.Anahtar == "MasaSayisi");
                if (masaAyar != null && int.TryParse(masaAyar.Deger, out int kayitliMasaSayisi) && kayitliMasaSayisi >= 1 && kayitliMasaSayisi <= 200)
                {
                    veri.MasaSayisi = kayitliMasaSayisi;
                }

                var gunAyar = ctx.Ayarlar.FirstOrDefault(a => a.Anahtar == "AktifIsGunu");
                if (gunAyar != null && DateTime.TryParseExact(gunAyar.Deger, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime kayitliGun))
                {
                    veri.AktifIsGunu = kayitliGun.Date;
                }

                foreach (var ge in ctx.GunSonuKayitlari.OrderBy(g => g.Id).ToList())
                {
                    veri.GunSonuKayitlari.Add(new GunSonuKaydi
                    {
                        Id = ge.Id,
                        IsGunuTarihi = ge.IsGunuTarihi,
                        AcilisZamani = ge.AcilisZamani,
                        KapanisZamani = ge.KapanisZamani,
                        OdenenSiparisSayisi = ge.OdenenSiparisSayisi,
                        IptalSiparisSayisi = ge.IptalSiparisSayisi,
                        ToplamCiro = ge.ToplamCiro,
                        ToplamKomisyon = ge.ToplamKomisyon,
                        NetCiro = ge.NetCiro,
                        NakitCiro = ge.NakitCiro,
                        KrediKartiCiro = ge.KrediKartiCiro,
                        YemekKartiCiro = ge.YemekKartiCiro,
                        Not = ge.Not ?? string.Empty
                    });
                }

                var urunKayitlari = ctx.Urunler
                    .Include(u => u.Kategori)
                    .OrderBy(u => u.Id)
                    .ToList();

                foreach (var ue in urunKayitlari)
                {
                    UrunKategori kat = ue.Kategori != null
                        ? (UrunKategori)ue.Kategori.Kod
                        : UrunKategori.Atistirmalik;

                    Urun domainUrun = (string.Equals(ue.UrunTuru, "Icecek", StringComparison.OrdinalIgnoreCase) || UrunKategoriYardimcisi.IcecekMi(kat))
                        ? (Urun)new Icecek(ue.UrunAd, ue.BirimFiyat, kat)
                        : new Yiyecek(ue.UrunAd, ue.BirimFiyat, kat, ue.HazirlamaSuresiDk ?? 15);

                    domainUrun.Id = ue.Id;
                    veri.Urunler.Add(domainUrun);
                }

                var siparisKayitlari = ctx.Siparisler
                    .Include(s => s.Detaylar)
                    .OrderBy(s => s.Id)
                    .ToList();

                foreach (var se in siparisKayitlari)
                {
                    var sip = new Siparis
                    {
                        Id = se.Id,
                        MasaNo = se.MasaNo,
                        AcilisZamani = se.AcilisZamani,
                        KapanisZamani = se.KapanisZamani,
                        IsGunuTarihi = se.IsGunuTarihi == default ? se.AcilisZamani.Date : se.IsGunuTarihi.Date,
                        GunSonuId = se.GunSonuId,
                        Durum = (SiparisDurum)se.Durum,
                        IndirimOrani = se.IndirimOrani,
                        Not = se.Not ?? string.Empty,
                        OdemeTipi = se.OdemeTipi ?? "-",
                        OdemeOzeti = se.OdemeOzeti ?? string.Empty,
                        OdenenTutar = se.OdenenTutar,
                        KomisyonTutari = se.KomisyonTutari
                    };

                    foreach (var de in se.Detaylar.OrderBy(d => d.Id))
                    {
                        sip.siparisDetaylar.Add(new SiparisDetay
                        {
                            Id = de.Id,
                            UrunId = de.UrunId,
                            UrunAd = de.UrunAd,
                            KategoriAd = de.KategoriAd ?? "-",
                            BirimFiyat = de.BirimFiyat,
                            Adet = de.Adet
                        });
                    }

                    if (sip.Durum == SiparisDurum.Aktif)
                        veri.AktifSiparisler.Add(sip);
                    else
                        veri.GecmisSiparisler.Add(sip);
                }
            }

            return veri;
        }

        public void Kaydet(KafeVeri veri)
        {
            if (veri == null)
                throw new ArgumentNullException(nameof(veri));

            using (var ctx = new SmartBillDbContext(VeritabaniYolu))
            using (var tx = ctx.Database.BeginTransaction())
            {
                SemaGuncelle(ctx);
                ctx.Database.ExecuteSqlRaw("PRAGMA foreign_keys = ON;");

                // 0) Ayarlar (MasaSayisi & AktifIsGunu)
                AyarYaz(ctx, "MasaSayisi", veri.MasaSayisi.ToString());
                AyarYaz(ctx, "AktifIsGunu", veri.AktifIsGunu.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));

                // 1) GunSonuKayitlari senkronizasyonu (yeni Z-Raporu geçici negatif Id -> gerçek SQLite Id)
                var mevcutGunSonulari = ctx.GunSonuKayitlari.ToDictionary(g => g.Id);
                var geciciGunIdEslesme = new Dictionary<int, int>();
                var eklenenGunSonulari = new List<Tuple<GunSonuKaydi, GunSonuEntity, int>>();

                foreach (GunSonuKaydi g in veri.GunSonuKayitlari)
                {
                    if (g.Id > 0 && mevcutGunSonulari.TryGetValue(g.Id, out GunSonuEntity mevcutG))
                    {
                        mevcutG.Not = g.Not ?? string.Empty;
                    }
                    else
                    {
                        int eskiId = g.Id;
                        var yeniG = new GunSonuEntity
                        {
                            IsGunuTarihi = g.IsGunuTarihi.Date,
                            AcilisZamani = g.AcilisZamani,
                            KapanisZamani = g.KapanisZamani,
                            OdenenSiparisSayisi = g.OdenenSiparisSayisi,
                            IptalSiparisSayisi = g.IptalSiparisSayisi,
                            ToplamCiro = g.ToplamCiro,
                            ToplamKomisyon = g.ToplamKomisyon,
                            NetCiro = g.NetCiro,
                            NakitCiro = g.NakitCiro,
                            KrediKartiCiro = g.KrediKartiCiro,
                            YemekKartiCiro = g.YemekKartiCiro,
                            Not = g.Not ?? string.Empty
                        };
                        ctx.GunSonuKayitlari.Add(yeniG);
                        eklenenGunSonulari.Add(Tuple.Create(g, yeniG, eskiId));
                    }
                }

                ctx.SaveChanges();

                foreach (var item in eklenenGunSonulari)
                {
                    int gercekId = item.Item2.Id;
                    item.Item1.Id = gercekId;
                    if (item.Item3 < 0)
                        geciciGunIdEslesme[item.Item3] = gercekId;
                }

                // Geçici negatif GunSonuId referanslarını gerçek FK Id'lerine güncelle
                if (geciciGunIdEslesme.Count > 0)
                {
                    foreach (var s in veri.GecmisSiparisler)
                    {
                        if (s.GunSonuId.HasValue && geciciGunIdEslesme.TryGetValue(s.GunSonuId.Value, out int yeniFkId))
                        {
                            s.GunSonuId = yeniFkId;
                        }
                    }
                }

                var kategoriMap = ctx.Kategoriler.ToDictionary(k => k.Kod, k => k.Id);

                // 2) Urunler tablosu senkronizasyonu
                var mevcutUrunler = ctx.Urunler.ToDictionary(u => u.Id);
                var gelenUrunIdler = new HashSet<int>(veri.Urunler.Where(x => x.Id > 0).Select(x => x.Id));
                var eklenenUrunEslesme = new List<Tuple<Urun, UrunEntity>>();

                bool urunSilindi = false;
                foreach (var kvp in mevcutUrunler)
                {
                    if (!gelenUrunIdler.Contains(kvp.Key))
                    {
                        ctx.Urunler.Remove(kvp.Value);
                        urunSilindi = true;
                    }
                }
                if (urunSilindi)
                {
                    ctx.SaveChanges();
                }

                foreach (Urun u in veri.Urunler)
                {
                    int katId = kategoriMap.TryGetValue((int)u.Kategori, out int kId) ? kId : kategoriMap.Values.First();
                    string tur = u is Icecek ? "Icecek" : "Yiyecek";
                    int? sure = u is Yiyecek y ? (int?)y.HazirlamaSuresiDk : null;

                    if (u.Id > 0 && mevcutUrunler.TryGetValue(u.Id, out UrunEntity mevcut))
                    {
                        mevcut.UrunAd = u.UrunAd;
                        mevcut.BirimFiyat = u.BirimFiyat;
                        mevcut.KategoriId = katId;
                        mevcut.UrunTuru = tur;
                        mevcut.HazirlamaSuresiDk = sure;
                    }
                    else
                    {
                        var yeniEntity = new UrunEntity
                        {
                            UrunAd = u.UrunAd,
                            BirimFiyat = u.BirimFiyat,
                            KategoriId = katId,
                            UrunTuru = tur,
                            HazirlamaSuresiDk = sure
                        };
                        ctx.Urunler.Add(yeniEntity);
                        eklenenUrunEslesme.Add(Tuple.Create(u, yeniEntity));
                    }
                }

                ctx.SaveChanges();

                foreach (var pair in eklenenUrunEslesme)
                {
                    pair.Item1.Id = pair.Item2.Id;
                }

                var urunAdToId = ctx.Urunler.ToDictionary(u => u.UrunAd, u => u.Id, StringComparer.OrdinalIgnoreCase);

                // 3) Siparisler ve SiparisDetaylari senkronizasyonu
                var tumSiparisler = veri.AktifSiparisler.Concat(veri.GecmisSiparisler).ToList();
                var mevcutSiparisler = ctx.Siparisler.Include(s => s.Detaylar).ToDictionary(s => s.Id);
                var korunanSiparisIdler = new HashSet<int>();
                var eklenenSiparisEslesme = new List<Tuple<Siparis, SiparisEntity>>();

                foreach (Siparis sip in tumSiparisler)
                {
                    SiparisEntity entity;
                    if (sip.Id > 0 && mevcutSiparisler.TryGetValue(sip.Id, out entity))
                    {
                        korunanSiparisIdler.Add(entity.Id);
                        ctx.SiparisDetaylari.RemoveRange(entity.Detaylar);
                        entity.Detaylar.Clear();
                    }
                    else
                    {
                        entity = new SiparisEntity();
                        ctx.Siparisler.Add(entity);
                        eklenenSiparisEslesme.Add(Tuple.Create(sip, entity));
                    }

                    entity.MasaNo = sip.MasaNo;
                    entity.AcilisZamani = sip.AcilisZamani ?? DateTime.Now;
                    entity.KapanisZamani = sip.KapanisZamani;
                    entity.IsGunuTarihi = sip.IsGunuTarihi == default ? veri.AktifIsGunu.Date : sip.IsGunuTarihi.Date;
                    entity.GunSonuId = sip.GunSonuId.HasValue && sip.GunSonuId.Value > 0 ? sip.GunSonuId : null;
                    entity.Durum = (int)sip.Durum;
                    entity.IndirimOrani = sip.IndirimOrani;
                    entity.Not = sip.Not ?? string.Empty;
                    entity.OdemeTipi = sip.OdemeTipi ?? "-";
                    entity.OdemeOzeti = sip.OdemeOzeti ?? string.Empty;
                    entity.OdenenTutar = sip.OdenenTutar;
                    entity.KomisyonTutari = sip.KomisyonTutari;

                    foreach (SiparisDetay d in sip.siparisDetaylar)
                    {
                        int? bagliUrunId = d.UrunId;
                        if (bagliUrunId.HasValue && !ctx.Urunler.Any(x => x.Id == bagliUrunId.Value))
                            bagliUrunId = null;
                        if (!bagliUrunId.HasValue && urunAdToId.TryGetValue(d.UrunAd, out int bulunanId))
                            bagliUrunId = bulunanId;

                        entity.Detaylar.Add(new SiparisDetayEntity
                        {
                            UrunId = bagliUrunId,
                            UrunAd = d.UrunAd,
                            KategoriAd = d.KategoriAd ?? "-",
                            BirimFiyat = d.BirimFiyat,
                            Adet = d.Adet
                        });
                    }
                }

                foreach (var kvp in mevcutSiparisler)
                {
                    if (!korunanSiparisIdler.Contains(kvp.Key))
                    {
                        ctx.Siparisler.Remove(kvp.Value);
                    }
                }

                ctx.SaveChanges();

                foreach (var pair in eklenenSiparisEslesme)
                {
                    pair.Item1.Id = pair.Item2.Id;
                }

                tx.Commit();
            }
        }

        public string VeritabaniOzetGetir()
        {
            using (var ctx = new SmartBillDbContext(VeritabaniYolu))
            {
                int urun = ctx.Urunler.Count();
                int sip = ctx.Siparisler.Count();
                int gun = ctx.GunSonuKayitlari.Count();
                return string.Format("SQLite (EF Core) • Ürün({0}) Sipariş({1}) GünSonu({2})", urun, sip, gun);
            }
        }
    }
}
