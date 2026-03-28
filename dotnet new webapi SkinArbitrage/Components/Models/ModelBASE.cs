using System.Text.Json.Serialization;

namespace WebApp.Models;

// не используется
public record TradeCircle(
    string BuyOnDM,
    decimal SpendDM,
    string ReturnItemLF,
    int ReturnCount,
    decimal LfBalanceGained,
    decimal LfBalanceUsed,
    decimal LfBalanceLeft,
    decimal EstimatedReturn,
    decimal NetProfit,
    double ProfitPercent
);


public record CacheResult(List<TradeCircle> Circles, DateTime UpdatedAt);


public class LootFarmItem
{
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("price")] public decimal Price { get; set; }
    [JsonPropertyName("have")] public int Have { get; set; }
    [JsonPropertyName("max")] public int Max { get; set; }
}


public class DMarketResponse
{
    [JsonPropertyName("objects")] public List<DMarketItem> Objects { get; set; } = new();
}

public class DMarketItem
{
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("price")] public Dictionary<string, string> Price { get; set; } = new();
}