using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Providers;

public class TradeItProvider : IMarketProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TradeItProvider> _logger;
    private readonly IMemoryCache _cache;

    public string MarketName => "TradeIt";
    public decimal CommissionPercent => 0.08m;

    public TradeItProvider(IHttpClientFactory factory, ILogger<TradeItProvider> logger, IMemoryCache cache)
    {
        _httpClient = factory.CreateClient("MarketClient");
        _logger = logger;
        _cache = cache;
    }

    public async Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct = default)
    {
        try
        {
            
            string url = "https://tradeit.gg/api/v2/inventory/data?gameId=252490&limit=1000";
            var response = await _httpClient.GetFromJsonAsync<TradeItResponse>(url, ct);

            if (response?.Items == null || response.Items.Count == 0)
                return new List<UnifiedItem>();

  
            var groupedItems = response.Items
                .Where(x => !string.IsNullOrEmpty(x.Name))
                .GroupBy(x => x.Name)
                .ToList();

            var tradeItItems = new List<UnifiedItem>();
            var steamItems = new List<UnifiedItem>();

            foreach (var group in groupedItems)
            {
                var originalName = group.Key;
                var normalized = UnifiedItem.NormalizeName(originalName);

                
                var minTradeItPrice = group.Min(x => x.Price);

                tradeItItems.Add(new UnifiedItem
                {
                    OriginalName = originalName,
                    NormalizedName = normalized,
                    PriceUSD = minTradeItPrice / 100m,
                    MarketName = "TradeIt"
                });

                // не работает
                var steamPrice = group.FirstOrDefault(x => x.SteamPrice > 0)?.SteamPrice;

                if (steamPrice.HasValue && steamPrice > 0)
                {
                    steamItems.Add(new UnifiedItem
                    {
                        OriginalName = originalName,
                        NormalizedName = normalized,
                        PriceUSD = steamPrice.Value / 100m,
                        MarketName = "Steam"
                    });
                }
            }

            // не работает
            if (steamItems.Count > 0)
            {
                _cache.Set("MarketData_Steam", steamItems, TimeSpan.FromHours(24));
                _logger.LogInformation($"[TradeIt] Успешно 'украдено' {steamItems.Count} цен Steam для таблицы.");
            }

            return tradeItItems;
        }
        catch (Exception ex)
        {
            _logger.LogError($"[TradeIt] Ошибка: {ex.Message}");
            return new List<UnifiedItem>();
        }
    }

    private class TradeItResponse
    {
        [JsonPropertyName("items")]
        public List<TradeItItem> Items { get; set; } = new();
    }

    private class TradeItItem
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("steamPrice")] //не работает
        public decimal SteamPrice { get; set; } 
    }
}