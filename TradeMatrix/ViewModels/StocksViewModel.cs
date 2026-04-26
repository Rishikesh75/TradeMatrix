using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;
using TradeMatrix.Services;

namespace TradeMatrix.ViewModels;

public partial class StocksViewModel : ObservableObject
{
    private readonly IPortfolioService _portfolio;
    private readonly IDialogService _dialogs;
    private readonly IWatchlistService _watchlist;

    public ObservableCollection<StockHolding> Holdings => _portfolio.Holdings;

    public ObservableCollection<ExploreStock> ExploreStocks { get; } = new();
    public ObservableCollection<ExploreStock> FilteredExplore { get; } = new();
    public ObservableCollection<WatchlistEntry> FilteredWatchlistRows { get; } = new();
    public ObservableCollection<WatchlistPickerItem> WatchlistPickers { get; } = new();
    public ObservableCollection<OrderRowPlaceholder> StockOrders { get; } = new();

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string _exploreSearch = string.Empty;

    [ObservableProperty]
    private StockHolding? _selectedHolding;

    [ObservableProperty]
    private ExploreStock? _selectedExploreRow;

    [ObservableProperty]
    private WatchlistPickerItem? _selectedWatchlistPicker;

    [ObservableProperty]
    private string _newWatchlistSymbol = string.Empty;

    [ObservableProperty]
    private string _newListName = string.Empty;

    [ObservableProperty]
    private WatchlistEntry? _selectedWatchlistEntry;

    public string ActiveWatchlistTitle => SelectedWatchlistPicker is null
        ? "Watchlist"
        : $"Watchlist — {SelectedWatchlistPicker.Label}";

    public StocksViewModel(IPortfolioService portfolio, IDialogService dialogs, IWatchlistService watchlist)
    {
        _portfolio = portfolio;
        _dialogs = dialogs;
        _watchlist = watchlist;
        foreach (var s in SeedExploreStocks())
            ExploreStocks.Add(s);
        ApplyExploreFilter();
        _watchlist.ListDefinitions.CollectionChanged += OnWatchlistDefinitionsChanged;
        _watchlist.Entries.CollectionChanged += OnWatchlistEntriesChanged;
        RebuildWatchlistPickers();
        RefreshWatchlistRows();
    }

    private void OnWatchlistDefinitionsChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        RebuildWatchlistPickers();

