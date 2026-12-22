using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartBill.Data
{
    public class Siparis : IHesaplanabilir
    {
        private int _masaNo = 1;
        private decimal _indirimOrani;

        public int Id { get; set; }

        public Siparis()
        {
            siparisDetaylar = new List<SiparisDetay>();
            AcilisZamani = DateTime.Now;
            IsGunuTarihi = DateTime.Today;
            OdemeTipi = "-";
            OdemeOzeti = string.Empty;
            Not = string.Empty;
        }

        public Siparis(int masaNo) : this()
        {
            MasaNo = masaNo;
        }

        public Siparis(int masaNo, DateTime isGunuTarihi) : this(masaNo)
        {
            IsGunuTarihi = isGunuTarihi.Date;
        }

        public int MasaNo
        {
            get => _masaNo;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Masa numarası 1 veya daha büyük olmalıdır.");
                _masaNo = value;
            }
        }

        public DateTime? AcilisZamani { get; set; }

        public DateTime? KapanisZamani { get; set; }

        public DateTime IsGunuTarihi { get; set; } = DateTime.Today;

        public int? GunSonuId { get; set; }

        public SiparisDurum Durum { get; set; }

        public decimal IndirimOrani
        {
            get => _indirimOrani;
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentOutOfRangeException(nameof(value), "İndirim oranı 0 ile 100 arasında olmalıdır.");
                _indirimOrani = value;
            }
        }

        public string Not { get; set; }

        public string OdemeTipi { get; set; }

        public string OdemeOzeti { get; set; }

        public decimal OdenenTutar { get; set; }

        public decimal KomisyonTutari { get; set; }

        public List<SiparisDetay> siparisDetaylar { get; set; }

        public bool BosMu => siparisDetaylar == null || siparisDetaylar.Count == 0;

        public int ToplamUrunAdedi => siparisDetaylar?.Sum(x => x.Adet) ?? 0;

        public decimal AraToplam()
        {
            return siparisDetaylar.Sum(x => x.TutarHesapla());
        }

        public decimal IndirimTutari()
        {
            return Math.Round(AraToplam() * (IndirimOrani / 100m), 2);
        }

        public decimal TutarHesapla()
        {
            return Math.Max(0m, AraToplam() - IndirimTutari());
        }

        public decimal ToplamTutar() => TutarHesapla();

        public string ToplamTutarTL => string.Format("{0:N2}₺", TutarHesapla());

        /// <summary>
        /// Siparişe ürün ekler; aynı ürün ve birim fiyat zaten varsa satır birleştirerek adedi artırır.
        /// </summary>
        public void UrunEkle(Urun urun, int adet)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun));
            if (adet <= 0)
                throw new ArgumentOutOfRangeException(nameof(adet), "Adet en az 1 olmalıdır.");

            SiparisDetay mevcut = siparisDetaylar.FirstOrDefault(x =>
                string.Equals(x.UrunAd, urun.UrunAd, StringComparison.OrdinalIgnoreCase) &&
                x.BirimFiyat == urun.BirimFiyat);

            if (mevcut != null)
            {
                mevcut.Adet += adet;
            }
            else
            {
                siparisDetaylar.Add(new SiparisDetay
                {
                    UrunId = urun.Id > 0 ? (int?)urun.Id : null,
                    UrunAd = urun.UrunAd,
                    KategoriAd = urun.KategoriAd,
                    BirimFiyat = urun.BirimFiyat,
                    Adet = adet
                });
            }
        }

        public bool UrunCikar(SiparisDetay detay)
        {
            if (detay == null)
                return false;
            return siparisDetaylar.Remove(detay);
        }
    }
}
