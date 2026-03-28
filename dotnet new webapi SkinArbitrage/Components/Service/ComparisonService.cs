using Microsoft.Extensions.Caching.Memory;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

public class ComparisonService
{
    private readonly IMemoryCache _cache;
    private readonly IEnumerable<IMarketProvider> _providers;

    public ComparisonService(IMemoryCache cache, IEnumerable<IMarketProvider> providers)
    {
        _cache = cache;
        _providers = providers;
    }

    public List<ArbitrageResult> Compare(string sourceMarket, string targetMarket, decimal minProfitPercent, decimal maxProfitPercent, string? searchQuery, string sortBy)
    {
        var sourceProv = _providers.FirstOrDefault(p => p.MarketName.Equals(sourceMarket, StringComparison.OrdinalIgnoreCase));
        var targetProv = _providers.FirstOrDefault(p => p.MarketName.Equals(targetMarket, StringComparison.OrdinalIgnoreCase));

        if (sourceProv == null || targetProv == null) return new List<ArbitrageResult>();

        var sourceItems = _cache.Get<List<UnifiedItem>>($"MarketData_{sourceProv.MarketName}") ?? new List<UnifiedItem>();
        var targetItems = _cache.Get<List<UnifiedItem>>($"MarketData_{targetProv.MarketName}") ?? new List<UnifiedItem>();

       
        if (!sourceItems.Any() || !targetItems.Any()) return new List<ArbitrageResult>();

        string normalizedSearch = UnifiedItem.NormalizeName(searchQuery ?? "");

        var query = from s in sourceItems
                    join t in targetItems on s.NormalizedName equals t.NormalizedName

                   
                    //where s.Have > 0
                    //where t.Max == 0 || t.Have < t.Max

                    where string.IsNullOrEmpty(normalizedSearch) || s.NormalizedName.Contains(normalizedSearch)

                    let targetNetPrice = t.PriceUSD * (1m - targetProv.CommissionPercent)
                    let profitUsd = targetNetPrice - s.PriceUSD
                    let profitPercent = s.PriceUSD > 0 ? (profitUsd / s.PriceUSD) * 100m : 0

                    where profitPercent >= minProfitPercent && profitPercent <= maxProfitPercent

                    select new ArbitrageResult
                    {
                        ItemName = s.OriginalName,
                        SourceMarket = s.MarketName,
                        TargetMarket = t.MarketName,
                        SourcePrice = Math.Round(s.PriceUSD, 2),
                        TargetPrice = Math.Round(t.PriceUSD, 2),
                        TargetHave = t.Have,
                        TargetMax = t.Max,
                        TargetCommissionPercent = targetProv.CommissionPercent * 100m,
                        ProfitUSD = Math.Round(profitUsd, 2),
                        ProfitPercent = Math.Round(profitPercent, 2)
                    };

        return sortBy.ToLower() switch
        {
            "profitdesc" => query.OrderByDescending(x => x.ProfitPercent).ToList(),
            "profitasc" => query.OrderBy(x => x.ProfitPercent).ToList(),
            "pricedesc" => query.OrderByDescending(x => x.SourcePrice).ToList(),
            _ => query.OrderByDescending(x => x.ProfitUSD).ToList()
        };
    }
}