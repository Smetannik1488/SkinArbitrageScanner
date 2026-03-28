using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Providers;

public class SteamProvider : IMarketProvider
{
    //просто заглушка 
    public string MarketName => "Steam";
    public decimal CommissionPercent => 0.15m; 

    public Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct = default)
    {
        
        return Task.FromResult(new List<UnifiedItem>());
    }
}