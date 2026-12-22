using System;

namespace SmartBill.Data
{
    /// <summary>
    /// Menüdeki tüm ürünler için soyut temel sınıf (Abstraction + Encapsulation).
    /// </summary>
    public abstract class MenuElemani
    {
        private string _urunAd = "İsimsiz Ürün";
        private decimal _birimFiyat;

        public int Id { get; set; }

        public string UrunAd
        {
            get => _urunAd;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ürün adı boş bırakılamaz.", nameof(value));
                _urunAd = value.Trim();
            }
        }

        public decimal BirimFiyat
        {
            get => _birimFiyat;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Birim fiyat negatif olamaz.");
                _birimFiyat = value;
            }
        }

        public UrunKategori Kategori { get; set; } = UrunKategori.Atistirmalik;

        public string KategoriAd => UrunKategoriYardimcisi.AdGetir(Kategori);

        public virtual decimal KdvOrani => 0.10m;

        public decimal KdvTutariHesapla()
        {
            return Math.Round(BirimFiyat - (BirimFiyat / (1m + KdvOrani)), 2);
        }

        public abstract string TurBilgisi { get; }

        public abstract string OzetGetir();
    }
}
