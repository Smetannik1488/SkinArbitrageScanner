//using Microsoft.Extensions.Caching.Memory;
//using System.Net.Http.Json;
//using WebApp.Models;

//public class MarketPriceService
//{
//    private readonly IHttpClientFactory _clientFactory;
//    private readonly IMemoryCache _cache;

//    public MarketPriceService(IHttpClientFactory clientFactory, IMemoryCache cache)
//    {
//        _clientFactory = clientFactory;
//        _cache = cache;
//    }

//    public async Task UpdatePricesAsync()
//    {
//        var client = _clientFactory.CreateClient("MarketClient");
//       
//        var lfUrl = "https://loot.farm/fullpriceRUST.json";
//        var dmUrl = "https://api.dmarket.com/exchange/v1/market/items?gameId=rust&limit=50&currency=USD";

//        try
//        {
//          
//            var lfData = await client.GetFromJsonAsync<List<LootFarmItem>>(lfUrl);
//            var dmResponse = await client.GetAsync(dmUrl);
//            var dmData = await dmResponse.Content.ReadFromJsonAsync<DMarketResponse>();

//            if (lfData == null || dmData?.Objects == null) return;

//           
//            var lfDict = lfData.ToLookup(x => x.Name.ToLower().Trim()).ToDictionary(x => x.Key, x => x.First());

//            var circles = new List<TradeCircle>();

//            
//            foreach (var dm in dmData.Objects)
//            {
//                var key = dm.Title.ToLower().Trim();
//                if (lfDict.TryGetValue(key, out var lf) && dm.Price.ContainsKey("USD"))
//                {
//                    decimal dmPrice = decimal.Parse(dm.Price["USD"]) / 100;
//                    decimal lfPrice = lf.Price / 100;

//                    // Считаем баланс на LootFarm (с учетом их комиссии ~3%)
//                    decimal lfBalanceGained = lfPrice * 0.97m;

//                    // 4. Ищем, что можно забрать с LootFarm (Выход из круга)
//                    foreach (var exitItem in lfData.Where(x => x.Have > 0))
//                    {
//                        decimal exitPrice = exitItem.Price / 100;
//                        if (lfBalanceGained < exitPrice) continue;

//                        int count = (int)(lfBalanceGained / exitPrice);
//                        decimal used = count * exitPrice;

//                        // Ищем этот предмет на DMarket для оценки возврата
//                        var dmReturnMatch = dmData.Objects.FirstOrDefault(x => x.Title == exitItem.Name);
//                        if (dmReturnMatch == null) continue;

//                        decimal dmReturnPrice = decimal.Parse(dmReturnMatch.Price["USD"]) / 100;
//                        decimal totalReturn = count * dmReturnPrice;
//                        decimal profit = totalReturn - dmPrice;

//                        if (profit > 0)
//                        {
//                            circles.Add(new TradeCircle(
//                                dm.Title, dmPrice, exitItem.Name, count,
//                                Math.Round(lfBalanceGained, 2), Math.Round(used, 2),
//                                Math.Round(lfBalanceGained - used, 2),
//                                Math.Round(totalReturn, 2), Math.Round(profit, 2),
//                                Math.Round((double)(profit / dmPrice * 100), 2)
//                            ));
//                        }
//                    }
//                }
//            }

//            
//            var result = circles.OrderByDescending(x => x.NetProfit).Take(50).ToList();
//            _cache.Set("CircleData", new CacheResult(result, DateTime.Now));
//            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Обновлено. Найдено кругов: {result.Count}");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Ошибка при обновлении: {ex.Message}");
//        }
//    }
//}


//public class PriceMonitorService : BackgroundService
//{
//    private readonly MarketPriceService _ps;
//    public PriceMonitorService(MarketPriceService ps) => _ps = ps;
//    protected override async Task ExecuteAsync(CancellationToken ct)
//    {
//        while (!ct.IsCancellationRequested)
//        {
//            await _ps.UpdatePricesAsync();
//            await Task.Delay(TimeSpan.FromMinutes(5), ct);
//        }
//    }
//}