namespace TradeMatrix.Models;

public sealed class OrderRowPlaceholder
{
    public string Symbol { get; init; } = "—";
    public string Side { get; init; } = "—";
    public string Qty { get; init; } = "—";
    public string Status { get; init; } = "—";
    public string PlacedAt { get; init; } = "—";
}
