using System.Text.Json.Serialization;

namespace WebApp.Models;

public class UnifiedItem
{
    public string OriginalName { get; init; } = string.Empty;
    public string NormalizedName { get; init; } = string.Empty;
    public decimal PriceUSD { get; init; }
    public string MarketName { get; init; } = string.Empty;

    
    public int Have { get; set; } = 1;
    
    public int Max { get; set; } = 0;

    public static string NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return string.Empty;
        return string.Join(" ", name.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries));
    }

    public class SteamSearchResponse
    {
        [JsonPropertyName("success")] public bool Success { get; set; }
        [JsonPropertyName("total_count")] public int TotalCount { get; set; }
        [JsonPropertyName("results")] public List<SteamItemDto> Results { get; set; } = new();
    }

    public class SteamItemDto
    {
        [JsonPropertyName("hash_name")] public string HashName { get; set; } = string.Empty;
        [JsonPropertyName("sell_price_text")] public string SellPriceText { get; set; } = string.Empty;
    }
}