using System;
using System.Collections.Generic;

namespace SmartBill.Data
{
    /// <summary>
    /// Ödeme yöntemleri için ortak arayüz (Interface + Polymorphism).
    /// </summary>
    public interface IOdemeYontemi
    {
        string Ad { get; }
        decimal KomisyonOrani { get; }
        decimal KomisyonTutariHesapla(decimal tutar);
        decimal NetIsletmeTutariHesapla(decimal tutar);
        string OdemeOzetiOlustur(decimal tutar);
    }

    /// <summary>
    /// Tüm ödeme yöntemlerinin ortak davranışlarını barındıran soyut sınıf.
    /// </summary>
    public abstract class OdemeYontemi : IOdemeYontemi
    {
        public abstract string Ad { get; }

        public virtual decimal KomisyonOrani => 0m;

        public virtual decimal KomisyonTutariHesapla(decimal tutar)
        {
            if (tutar < 0)
                throw new ArgumentOutOfRangeException(nameof(tutar), "Tutar negatif olamaz.");
            return Math.Round(tutar * KomisyonOrani, 2);
        }

        public virtual decimal NetIsletmeTutariHesapla(decimal tutar)
        {
            return tutar - KomisyonTutariHesapla(tutar);
        }

        public abstract string OdemeOzetiOlustur(decimal tutar);

        public override string ToString() => Ad;

        public static List<IOdemeYontemi> TumYontemler()
        {
            return new List<IOdemeYontemi>
            {
                new NakitOdeme(),
                new KrediKartiOdeme(),
                new YemekKartiOdeme()
            };
        }
    }

    public class NakitOdeme : OdemeYontemi
    {
        public override string Ad => "Nakit";

        public override decimal KomisyonOrani => 0m;

        public override string OdemeOzetiOlustur(decimal tutar)
        {
            return string.Format("Nakit tahsil edildi: {0:N2}₺ (Komisyon: 0,00₺)", tutar);
        }
    }

    public class KrediKartiOdeme : OdemeYontemi
    {
        public override string Ad => "Kredi Kartı";

        public override decimal KomisyonOrani => 0.02m; // %2 POS kesintisi

        public override string OdemeOzetiOlustur(decimal tutar)
        {
            decimal komisyon = KomisyonTutariHesapla(tutar);
            decimal net = NetIsletmeTutariHesapla(tutar);
            return string.Format("Kredi Kartı: {0:N2}₺ (POS Komisyonu %2: {1:N2}₺, Net: {2:N2}₺)", tutar, komisyon, net);
        }
    }

    public class YemekKartiOdeme : OdemeYontemi
    {
        public override string Ad => "Yemek Kartı";

        public override decimal KomisyonOrani => 0.05m; // %5 yemek kartı kesintisi

        public override string OdemeOzetiOlustur(decimal tutar)
        {
            decimal komisyon = KomisyonTutariHesapla(tutar);
            decimal net = NetIsletmeTutariHesapla(tutar);
            return string.Format("Yemek Kartı: {0:N2}₺ (Komisyon %5: {1:N2}₺, Net: {2:N2}₺)", tutar, komisyon, net);
        }
    }
}
