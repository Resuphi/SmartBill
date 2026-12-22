using System;
using System.Threading.Tasks;

namespace SmartBill.Data.AI
{
    /// <summary>
    /// Hibrit Yapay Zeka Servisi (Strategy + Fallback).
    /// Gemini API anahtarı tanımlıysa Google Gemini API'yi kullanır; anahtar yoksa veya bağlantı
    /// kurulamazsa kesintisiz şekilde yerel ML.NET servisine düşer.
    /// </summary>
    public class HibritYapayZekaServisi : IYapayZekaServisi
    {
        private readonly AiAyarlari _ayarlar;
        private readonly MlNetYapayZekaServisi _mlNet;
        private readonly GeminiYapayZekaServisi _gemini;

        public HibritYapayZekaServisi(AiAyarlari ayarlar = null)
        {
            _ayarlar = ayarlar ?? AiAyarlari.Yukle();
            _mlNet = new MlNetYapayZekaServisi();
            _gemini = new GeminiYapayZekaServisi(_ayarlar, _mlNet);
        }

        public AiAyarlari Ayarlar => _ayarlar;

        public bool BulutAktifMi => _gemini.BulutAktifMi;

        public string ServisAdi => BulutAktifMi
            ? "Google Gemini API + ML.NET (Hibrit)"
            : "ML.NET Yerel Mod (Gemini API Anahtarı Bekleniyor)";

        public DuyguAnaliziSonucu NotDuyguAnaliziYap(string metin)
        {
            return _mlNet.NotDuyguAnaliziYap(metin);
        }

        public async Task<string> SoruSorAsync(string kullaniciSorusu, KafeVeri veri)
        {
            if (BulutAktifMi)
            {
                try
                {
                    return await _gemini.SoruSorAsync(kullaniciSorusu, veri).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    string yedek = await _mlNet.SoruSorAsync(kullaniciSorusu, veri).ConfigureAwait(false);
                    return "(Gemini erişilemedi: " + ex.Message + " — ML.NET yedek motoruna geçildi)\r\n\r\n" + yedek;
                }
            }

            return await _mlNet.SoruSorAsync(kullaniciSorusu, veri).ConfigureAwait(false);
        }

        public async Task<string> UrunOnerisiGetirAsync(Siparis aktifSiparis, KafeVeri veri)
        {
            if (BulutAktifMi)
            {
                try
                {
                    return await _gemini.UrunOnerisiGetirAsync(aktifSiparis, veri).ConfigureAwait(false);
                }
                catch (Exception)
                {
                    // Kesintisiz ML.NET yedeği
                }
            }

            return await _mlNet.UrunOnerisiGetirAsync(aktifSiparis, veri).ConfigureAwait(false);
        }

        public async Task<string> GunSonuAnaliziUretAsync(KafeVeri veri)
        {
            if (BulutAktifMi)
            {
                try
                {
                    return await _gemini.GunSonuAnaliziUretAsync(veri).ConfigureAwait(false);
                }
                catch (Exception ex)
                {
                    string yedek = await _mlNet.GunSonuAnaliziUretAsync(veri).ConfigureAwait(false);
                    return "(Gemini erişilemedi: " + ex.Message + " — ML.NET yedek motoruna geçildi)\r\n\r\n" + yedek;
                }
            }

            return await _mlNet.GunSonuAnaliziUretAsync(veri).ConfigureAwait(false);
        }
    }
}
