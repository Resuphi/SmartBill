namespace SmartBill.Data
{
    /// <summary>
    /// Menü ürünlerini temsil eden temel somut sınıf ve alt türleri (Inheritance + Polymorphism).
    /// </summary>
    public class Urun : MenuElemani
    {
        public Urun()
        {
        }

        public Urun(string urunAd, decimal birimFiyat, UrunKategori kategori = UrunKategori.Atistirmalik)
        {
            UrunAd = urunAd;
            BirimFiyat = birimFiyat;
            Kategori = kategori;
        }

        public override string TurBilgisi => "Genel Ürün";

        public override string OzetGetir()
        {
            return string.Format("[{0}] {1} - {2:N2}₺", KategoriAd, UrunAd, BirimFiyat);
        }

        public override string ToString()
        {
            return string.Format("{0} ({1}) - {2:N2}₺", UrunAd, KategoriAd, BirimFiyat);
        }

        /// <summary>
        /// Kategoriye göre uygun alt sınıfı (Icecek veya Yiyecek) üreten fabrika metodu.
        /// </summary>
        public static Urun Olustur(string urunAd, decimal birimFiyat, UrunKategori kategori)
        {
            if (UrunKategoriYardimcisi.IcecekMi(kategori))
                return new Icecek(urunAd, birimFiyat, kategori);

            return new Yiyecek(urunAd, birimFiyat, kategori);
        }
    }

    public class Yiyecek : Urun
    {
        private int _hazirlamaSuresiDk = 15;

        public Yiyecek()
        {
            Kategori = UrunKategori.AnaYemek;
        }

        public Yiyecek(string urunAd, decimal birimFiyat, UrunKategori kategori, int hazirlamaSuresiDk = 15)
            : base(urunAd, birimFiyat, kategori)
        {
            HazirlamaSuresiDk = hazirlamaSuresiDk;
        }

        public int HazirlamaSuresiDk
        {
            get => _hazirlamaSuresiDk;
            set => _hazirlamaSuresiDk = value < 0 ? 0 : value;
        }

        public override string TurBilgisi => string.Format("Yiyecek (~{0} dk)", HazirlamaSuresiDk);

        public override string OzetGetir()
        {
            return string.Format("[Yiyecek / {0}] {1} - {2:N2}₺ (~{3} dk)", KategoriAd, UrunAd, BirimFiyat, HazirlamaSuresiDk);
        }
    }

    public class Icecek : Urun
    {
        public Icecek()
        {
            Kategori = UrunKategori.SicakIcecek;
        }

        public Icecek(string urunAd, decimal birimFiyat, UrunKategori kategori)
            : base(urunAd, birimFiyat, kategori)
        {
        }

        public bool SogukMu => Kategori == UrunKategori.SogukIcecek;

        public override string TurBilgisi => SogukMu ? "Soğuk İçecek" : "Sıcak İçecek";

        public override string OzetGetir()
        {
            return string.Format("[{0}] {1} - {2:N2}₺", TurBilgisi, UrunAd, BirimFiyat);
        }
    }
}
