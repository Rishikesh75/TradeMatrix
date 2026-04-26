namespace TradeMatrix.Models;

public sealed class ExploreFnoRow
{
    public required string Underlying { get; init; }
    public required string Type { get; init; }
    public decimal Ltp { get; init; }
    public string LotSize { get; init; } = "—";
}
