namespace TradeMatrix.Models;

public sealed class WatchlistListDefinition
{
    public required Guid Id { get; init; }
    public required WatchlistSurface Surface { get; init; }
    public required string Name { get; set; }
}
