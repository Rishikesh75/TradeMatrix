namespace TradeMatrix.Models;

public sealed class FeedComment
{
    public required string Author { get; init; }
    public required string Text { get; init; }
    public DateTime PostedAt { get; init; }
}
