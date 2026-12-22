namespace SmartBill.Data
{
    /// <summary>
    /// Tutar hesaplayabilen sınıflar için ortak sözleşme (Interface / Soyutlama).
    /// </summary>
    public interface IHesaplanabilir
    {
        decimal TutarHesapla();
    }
}
