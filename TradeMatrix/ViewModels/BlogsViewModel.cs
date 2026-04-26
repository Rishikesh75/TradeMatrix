using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;

namespace TradeMatrix.ViewModels;

public partial class BlogsViewModel : ObservableObject
{
    private readonly List<BlogPost> _all = new();

    public ObservableCollection<BlogPost> Posts { get; } = new();

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _newTitle = string.Empty;

    [ObservableProperty]
    private string _newBody = string.Empty;

    [ObservableProperty]
    private string _newAuthor = "You";

    public BlogsViewModel()
    {
        foreach (var p in SeedPosts())
            _all.Add(p);
        ApplyFilter();
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        Posts.Clear();
        var q = SearchText.Trim();
        IEnumerable<BlogPost> query = _all.OrderByDescending(p => p.PublishedAt);
        if (q.Length > 0)
        {
            query = query.Where(p =>
                p.Title.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Body.Contains(q, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var p in query)
            Posts.Add(p);
    }

    [RelayCommand]
    private void Search() => ApplyFilter();

    [RelayCommand]
    private void Publish()
    {
        var title = NewTitle.Trim();
        var body = NewBody.Trim();
        var author = NewAuthor.Trim();
        if (author.Length == 0)
            author = "You";

        if (title.Length == 0)
        {
            MessageBox.Show("Enter a title for your blog.", "Blogs", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (body.Length == 0)
        {
            MessageBox.Show("Enter the body of your blog.", "Blogs", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _all.Insert(0, new BlogPost
        {
            Title = title,
            Body = body,
            Author = author,
            PublishedAt = DateTime.Now
        });
        NewTitle = string.Empty;
        NewBody = string.Empty;
        ApplyFilter();
    }

    private static IEnumerable<BlogPost> SeedPosts()
    {
        var now = DateTime.Now;
        yield return new BlogPost
        {
            Title = "Reading moving averages in a volatile market",
            Author = "TradeMatrix Desk",
            PublishedAt = now.AddDays(-1),
            Body = "Simple and exponential moving averages help traders filter noise. Combine shorter periods for entries with longer trends for context, and always align with risk limits."
        };
        yield return new BlogPost
        {
            Title = "Why diversification still matters for Indian equities",
            Author = "Priya S.",
            PublishedAt = now.AddDays(-3),
            Body = "Concentrated bets can outperform briefly, but diversification across sectors and caps smooths drawdowns. Rebalance when allocations drift from your policy."
        };
        yield return new BlogPost
        {
            Title = "F&O basics: margin, MTM, and expiry risk",
            Author = "Rahul K.",
            PublishedAt = now.AddDays(-5),
            Body = "Derivatives amplify both gains and losses. Mark-to-market debits can arrive daily. Know your broker’s margin policy and keep surplus cash for stress moves."
        };
        yield return new BlogPost
        {
            Title = "Fixed deposits vs debt funds: a tax-aware lens",
            Author = "TradeMatrix Desk",
            PublishedAt = now.AddDays(-8),
            Body = "FDs offer predictable coupons; debt funds add liquidity and professional management with market risk. Compare post-tax yields for your horizon before choosing."
        };
        yield return new BlogPost
        {
            Title = "Earnings season: what retail investors often miss",
            Author = "Anita M.",
            PublishedAt = now.AddDays(-12),
            Body = "Guidance, operating leverage, and working capital swings can matter more than a headline EPS beat. Read the filing, not only the press release."
        };
    }
}
