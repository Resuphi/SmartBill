using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartBill.Data.Database
{
    [Table("Kategoriler")]
    public class KategoriEntity
    {
        [Key]
        public int Id { get; set; }

        public int Kod { get; set; }

        [Required]
        [MaxLength(60)]
        public string Ad { get; set; }

        [MaxLength(200)]
        public string Aciklama { get; set; }

        public ICollection<UrunEntity> Urunler { get; set; } = new List<UrunEntity>();
    }

    [Table("Urunler")]
    public class UrunEntity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string UrunAd { get; set; }

        public decimal BirimFiyat { get; set; }

        public int KategoriId { get; set; }

        [ForeignKey(nameof(KategoriId))]
        public KategoriEntity Kategori { get; set; }

        [Required]
        [MaxLength(30)]
        public string UrunTuru { get; set; }

        public int? HazirlamaSuresiDk { get; set; }

        public ICollection<SiparisDetayEntity> SiparisDetaylari { get; set; } = new List<SiparisDetayEntity>();
    }

    [Table("Siparisler")]
    public class SiparisEntity
    {
        [Key]
        public int Id { get; set; }

        public int MasaNo { get; set; }

        public DateTime AcilisZamani { get; set; }

        public DateTime? KapanisZamani { get; set; }

        public DateTime IsGunuTarihi { get; set; }

        public int? GunSonuId { get; set; }

        [ForeignKey(nameof(GunSonuId))]
        public GunSonuEntity GunSonu { get; set; }

        public int Durum { get; set; }

        public decimal IndirimOrani { get; set; }

        [MaxLength(300)]
        public string Not { get; set; }

        [MaxLength(40)]
        public string OdemeTipi { get; set; }

        [MaxLength(250)]
        public string OdemeOzeti { get; set; }

        public decimal OdenenTutar { get; set; }

        public decimal KomisyonTutari { get; set; }

        public ICollection<SiparisDetayEntity> Detaylar { get; set; } = new List<SiparisDetayEntity>();
    }

    [Table("SiparisDetaylari")]
    public class SiparisDetayEntity
    {
        [Key]
        public int Id { get; set; }

        public int SiparisId { get; set; }

        [ForeignKey(nameof(SiparisId))]
        public SiparisEntity Siparis { get; set; }

        public int? UrunId { get; set; }

        [ForeignKey(nameof(UrunId))]
        public UrunEntity Urun { get; set; }

        [Required]
        [MaxLength(100)]
        public string UrunAd { get; set; }

        [MaxLength(60)]
        public string KategoriAd { get; set; }

        public decimal BirimFiyat { get; set; }

        public int Adet { get; set; }
    }

    [Table("GunSonuKayitlari")]
    public class GunSonuEntity
    {
        [Key]
        public int Id { get; set; }

        public DateTime IsGunuTarihi { get; set; }

        public DateTime AcilisZamani { get; set; }

        public DateTime KapanisZamani { get; set; }

        public int OdenenSiparisSayisi { get; set; }

        public int IptalSiparisSayisi { get; set; }

        public decimal ToplamCiro { get; set; }

        public decimal ToplamKomisyon { get; set; }

        public decimal NetCiro { get; set; }

        public decimal NakitCiro { get; set; }

        public decimal KrediKartiCiro { get; set; }

        public decimal YemekKartiCiro { get; set; }

        [MaxLength(300)]
        public string Not { get; set; }

        public ICollection<SiparisEntity> Siparisler { get; set; } = new List<SiparisEntity>();
    }

    [Table("Ayarlar")]
    public class AyarEntity
    {
        [Key]
        [MaxLength(60)]
        public string Anahtar { get; set; }

        [Required]
        [MaxLength(200)]
        public string Deger { get; set; }
    }
}
