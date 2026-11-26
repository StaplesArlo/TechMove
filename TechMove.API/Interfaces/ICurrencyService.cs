namespace TechMove.API.Interfaces
{
    public interface ICurrencyService
    {
        Task<decimal> GetUsdToZarRateAsync();
        Task<decimal> ConvertUsdToZarAsync(decimal usdAmount);
        Task<decimal> ConvertZarToUsdAsync(decimal zarAmount);
        Task<Dictionary<string, decimal>> GetAllExchangeRatesAsync();
        Task<bool> IsApiAvailableAsync();
        void ClearCache();
    }
}