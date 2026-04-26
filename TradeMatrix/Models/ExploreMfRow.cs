namespace TradeMatrix.Models;

public sealed class ExploreMfRow
{
    public required string SchemeName { get; init; }
    public required string Isin { get; init; }
    public required string Category { get; init; }
    public decimal Nav { get; init; }
}
