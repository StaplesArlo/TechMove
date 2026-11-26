using System.Text.Json;
using TechMove.API.Interfaces;

namespace TechMove.API.Services
{
    public class CurrencyService : ICurrencyService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CurrencyService> _logger;
        private readonly IConfiguration _configuration;
        private decimal? _cachedRate;
        private DateTime _cacheExpiry;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromHours(1);
        private readonly decimal _fallbackRate = 19.50m;

        public CurrencyService(
            HttpClient httpClient,
            ILogger<CurrencyService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task<decimal> GetUsdToZarRateAsync()
        {
            // Check cache
            if (_cachedRate.HasValue && DateTime.Now < _cacheExpiry)
            {
                _logger.LogDebug("Using cached exchange rate: 1 USD = {Rate} ZAR", _cachedRate.Value);
                return _cachedRate.Value;
            }

            try
            {
                var apiKey = _configuration["ExchangeRateApi:Key"] ?? "";
                var baseUrl = _configuration["ExchangeRateApi:BaseUrl"] ?? "https://api.exchangerate-api.com/v4/latest/USD";

                var response = await _httpClient.GetAsync(baseUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var exchangeData = JsonSerializer.Deserialize<ExchangeRateResponse>(json);

                if (exchangeData?.Rates != null && exchangeData.Rates.TryGetValue("ZAR", out var rate))
                {
                    _cachedRate = rate;
                    _cacheExpiry = DateTime.Now.Add(_cacheDuration);

                    _logger.LogInformation("Exchange rate fetched: 1 USD = {Rate} ZAR", rate);
                    return rate;
                }

                throw new Exception("ZAR rate not found in response");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch exchange rate");

                if (_cachedRate.HasValue)
                {
                    _logger.LogWarning("Using stale cached rate: {Rate}", _cachedRate.Value);
                    return _cachedRate.Value;
                }

                _logger.LogWarning("Using fallback exchange rate: {Rate}", _fallbackRate);
                return _fallbackRate;
            }
        }

        public async Task<decimal> ConvertUsdToZarAsync(decimal usdAmount)
        {
            var rate = await GetUsdToZarRateAsync();
            var result = usdAmount * rate;

            _logger.LogDebug("Converted {USD} USD to {ZAR} ZAR at rate {Rate}", usdAmount, result, rate);
            return result;
        }

        public async Task<decimal> ConvertZarToUsdAsync(decimal zarAmount)
        {
            var rate = await GetUsdToZarRateAsync();
            if (rate == 0) throw new InvalidOperationException("Exchange rate not available");

            var result = zarAmount / rate;

            _logger.LogDebug("Converted {ZAR} ZAR to {USD} USD at rate {Rate}", zarAmount, result, rate);
            return result;
        }

        public async Task<Dictionary<string, decimal>> GetAllExchangeRatesAsync()
        {
            try
            {
                var baseUrl = _configuration["ExchangeRateApi:BaseUrl"] ?? "https://api.exchangerate-api.com/v4/latest/USD";
                var response = await _httpClient.GetAsync(baseUrl);
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var exchangeData = JsonSerializer.Deserialize<ExchangeRateResponse>(json);

                return exchangeData?.Rates ?? new Dictionary<string, decimal>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch exchange rates");
                return new Dictionary<string, decimal>();
            }
        }

        public async Task<bool> IsApiAvailableAsync()
        {
            try
            {
                var baseUrl = _configuration["ExchangeRateApi:BaseUrl"] ?? "https://api.exchangerate-api.com/v4/latest/USD";
                var response = await _httpClient.GetAsync(baseUrl);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public void ClearCache()
        {
            _cachedRate = null;
            _cacheExpiry = DateTime.MinValue;
            _logger.LogInformation("Exchange rate cache cleared");
        }

        private class ExchangeRateResponse
        {
            public string? Base { get; set; }
            public Dictionary<string, decimal>? Rates { get; set; }
            public DateTime? Date { get; set; }
        }
    }
}