using System.Net.Http.Json;
using System.Text.Json.Serialization;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Providers;

public class LootFarmProvider : IMarketProvider
{
    private readonly HttpClient _httpClient;
    public string MarketName => "LootFarm";
    public decimal CommissionPercent => 0.03m; 

    public LootFarmProvider(IHttpClientFactory factory)
    {
        _httpClient = factory.CreateClient("MarketClient");
    }

    public async Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct = default)
    {
        try
        {
            var url = "https://loot.farm/fullpriceRUST.json";
            var response = await _httpClient.GetFromJsonAsync<List<LootFarmItem>>(url, ct);

            if (response == null) return new List<UnifiedItem>();

            return response.Select(x => new UnifiedItem
            {
                OriginalName = x.Name,
                NormalizedName = UnifiedItem.NormalizeName(x.Name),
                PriceUSD = x.Price / 100m,
                MarketName = this.MarketName,
                Have = x.Have, 
                Max = x.Max    
            }).ToList();
        }
        catch
        {
            return new List<UnifiedItem>();
        }
    }

  
    private class LootFarmItem
    {
        [JsonPropertyName("name")] public string Name { get; set; } = string.Empty;
        [JsonPropertyName("price")] public decimal Price { get; set; }
        [JsonPropertyName("have")] public int Have { get; set; }
        [JsonPropertyName("max")] public int Max { get; set; }
    }
}