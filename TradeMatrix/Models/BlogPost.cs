namespace TradeMatrix.Models;

public sealed class BlogPost
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Title { get; init; }
    public required string Body { get; init; }
    public required string Author { get; init; }
    public DateTime PublishedAt { get; init; }

    public string Excerpt =>
        Body.Length <= 200 ? Body : Body[..197] + "…";
}