    private void OnWatchlistEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e) =>
        RefreshWatchlistRows();

    partial void OnSelectedWatchlistPickerChanged(WatchlistPickerItem? value)
    {
        RefreshWatchlistRows();
        OnPropertyChanged(nameof(ActiveWatchlistTitle));
    }

    partial void OnExploreSearchChanged(string value) => ApplyExploreFilter();

    private void RebuildWatchlistPickers()
    {
        var selectedListId = SelectedWatchlistPicker?.ListId;
        WatchlistPickers.Clear();
        WatchlistPickers.Add(new WatchlistPickerItem { Label = "All watchlist", ListId = null });
        foreach (var d in _watchlist.ListsFor(WatchlistSurface.Stocks).OrderBy(d => d.Name))
            WatchlistPickers.Add(new WatchlistPickerItem { Label = d.Name, ListId = d.Id });

        SelectedWatchlistPicker = WatchlistPickers.FirstOrDefault(p =>
            p.ListId == selectedListId) ?? WatchlistPickers.First();
    }

    private void RefreshWatchlistRows()
    {
        FilteredWatchlistRows.Clear();
        var q = _watchlist.Entries.Where(e => e.Surface == WatchlistSurface.Stocks);
        if (SelectedWatchlistPicker?.ListId is Guid lid)
            q = q.Where(e => e.ListId == lid);
        foreach (var e in q.OrderByDescending(x => x.AddedAt))
            FilteredWatchlistRows.Add(e);
    }

    private void ApplyExploreFilter()
    {
        FilteredExplore.Clear();
        var q = ExploreStocks.AsEnumerable();
        var s = ExploreSearch.Trim();
        if (s.Length > 0)
        {
            q = q.Where(x =>
                x.Symbol.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Name.Contains(s, StringComparison.OrdinalIgnoreCase) ||
                x.Sector.Contains(s, StringComparison.OrdinalIgnoreCase));
        }

        foreach (var r in q.OrderBy(x => x.Symbol))
            FilteredExplore.Add(r);
    }

    private Guid GetTargetListIdForAdd()
    {
        if (SelectedWatchlistPicker?.ListId is Guid g)
            return g;
        return _watchlist.GetDefaultListId(WatchlistSurface.Stocks)
            ?? throw new InvalidOperationException("No list");
    }

    [RelayCommand]
    private void AddWatchSymbol()
    {
        var listId = GetTargetListIdForAdd();
        if (!_watchlist.AddEntry(WatchlistSurface.Stocks, listId, NewWatchlistSymbol, out var err))
        {
            MessageBox.Show(err ?? "Could not add.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        NewWatchlistSymbol = string.Empty;
    }

    [RelayCommand]
    private void CreateWatchlist()
    {
        if (!_watchlist.AddList(WatchlistSurface.Stocks, NewListName, out var id))
        {
            MessageBox.Show("Enter a unique list name.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        NewListName = string.Empty;
        RebuildWatchlistPickers();
        SelectedWatchlistPicker = WatchlistPickers.FirstOrDefault(p => p.ListId == id);
    }

    [RelayCommand]
    private void RemoveWatchlistEntry()
    {
        if (SelectedWatchlistEntry is null) return;
        _watchlist.RemoveEntry(SelectedWatchlistEntry.Id);
        SelectedWatchlistEntry = null;
    }

    [RelayCommand]
    private void AddExploreToWatchlist()
    {
        if (SelectedExploreRow is null) return;
        var listId = GetTargetListIdForAdd();
        if (!_watchlist.AddEntry(WatchlistSurface.Stocks, listId, SelectedExploreRow.Symbol, out var err))
        {
            MessageBox.Show(err ?? "Could not add.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    [RelayCommand(CanExecute = nameof(CanBuyFromExplore))]
    private void BuyFromExplore()
    {
        if (SelectedExploreRow is null) return;
        var row = SelectedExploreRow;
        var last = row.LastPrice;
        _dialogs.ShowEditStock(null, row.Symbol, last, last);
    }

    private bool CanBuyFromExplore() => SelectedExploreRow is not null;

    partial void OnSelectedExploreRowChanged(ExploreStock? value)
    {
        BuyFromExploreCommand.NotifyCanExecuteChanged();
    }

    partial void OnSelectedHoldingChanged(StockHolding? value)
    {
        EditCommand.NotifyCanExecuteChanged();
        DeleteCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand]
    private void Add() => _dialogs.ShowEditStock(null);

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void Edit()
    {
        if (SelectedHolding is null) return;
        _dialogs.ShowEditStock(SelectedHolding);
    }

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private void Delete()
    {
        if (SelectedHolding is null) return;

        var result = MessageBox.Show(
            $"Remove {SelectedHolding.Symbol} from your stock list?",
            "Confirm delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes) return;

        _portfolio.Remove(SelectedHolding.Id);
        SelectedHolding = null;
    }

    private bool CanEditOrDelete() => SelectedHolding is not null;

    private static IEnumerable<ExploreStock> SeedExploreStocks()
    {
        // Columns: symbol, name, sector, last, about, day range, 52W range, market cap
        string[][] rows =
        {
            new[] { "TCS", "Tata Consultancy", "IT", "3850", "Leading global IT services and digital transformation partner with a strong margin profile and recurring revenue from enterprise clients.", "3,820 – 3,890", "3,200 – 4,100", "₹ 14.0L cr" },
            new[] { "INFY", "Infosys", "IT", "1520", "Large-cap IT with broad digital, cloud, and BPO exposure and steady free cash flow generation.", "1,500 – 1,535", "1,300 – 1,560", "₹ 6.2L cr" },
            new[] { "RELIANCE", "Reliance Industries", "Energy", "2380", "Conglomerate spanning O2C, retail, and digital; refining and petrochemicals still anchor core earnings.", "2,360 – 2,395", "1,200 – 2,500", "₹ 16.0L cr" },
            new[] { "HDFCBANK", "HDFC Bank", "Banks", "1620", "Top private bank with strong retail and SME franchise, improving deposit mix, and technology-led cost ratios.", "1,605 – 1,635", "1,450 – 1,700", "₹ 12.3L cr" },
            new[] { "ICICIBANK", "ICICI Bank", "Banks", "1180", "Retail-focused private bank with improving asset quality, digital acquisition, and fee income share.", "1,170 – 1,200", "1,050 – 1,300", "₹ 8.4L cr" },
            new[] { "SBIN", "State Bank of India", "Banks", "780", "Largest public sector bank, diversified loan book, and improving NPA and provision metrics.", "770 – 790", "680 – 860", "₹ 6.9L cr" },
            new[] { "BHARTIARTL", "Bharti Airtel", "Telecom", "1280", "Pan-India telecom and broadband with focus on ARPU, fiber, and enterprise connectivity.", "1,265 – 1,295", "1,000 – 1,450", "₹ 7.1L cr" },
            new[] { "LT", "Larsen & Toubro", "Infra", "3520", "Diversified EPC, defense, and hi-tech with large order inflow in domestic infrastructure and hydrocarbon.", "3,480 – 3,540", "3,200 – 3,900", "₹ 4.8L cr" },
            new[] { "ITC", "ITC", "FMCG", "450", "Tobacco-led cash flows with growing FMCG, hotels, and agri businesses; balance sheet remains conservative.", "445 – 455", "400 – 520", "₹ 5.5L cr" },
            new[] { "HINDUNILVR", "Hindustan Unilever", "FMCG", "2480", "Branded home and personal care with deep rural distribution; premiumization remains a long-term theme.", "2,450 – 2,500", "2,200 – 2,800", "₹ 5.8L cr" },
            new[] { "WIPRO", "Wipro", "IT", "520", "IT services and consulting with a growing cloud and BFSI share; focus on large deal re-platforming.", "512 – 528", "450 – 580", "₹ 1.0L cr" },
            new[] { "HCLTECH", "HCL Technologies", "IT", "1620", "Software, infrastructure, and engineering services; healthy margins and a diversified vertical mix.", "1,600 – 1,635", "1,500 – 1,800", "₹ 4.3L cr" },
            new[] { "AXISBANK", "Axis Bank", "Banks", "1150", "Private bank with growing retail, cards, and SME; asset quality in line with top-tier peers.", "1,135 – 1,170", "980 – 1,250", "₹ 3.5L cr" },
            new[] { "KOTAKBANK", "Kotak Bank", "Banks", "1780", "High-quality bank with a strong CASA profile and cross-sell across wealth and broking (mock data).", "1,760 – 1,800", "1,600 – 1,900", "₹ 3.5L cr" },
            new[] { "SUNPHARMA", "Sun Pharmaceutical", "Pharma", "1680", "Global generic and specialty portfolio with U.S. and emerging-market exposure; R&D and biosimilars in focus.", "1,660 – 1,695", "1,400 – 1,720", "₹ 4.0L cr" },
            new[] { "MARUTI", "Maruti Suzuki", "Auto", "12400", "Market leader in passenger vehicles in India; mix shift toward SUVs and higher trims supports margins.", "12,300 – 12,500", "10,500 – 12,800", "₹ 3.6L cr" },
            new[] { "TATAMOTORS", "Tata Motors", "Auto", "980", "JLR and domestic commercial vehicles; EV and CNG lineups; cyclical with macro sensitivity.", "970 – 995", "650 – 1,050", "₹ 3.2L cr" },
            new[] { "ONGC", "ONGC", "Energy", "260", "Upstream oil and gas producer; earnings tied to crude and domestic production volumes.", "256 – 264", "220 – 280", "₹ 1.0L cr" },
            new[] { "NTPC", "NTPC", "Power", "380", "Largest power generator in India; steady regulated returns and growth in RE (mock).", "375 – 385", "320 – 400", "₹ 2.0L cr" },
            new[] { "POWERGRID", "Power Grid", "Power", "280", "Central transmission utility with long visible regulated cash flows and capex in national grid.", "276 – 284", "240 – 290", "₹ 2.0L cr" },
        };
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var r in rows)
        {
            yield return new ExploreStock
            {
                Symbol = r[0],
                Name = r[1],
                Sector = r[2],
                LastPrice = decimal.Parse(r[3], inv),
                About = r[4],
                DayRangeText = r[5],
                Week52RangeText = r[6],
                MarketCapText = r[7]
            };
        }
    }
}
