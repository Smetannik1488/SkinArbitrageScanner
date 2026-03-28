using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using WebApp.Models;
using WebApp.Services;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MarketController : ControllerBase
{
    private readonly ComparisonService _comparisonService;
    private readonly IMemoryCache _cache;

    public MarketController(ComparisonService comparisonService, IMemoryCache cache)
    {
        _comparisonService = comparisonService;
        _cache = cache;
    }

    [HttpGet("compare")]
    public IActionResult Compare(
        [FromQuery] string sourceMarket,
        [FromQuery] string targetMarket,
        [FromQuery] decimal minProfitPercent = 0,
        [FromQuery] decimal maxProfitPercent = 1000,
        [FromQuery] string? searchQuery = null,
        [FromQuery] string sortBy = "profitDesc")
    {
        if (string.IsNullOrEmpty(sourceMarket) || string.IsNullOrEmpty(targetMarket))
            return BadRequest("Необходимо указать sourceMarket и targetMarket.");

        try
        {
            var results = _comparisonService.Compare(sourceMarket, targetMarket, minProfitPercent, maxProfitPercent, searchQuery, sortBy);
            return Ok(new { Count = results.Count, Data = results });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("inventory")]
    public IActionResult GetInventory([FromQuery] string market)
    {
        if (string.IsNullOrWhiteSpace(market))
            return BadRequest("Укажите параметр market (например, DMarket или LootFarm)");

        var cacheKey = $"MarketData_{market}";

        if (_cache.TryGetValue(cacheKey, out List<UnifiedItem>? items) && items != null)
        {
            return Ok(new
            {
                Market = market,
                TotalItems = items.Count,
                Items = items.OrderByDescending(x => x.PriceUSD) 
            });
        }

        return NotFound($"Данные для площадки '{market}' не найдены. Возможно, они еще загружаются.");
    }
}