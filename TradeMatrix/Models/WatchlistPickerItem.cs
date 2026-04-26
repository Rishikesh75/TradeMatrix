namespace TradeMatrix.Models;

public sealed class WatchlistPickerItem
{
    public required string Label { get; init; }
    public Guid? ListId { get; init; }
}
