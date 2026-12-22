using System;
using System.Collections.Generic;

namespace SmartBill.Data
{
    public enum UrunKategori
    {
        SicakIcecek = 0,
        SogukIcecek = 1,
        AnaYemek = 2,
        FastFood = 3,
        Tatli = 4,
        Atistirmalik = 5
    }

    public static class UrunKategoriYardimcisi
    {
        public static string AdGetir(UrunKategori kategori)
        {
            switch (kategori)
            {
                case UrunKategori.SicakIcecek: return "Sıcak İçecek";
                case UrunKategori.SogukIcecek: return "Soğuk İçecek";
                case UrunKategori.AnaYemek: return "Ana Yemek";
                case UrunKategori.FastFood: return "Fast Food";
                case UrunKategori.Tatli: return "Tatlı";
                case UrunKategori.Atistirmalik: return "Atıştırmalık";
                default: return kategori.ToString();
            }
        }

        public static bool IcecekMi(UrunKategori kategori)
        {
            return kategori == UrunKategori.SicakIcecek || kategori == UrunKategori.SogukIcecek;
        }

        public static List<KategoriSecenek> TumKategoriler()
        {
            var liste = new List<KategoriSecenek>();
            foreach (UrunKategori kat in Enum.GetValues(typeof(UrunKategori)))
            {
                liste.Add(new KategoriSecenek(kat, AdGetir(kat)));
            }
            return liste;
        }
    }

    public class KategoriSecenek
    {
        public UrunKategori? Deger { get; }
        public string Ad { get; }

        public KategoriSecenek(UrunKategori? deger, string ad)
        {
            Deger = deger;
            Ad = ad;
        }

        public override string ToString() => Ad;
    }
}
