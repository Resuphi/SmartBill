namespace SmartBill.Data
{
    /// <summary>
    /// Veri kalıcılığı katmanını soyutlayan arayüz (Repository Pattern / Dependency Inversion).
    /// </summary>
    public interface IVeriDeposu
    {
        KafeVeri Yukle();
        void Kaydet(KafeVeri veri);
    }
}
