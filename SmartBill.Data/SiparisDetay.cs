using System;

namespace SmartBill.Data
{
    public class SiparisDetay : IHesaplanabilir
    {
        private string _urunAd = "İsimsiz Ürün";
        private decimal _birimFiyat;
        private int _adet = 1;

        public int Id { get; set; }

        public int? UrunId { get; set; }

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

        public string KategoriAd { get; set; } = "-";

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

        public int Adet
        {
            get => _adet;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Adet 1 veya daha büyük olmalıdır.");
                _adet = value;
            }
        }

        public string TutarTL => string.Format("{0:N2}₺", TutarHesapla());

        public decimal TutarHesapla() => Adet * BirimFiyat;

        public decimal Tutar() => TutarHesapla();
    }
}
