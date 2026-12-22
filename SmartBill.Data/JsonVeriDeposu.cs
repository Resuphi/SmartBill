using Newtonsoft.Json;
using System;
using System.IO;

namespace SmartBill.Data
{
    /// <summary>
    /// KafeVeri nesnesini JSON dosyasında saklayan IVeriDeposu uygulaması.
    /// </summary>
    public class JsonVeriDeposu : IVeriDeposu
    {
        private readonly string _dosyaYolu;
        private readonly JsonSerializerSettings _ayarlar;

        public JsonVeriDeposu(string dosyaYolu = "veri.json")
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu))
                throw new ArgumentException("Dosya yolu boş olamaz.", nameof(dosyaYolu));

            _dosyaYolu = dosyaYolu;
            _ayarlar = new JsonSerializerSettings
            {
                Formatting = Formatting.Indented,
                TypeNameHandling = TypeNameHandling.Auto
            };
        }

        public KafeVeri Yukle()
        {
            try
            {
                if (!File.Exists(_dosyaYolu))
                    return new KafeVeri();

                string json = File.ReadAllText(_dosyaYolu);
                return JsonConvert.DeserializeObject<KafeVeri>(json, _ayarlar) ?? new KafeVeri();
            }
            catch (Exception)
            {
                return new KafeVeri();
            }
        }

        public void Kaydet(KafeVeri veri)
        {
            if (veri == null)
                throw new ArgumentNullException(nameof(veri));

            string json = JsonConvert.SerializeObject(veri, _ayarlar);
            File.WriteAllText(_dosyaYolu, json);
        }
    }
}
