using System.Collections.Generic;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using TradeMatrix.Models;

namespace TradeMatrix.ViewModels;

public partial class FeedViewModel : ObservableObject
{
    public ObservableCollection<FeedReelDisplay> Reels { get; } = new();

    [ObservableProperty]
    private double _reelPanelHeight = 480;

    public FeedViewModel()
    {
        foreach (var r in SeedReels())
            Reels.Add(new FeedReelDisplay(r));
    }

    private static IEnumerable<FeedReel> SeedReels()
    {
        var v1 = new Uri("https://interactive-examples.mdn.mozilla.net/media/cc0-videos/flower.mp4");
        var v2 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerBlazes.mp4");
        var v3 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerEscapes.mp4");
        var v4 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerFun.mp4");
        var v5 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerJoyrides.mp4");
        var v6 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerMeltdowns.mp4");
        var v7 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/ForBiggerQuizzes.mp4");
        var v8 = new Uri("https://storage.googleapis.com/gtv-videos-bucket/sample/WhatCarCanYouGetForAGrand.mp4");

        yield return new FeedReel
        {
            Tag = "Markets",
            Headline = "Nifty holds key support into the week",
            Summary = "Index futures are pricing a mild risk-off tone. Watch breadth and advance-decline for confirmation before sizing new longs.",
            AccentHex = "#1E3A5F",
            SampleVideoUri = v1,
            AuthorName = "TradeMatrix Desk",
            AuthorHandle = "@tm_markets",
            BioLine = "Daily index & breadth notes. Not investment advice.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "NSE India", Url = "https://www.nseindia.com/" },
                new ReelInfoLink { Title = "BSE India", Url = "https://www.bseindia.com/" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Ravi K.", Text = "Breadth chart link would help here.", PostedAt = DateTime.Now.AddHours(-2) },
                new FeedComment { Author = "Sneha", Text = "Useful context for expiry week.", PostedAt = DateTime.Now.AddHours(-5) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Macro",
            Headline = "Yield curve watch: what changed",
            Summary = "Short rates moved more than longs. For equity duration, monitor real yields and currency stability alongside crude.",
            AccentHex = "#0F766E",
            SampleVideoUri = v2,
            AuthorName = "Priya S.",
            AuthorHandle = "@priya_macro",
            BioLine = "Rates, FX, commodities — views are personal.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "RBI", Url = "https://www.rbi.org.in/" },
                new ReelInfoLink { Title = "FRED (yields)", Url = "https://fred.stlouisfed.org/" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Ankit", Text = "Real yields point still matters for growth names.", PostedAt = DateTime.Now.AddHours(-1) },
                new FeedComment { Author = "Meera", Text = "Crude correlation breaking down lately?", PostedAt = DateTime.Now.AddHours(-8) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Ideas",
            Headline = "One checklist before you average down",
            Summary = "Confirm the thesis is intact, position size still obeys risk rules, and you are not doubling down purely on price.",
            AccentHex = "#4C1D95",
            SampleVideoUri = v3,
            AuthorName = "Rahul K.",
            AuthorHandle = "@rk_positions",
            BioLine = "Position sizing & risk journaling.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "SEBI investor portal", Url = "https://investor.sebi.gov.in/" },
                new ReelInfoLink { Title = "Investopedia: averaging down", Url = "https://www.investopedia.com/terms/a/averagingdown.asp" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Vikram", Text = "Saved this checklist — thanks.", PostedAt = DateTime.Now.AddMinutes(-45) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Education",
            Headline = "P/E alone rarely tells the full story",
            Summary = "Blend multiples with growth, ROIC, and balance sheet quality. Compare within sector and cycle, not only to history.",
            AccentHex = "#9A3412",
            SampleVideoUri = v4,
            AuthorName = "Anita M.",
            AuthorHandle = "@anita_edu",
            BioLine = "Plain-language finance explainers.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "SEC: how to read financials", Url = "https://www.investor.gov/introduction-investing/investing-basics/how-read-mutual-fund-prospectus-part-1" },
                new ReelInfoLink { Title = "CFA Institute", Url = "https://www.cfainstitute.org/" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Guest", Text = "ROIC section could be a follow-up reel.", PostedAt = DateTime.Now.AddDays(-1) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Risk",
            Headline = "Position sizing beats picking the exact top",
            Summary = "Volatility targeting and max loss per trade keep you in the game when the tape turns faster than headlines.",
            AccentHex = "#831843",
            SampleVideoUri = v5,
            AuthorName = "TradeMatrix Risk",
            AuthorHandle = "@tm_risk",
            BioLine = "Risk framing, not product recommendations.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "Var / volatility primer (Wikipedia)", Url = "https://en.wikipedia.org/wiki/Value_at_risk" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Isha", Text = "Max loss per trade saved me last month.", PostedAt = DateTime.Now.AddHours(-3) },
                new FeedComment { Author = "Dev", Text = "Any template for vol targeting?", PostedAt = DateTime.Now.AddHours(-6) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Mutual funds",
            Headline = "Direct vs regular: cost drag adds up",
            Summary = "Same scheme, different expense paths. Model ten-year outcomes with your actual contribution pattern.",
            AccentHex = "#14532D",
            SampleVideoUri = v6,
            AuthorName = "MF Desk",
            AuthorHandle = "@tm_mf",
            BioLine = "Cost-aware fund education.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "AMFI", Url = "https://www.amfiindia.com/" },
                new ReelInfoLink { Title = "SEBI mutual funds", Url = "https://www.sebi.gov.in/sebiweb/other/OtherAction.do?doMutualFund=yes" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Kiran", Text = "Direct plans + growth option is my default.", PostedAt = DateTime.Now.AddHours(-12) }
            }
        };
        yield return new FeedReel
        {
            Tag = "F&O",
            Headline = "Straddles are not free lunch",
            Summary = "You need realized range to pay for premium. Calendar and IV rank still matter when picking strikes.",
            AccentHex = "#1E293B",
            SampleVideoUri = v7,
            AuthorName = "Derivatives Lab",
            AuthorHandle = "@tm_fno",
            BioLine = "Options literacy — simulations only in-app.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "NSE F&O", Url = "https://www.nseindia.com/market-data/derivatives-market" },
                new ReelInfoLink { Title = "Investopedia: straddle", Url = "https://www.investopedia.com/terms/s/straddle.asp" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Nikhil", Text = "IV rank disclaimer would be good on-screen.", PostedAt = DateTime.Now.AddMinutes(-20) }
            }
        };
        yield return new FeedReel
        {
            Tag = "Weekend read",
            Headline = "Liquidity is a feature, not a guarantee",
            Summary = "Small caps and thematic baskets can gap. Size exits before you need them, especially ahead of events.",
            AccentHex = "#312E81",
            SampleVideoUri = v8,
            AuthorName = "Weekend Desk",
            AuthorHandle = "@tm_weekend",
            BioLine = "Longer reads & liquidity notes.",
            InfoLinks = new[]
            {
                new ReelInfoLink { Title = "World Bank data", Url = "https://data.worldbank.org/" },
                new ReelInfoLink { Title = "IMF publications", Url = "https://www.imf.org/en/Publications" }
            },
            SeedComments = new[]
            {
                new FeedComment { Author = "Olivia", Text = "Thematic baskets gap — facts.", PostedAt = DateTime.Now.AddDays(-2) }
            }
        };
    }
}
