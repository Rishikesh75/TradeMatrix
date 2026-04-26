using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;
using TradeMatrix.Services;

namespace TradeMatrix.ViewModels;

public partial class FnoViewModel : ObservableObject
{
    private readonly IWatchlistService _watchlist;

    public ObservableCollection<ExploreFnoRow> ExploreRows { get; } = new();
    public ObservableCollection<ExploreFnoRow> FilteredExplore { get; } = new();
    public ObservableCollection<WatchlistEntry> FilteredWatchlistRows { get; } = new();
    public ObservableCollection<WatchlistPickerItem> WatchlistPickers { get; } = new();
    public ObservableCollection<OrderRowPlaceholder> FnoOrders { get; } = new();
    public ObservableCollection<string> FnoPositionLines { get; } = new();

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string _exploreSearch = string.Empty;

    [ObservableProperty]
    private ExploreFnoRow? _selectedExploreRow;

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

    public FnoViewModel(IWatchlistService watchlist)
    {
        _watchlist = watchlist;
        foreach (var r in SeedExploreFno())
            ExploreRows.Add(r);
        ApplyExploreFilter();
        FnoPositionLines.Add("No open F&O positions (demo).");
        _watchlist.ListDefinitions.CollectionChanged += OnListChanged;
        _watchlist.Entries.CollectionChanged += OnEntriesChanged;
        RebuildPickers();
        RefreshRows();
    }

    private void OnListChanged(object? s, NotifyCollectionChangedEventArgs e) => RebuildPickers();
    private void OnEntriesChanged(object? s, NotifyCollectionChangedEventArgs e) => RefreshRows();

    partial void OnSelectedWatchlistPickerChanged(WatchlistPickerItem? value)
    {
        RefreshRows();
        OnPropertyChanged(nameof(ActiveWatchlistTitle));
    }

    partial void OnExploreSearchChanged(string value) => ApplyExploreFilter();

    private void RebuildPickers()
    {
        var keep = SelectedWatchlistPicker?.ListId;
        WatchlistPickers.Clear();
        WatchlistPickers.Add(new WatchlistPickerItem { Label = "All watchlist", ListId = null });
        foreach (var d in _watchlist.ListsFor(WatchlistSurface.Fno).OrderBy(d => d.Name))
            WatchlistPickers.Add(new WatchlistPickerItem { Label = d.Name, ListId = d.Id });
        SelectedWatchlistPicker = WatchlistPickers.FirstOrDefault(p => p.ListId == keep) ?? WatchlistPickers.First();
    }

    private void RefreshRows()
    {
        FilteredWatchlistRows.Clear();
        var q = _watchlist.Entries.Where(e => e.Surface == WatchlistSurface.Fno);
        if (SelectedWatchlistPicker?.ListId is Guid lid)
            q = q.Where(e => e.ListId == lid);
        foreach (var e in q.OrderByDescending(x => x.AddedAt))
            FilteredWatchlistRows.Add(e);
    }

    private void ApplyExploreFilter()
    {
        FilteredExplore.Clear();
        var q = ExploreRows.AsEnumerable();
        var t = ExploreSearch.Trim();
        if (t.Length > 0)
            q = q.Where(x =>
                x.Underlying.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                x.Type.Contains(t, StringComparison.OrdinalIgnoreCase));
        foreach (var r in q.OrderBy(x => x.Underlying))
            FilteredExplore.Add(r);
    }

    private Guid TargetList() =>
        SelectedWatchlistPicker?.ListId
        ?? _watchlist.GetDefaultListId(WatchlistSurface.Fno)
        ?? throw new InvalidOperationException("No list");

    [RelayCommand]
    private void AddWatch()
    {
        if (!_watchlist.AddEntry(WatchlistSurface.Fno, TargetList(), NewWatchlistSymbol, out var err))
        {
            MessageBox.Show(err ?? "Could not add.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        NewWatchlistSymbol = string.Empty;
    }

    [RelayCommand]
    private void CreateList()
    {
        if (!_watchlist.AddList(WatchlistSurface.Fno, NewListName, out var id))
        {
            MessageBox.Show("Enter a unique list name.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        NewListName = string.Empty;
        RebuildPickers();
        SelectedWatchlistPicker = WatchlistPickers.FirstOrDefault(p => p.ListId == id);
    }

    [RelayCommand]
    private void RemoveEntry()
    {
        if (SelectedWatchlistEntry is null) return;
        _watchlist.RemoveEntry(SelectedWatchlistEntry.Id);
        SelectedWatchlistEntry = null;
    }

    [RelayCommand]
    private void AddExploreToWatch()
    {
        if (SelectedExploreRow is null) return;
        if (!_watchlist.AddEntry(WatchlistSurface.Fno, TargetList(), SelectedExploreRow.Underlying, out var err))
            MessageBox.Show(err ?? "Could not add.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private static IEnumerable<ExploreFnoRow> SeedExploreFno()
    {
        (string u, string ty, decimal p, string lot)[] data =
        {
            ("NIFTY", "Index Future", 22450, "50"),
            ("BANKNIFTY", "Index Future", 47800, "15"),
            ("FINNIFTY", "Index Future", 21300, "40"),
            ("RELIANCE", "Stock Fut", 2380, "500"),
            ("TCS", "Stock Fut", 3850, "150"),
            ("SBIN", "Stock Fut", 780, "1500")
        };
        return data.Select(t => new ExploreFnoRow
        {
            Underlying = t.u,
            Type = t.ty,
            Ltp = t.p,
            LotSize = t.lot
        });
    }
}
