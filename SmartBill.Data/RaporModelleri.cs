using System;

namespace SmartBill.Data
{
    public class UrunSatisRaporu
    {
        public string UrunAd { get; set; }
        public int ToplamAdet { get; set; }
        public decimal ToplamTutar { get; set; }
    }

    public class OdemeDagilimRaporu
    {
        public string OdemeTipi { get; set; }
        public int SiparisSayisi { get; set; }
        public decimal ToplamTutar { get; set; }
        public decimal KomisyonTutari { get; set; }
    }

    public class GunlukCiroRaporu
    {
        public DateTime Tarih { get; set; }
        public string TarihEtiketi => Tarih.ToString("dd.MM");
        public int SiparisSayisi { get; set; }
        public decimal ToplamCiro { get; set; }
    }
}
