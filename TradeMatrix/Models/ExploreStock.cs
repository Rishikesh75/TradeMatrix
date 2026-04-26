namespace TradeMatrix.Models;

public sealed class ExploreStock
{
    public required string Symbol { get; init; }
    public required string Name { get; init; }
    public required string Sector { get; init; }
    public decimal LastPrice { get; init; }

    public string About { get; init; } = string.Empty;
    public string DayRangeText { get; init; } = "—";
    public string Week52RangeText { get; init; } = "—";
    public string MarketCapText { get; init; } = "—";
}
