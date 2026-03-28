using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Providers;

public class DMarketProvider : IMarketProvider
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DMarketProvider> _logger;

    public string MarketName => "DMarket";
    public decimal CommissionPercent => 0.05m; 

    public DMarketProvider(IHttpClientFactory factory, ILogger<DMarketProvider> logger)
    {
        _httpClient = factory.CreateClient("MarketClient");
        _logger = logger;
    }

    public async Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct = default)
    {
        var allItems = new List<UnifiedItem>();

       
        for (int i = 0; i < 3; i++)
        {
            try
            {
                int offset = i * 100;
                string url = $"https://api.dmarket.com/exchange/v1/market/items?gameId=rust&limit=100&offset={offset}&currency=USD";

                var response = await _httpClient.GetFromJsonAsync<DMarketResponse>(url, ct);

                if (response?.Objects == null || response.Objects.Count == 0) break;

                var parsedItems = response.Objects
                    .Where(x => x.Price.ContainsKey("USD"))
                    .Select(x => new UnifiedItem
                    {
                        OriginalName = x.Title,
                        NormalizedName = UnifiedItem.NormalizeName(x.Title),
                        PriceUSD = decimal.Parse(x.Price["USD"]) / 100m,
                        MarketName = this.MarketName,
                        Have = 1,
                        Max = 0   
                    });

                allItems.AddRange(parsedItems);
                await Task.Delay(500, ct);
            }
            catch (Exception ex)
            {
                _logger.LogError($"[DMarket] Ошибка парсинга: {ex.Message}");
                break;
            }
        }

        
        return allItems
            .GroupBy(x => x.NormalizedName)
            .Select(g => g.OrderBy(x => x.PriceUSD).First())
            .ToList();
    }

    private class DMarketResponse
    {
        [JsonPropertyName("objects")] public List<DMarketItem> Objects { get; set; } = new();
    }

    private class DMarketItem
    {
        [JsonPropertyName("title")] public string Title { get; set; } = string.Empty;
        [JsonPropertyName("price")] public Dictionary<string, string> Price { get; set; } = new();
    }
}