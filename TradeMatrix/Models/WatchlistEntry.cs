namespace TradeMatrix.Models;

public sealed class WatchlistEntry
{
    public required Guid Id { get; init; }
    public required Guid ListId { get; init; }
    public required WatchlistSurface Surface { get; init; }
    public required string Symbol { get; set; }
    public required string ListName { get; set; }
    public DateTime AddedAt { get; init; }
}
