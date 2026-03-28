namespace WebApp.Models;

public class ArbitrageResult
{
    public string ItemName { get; init; } = string.Empty;
    public string SourceMarket { get; init; } = string.Empty;
    public string TargetMarket { get; init; } = string.Empty;
    public decimal SourcePrice { get; init; }
    public decimal TargetPrice { get; init; }
    public int TargetHave { get; init; }
    public int TargetMax { get; init; }
    public decimal TargetCommissionPercent { get; init; }
    public decimal ProfitUSD { get; init; }
    public decimal ProfitPercent { get; init; }
}