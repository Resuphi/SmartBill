using System.Threading.Tasks;

namespace SmartBill.Data.AI
{
    public class DuyguAnaliziSonucu
    {
        public string Metin { get; set; }
        public bool OlumluMu { get; set; }
        public string Etiket { get; set; }
        public float GuvenSkoru { get; set; }
        public string Aciklama { get; set; }
    }

    /// <summary>
    /// Yapay zeka servislerini soyutlayan arayüz (Strategy / Dependency Inversion).
    /// Hem Google Gemini API hem de yerel ML.NET servisleri bu arayüzü uygular.
    /// </summary>
    public interface IYapayZekaServisi
    {
        string ServisAdi { get; }
        bool BulutAktifMi { get; }

        Task<string> SoruSorAsync(string kullaniciSorusu, KafeVeri veri);
        Task<string> UrunOnerisiGetirAsync(Siparis aktifSiparis, KafeVeri veri);
        Task<string> GunSonuAnaliziUretAsync(KafeVeri veri);
        DuyguAnaliziSonucu NotDuyguAnaliziYap(string metin);
    }
}
