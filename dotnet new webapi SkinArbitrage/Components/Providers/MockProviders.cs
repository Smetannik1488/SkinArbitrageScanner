
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Providers;

// Заглушки для новых площадок. 

public class CsMarketProvider : IMarketProvider
{
    public string MarketName => "csMarket";
    public decimal CommissionPercent => 0.05m;
    public Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct) => Task.FromResult(new List<UnifiedItem>());
}

public class LisSkinsProvider : IMarketProvider
{
    public string MarketName => "lisSkins";
    public decimal CommissionPercent => 0.05m;
    public Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct) => Task.FromResult(new List<UnifiedItem>());
}