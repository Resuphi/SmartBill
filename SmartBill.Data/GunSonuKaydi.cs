using System;

namespace SmartBill.Data
{
    /// <summary>
    /// Kapatılan bir işletme gününün Z-Raporu (Gün Sonu) kaydını temsil eder.
    /// </summary>
    public class GunSonuKaydi
    {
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

        public string Not { get; set; } = string.Empty;
    }
}
