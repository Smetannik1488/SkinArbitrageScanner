using Microsoft.Extensions.Caching.Memory;
using WebApp.Interfaces;
using WebApp.Models;

namespace WebApp.Services;

public class MarketBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IMemoryCache _cache;
    private readonly ILogger<MarketBackgroundService> _logger;

    public MarketBackgroundService(IServiceProvider serviceProvider, IMemoryCache cache, ILogger<MarketBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _cache = cache;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("Запуск парсинга площадок...");

          
            using (var scope = _serviceProvider.CreateScope())
            {
                var providers = scope.ServiceProvider.GetRequiredService<IEnumerable<IMarketProvider>>();

                foreach (var provider in providers)
                {
                    try
                    {
                      
                        var newItems = await provider.GetItemsAsync(stoppingToken);

                        if (newItems != null && newItems.Count > 0)
                        {
                            string cacheKey = $"MarketData_{provider.MarketName}";

                            
                            var existingItems = _cache.Get<List<UnifiedItem>>(cacheKey) ?? new List<UnifiedItem>();

                            
                            var mergedDict = existingItems.ToDictionary(x => x.NormalizedName, x => x);

                            foreach (var newItem in newItems)
                            {
                                mergedDict[newItem.NormalizedName] = newItem;
                            }

                           
                            var finalItems = mergedDict.Values
                                .OrderByDescending(x => x.PriceUSD)
                                .Take(3000)
                                .ToList();

                            
                            _cache.Set(cacheKey, finalItems, TimeSpan.FromHours(24));

                            _logger.LogInformation($"[{provider.MarketName}] Обновлено. Новых: {newItems.Count}, Всего в базе: {finalItems.Count}");
                        }
                        else
                        {
                            _logger.LogWarning($"[{provider.MarketName}] API вернул пустой список. Пропускаем обновление кэша.");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Ошибка при работе с провайдером {provider.MarketName}");
                    }
                }
            }

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}