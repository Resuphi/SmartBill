using Newtonsoft.Json;
using System;
using System.IO;

namespace SmartBill.Data.AI
{
    /// <summary>
    /// API anahtarını koda gömmeden, .gitignore ile hariç tutulan yerel dosyadan veya ortam değişkeninden okur.
    /// </summary>
    public class AiAyarlari
    {
        public const string VarsayilanDosya = "appsettings.local.json";

        public string GeminiApiKey { get; set; } = string.Empty;
        public string GeminiModel { get; set; } = "gemini-2.5-flash";

        public bool ApiAnahtariVarMi => !string.IsNullOrWhiteSpace(EtkinApiAnahtariGetir());

        public string EtkinApiAnahtariGetir()
        {
            if (!string.IsNullOrWhiteSpace(GeminiApiKey))
                return GeminiApiKey.Trim();

            string envKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            return string.IsNullOrWhiteSpace(envKey) ? string.Empty : envKey.Trim();
        }

        public static AiAyarlari Yukle(string dosyaYolu = VarsayilanDosya)
        {
            try
            {
                if (File.Exists(dosyaYolu))
                {
                    string json = File.ReadAllText(dosyaYolu);
                    return JsonConvert.DeserializeObject<AiAyarlari>(json) ?? new AiAyarlari();
                }
            }
            catch (Exception)
            {
            }
            return new AiAyarlari();
        }

        public void Kaydet(string dosyaYolu = VarsayilanDosya)
        {
            string json = JsonConvert.SerializeObject(this, Formatting.Indented);
            File.WriteAllText(dosyaYolu, json);
        }
    }
}
