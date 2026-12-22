using Microsoft.EntityFrameworkCore;

namespace SmartBill.Data.Database
{
    /// <summary>
    /// Entity Framework Core SQLite veritabanı bağlamı.
    /// 4 ilişkili tablo: Kategoriler, Urunler, Siparisler, SiparisDetaylari.
    /// </summary>
    public class SmartBillDbContext : DbContext
    {
        private readonly string _dbYolu;

        public SmartBillDbContext(string dbYolu = "smartbill.db")
        {
            _dbYolu = string.IsNullOrWhiteSpace(dbYolu) ? "smartbill.db" : dbYolu;
        }

        public DbSet<KategoriEntity> Kategoriler { get; set; }
        public DbSet<UrunEntity> Urunler { get; set; }
        public DbSet<SiparisEntity> Siparisler { get; set; }
        public DbSet<SiparisDetayEntity> SiparisDetaylari { get; set; }
        public DbSet<GunSonuEntity> GunSonuKayitlari { get; set; }
        public DbSet<AyarEntity> Ayarlar { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite("Data Source=" + _dbYolu);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<KategoriEntity>(entity =>
            {
                entity.HasIndex(k => k.Kod).IsUnique();
                entity.HasData(
                    new KategoriEntity { Id = 1, Kod = (int)UrunKategori.SicakIcecek, Ad = "Sıcak İçecek", Aciklama = "Çay, kahve ve sıcak içecekler" },
                    new KategoriEntity { Id = 2, Kod = (int)UrunKategori.SogukIcecek, Ad = "Soğuk İçecek", Aciklama = "Ayran, meşrubat ve soğuk içecekler" },
                    new KategoriEntity { Id = 3, Kod = (int)UrunKategori.AnaYemek, Ad = "Ana Yemek", Aciklama = "Izgara ve sıcak ana yemekler" },
                    new KategoriEntity { Id = 4, Kod = (int)UrunKategori.FastFood, Ad = "Fast Food", Aciklama = "Burger, tost ve hızlı yemekler" },
                    new KategoriEntity { Id = 5, Kod = (int)UrunKategori.Tatli, Ad = "Tatlı", Aciklama = "Sütlü ve şerbetli tatlılar" },
                    new KategoriEntity { Id = 6, Kod = (int)UrunKategori.Atistirmalik, Ad = "Atıştırmalık", Aciklama = "Ara sıcak ve atıştırmalıklar" }
                );
            });

            modelBuilder.Entity<UrunEntity>(entity =>
            {
                entity.HasIndex(u => u.UrunAd).IsUnique();
                entity.HasOne(u => u.Kategori)
                      .WithMany(k => k.Urunler)
                      .HasForeignKey(u => u.KategoriId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<SiparisEntity>(entity =>
            {
                entity.HasOne(s => s.GunSonu)
                      .WithMany(g => g.Siparisler)
                      .HasForeignKey(s => s.GunSonuId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<SiparisDetayEntity>(entity =>
            {
                entity.HasOne(d => d.Siparis)
                      .WithMany(s => s.Detaylar)
                      .HasForeignKey(d => d.SiparisId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(d => d.Urun)
                      .WithMany(u => u.SiparisDetaylari)
                      .HasForeignKey(d => d.UrunId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<AyarEntity>().HasData(
                new AyarEntity { Anahtar = "MasaSayisi", Deger = "50" }
            );
        }
    }
}
