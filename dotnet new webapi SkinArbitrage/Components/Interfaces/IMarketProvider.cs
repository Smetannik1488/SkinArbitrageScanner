using WebApp.Models;

namespace WebApp.Interfaces;

public interface IMarketProvider
{
    string MarketName { get; }
    decimal CommissionPercent { get; } 
    Task<List<UnifiedItem>> GetItemsAsync(CancellationToken ct = default);
}