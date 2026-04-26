namespace TradeMatrix.Models;

public sealed class FeedReel
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Headline { get; init; }
    public required string Summary { get; init; }
    public required string Tag { get; init; }
    public string AccentHex { get; init; } = "#1E3A5F";

    public required string AuthorName { get; init; }
    public required string AuthorHandle { get; init; }
    public string BioLine { get; init; } = string.Empty;

    public IReadOnlyList<ReelInfoLink> InfoLinks { get; init; } = Array.Empty<ReelInfoLink>();
    public IReadOnlyList<FeedComment> SeedComments { get; init; } = Array.Empty<FeedComment>();

    /// <summary>HTTPS sample clip (muted autoplay). Requires network.</summary>
    public Uri? SampleVideoUri { get; init; }

    public string AuthorInitials
    {
        get
        {
            var parts = AuthorName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0)
                return "?";
            if (parts.Length == 1)
            {
                var s = parts[0];
                return s.Length >= 2 ? s[..2].ToUpperInvariant() : s.ToUpperInvariant();
            }

            return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[^1][0])}";
        }
    }
}
