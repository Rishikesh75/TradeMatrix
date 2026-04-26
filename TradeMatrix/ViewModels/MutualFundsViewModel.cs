using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;
using TradeMatrix.Services;

namespace TradeMatrix.ViewModels;

public partial class MutualFundsViewModel : ObservableObject
{
    private readonly IWatchlistService _watchlist;

    public ObservableCollection<ExploreMfRow> ExploreSchemes { get; } = new();
    public ObservableCollection<ExploreMfRow> FilteredExplore { get; } = new();
    public ObservableCollection<WatchlistEntry> FilteredWatchlistRows { get; } = new();
    public ObservableCollection<WatchlistPickerItem> WatchlistPickers { get; } = new();
    public ObservableCollection<ExploreMfRow> SchemeChoices { get; } = new();

    [ObservableProperty]
    private int _selectedTabIndex;

    [ObservableProperty]
    private string _exploreSearch = string.Empty;

    [ObservableProperty]
    private ExploreMfRow? _selectedSchemeRow;

    [ObservableProperty]
    private WatchlistPickerItem? _selectedWatchlistPicker;

    [ObservableProperty]
    private string _newWatchlistCode = string.Empty;

    [ObservableProperty]
    private string _newListName = string.Empty;

    [ObservableProperty]
    private WatchlistEntry? _selectedWatchlistEntry;

    [ObservableProperty]
    private ExploreMfRow? _sipSelectedScheme;

    [ObservableProperty]
    private string _sipAmount = "5000";

    [ObservableProperty]
    private string _sipFrequency = "Monthly";

    public IReadOnlyList<string> SipFrequencies { get; } = new[] { "Monthly", "Fortnightly", "Weekly" };

    public string ActiveWatchlistTitle => SelectedWatchlistPicker is null
        ? "Watchlist"
        : $"Watchlist — {SelectedWatchlistPicker.Label}";

    public MutualFundsViewModel(IWatchlistService watchlist)
    {
        _watchlist = watchlist;
        foreach (var s in SeedSchemes())
        {
            ExploreSchemes.Add(s);
            SchemeChoices.Add(s);
        }

        ApplyExploreFilter();
        _watchlist.ListDefinitions.CollectionChanged += OnList;
        _watchlist.Entries.CollectionChanged += OnEnt;
        RebuildPickers();
        RefreshRows();
        if (SchemeChoices.Count > 0)
            SipSelectedScheme = SchemeChoices[0];
    }

    private void OnList(object? a, NotifyCollectionChangedEventArgs e) => RebuildPickers();
    private void OnEnt(object? a, NotifyCollectionChangedEventArgs e) => RefreshRows();

    partial void OnSelectedWatchlistPickerChanged(WatchlistPickerItem? value)
    {
        RefreshRows();
        OnPropertyChanged(nameof(ActiveWatchlistTitle));
    }

    partial void OnExploreSearchChanged(string value) => ApplyExploreFilter();

    private void RebuildPickers()
    {
        var k = SelectedWatchlistPicker?.ListId;
        WatchlistPickers.Clear();
        WatchlistPickers.Add(new WatchlistPickerItem { Label = "All watchlist", ListId = null });
        foreach (var d in _watchlist.ListsFor(WatchlistSurface.MutualFunds).OrderBy(d => d.Name))
            WatchlistPickers.Add(new WatchlistPickerItem { Label = d.Name, ListId = d.Id });
        SelectedWatchlistPicker = WatchlistPickers.FirstOrDefault(p => p.ListId == k) ?? WatchlistPickers.First();
    }

    private void RefreshRows()
    {
        FilteredWatchlistRows.Clear();
        var q = _watchlist.Entries.Where(e => e.Surface == WatchlistSurface.MutualFunds);
        if (SelectedWatchlistPicker?.ListId is Guid lid)
            q = q.Where(e => e.ListId == lid);
        foreach (var e in q.OrderByDescending(x => x.AddedAt))
            FilteredWatchlistRows.Add(e);
    }

    private void ApplyExploreFilter()
    {
        FilteredExplore.Clear();
        var q = ExploreSchemes.AsEnumerable();
        var t = ExploreSearch.Trim();
        if (t.Length > 0)
            q = q.Where(x =>
                x.SchemeName.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                x.Isin.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(t, StringComparison.OrdinalIgnoreCase));
        foreach (var r in q.OrderBy(x => x.SchemeName))
            FilteredExplore.Add(r);
    }

    private Guid TargetList() =>
        SelectedWatchlistPicker?.ListId
        ?? _watchlist.GetDefaultListId(WatchlistSurface.MutualFunds)
        ?? throw new InvalidOperationException("No list");

    [RelayCommand]
    private void AddWatch()
    {
        if (!_watchlist.AddEntry(WatchlistSurface.MutualFunds, TargetList(), NewWatchlistCode, out var err))
        {
            MessageBox.Show(err ?? "Could not add (use scheme code or ISIN).", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        NewWatchlistCode = string.Empty;
    }

    [RelayCommand]
    private void CreateList()
    {
        if (!_watchlist.AddList(WatchlistSurface.MutualFunds, NewListName, out var id))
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
        if (SelectedSchemeRow is null) return;
        if (!_watchlist.AddEntry(WatchlistSurface.MutualFunds, TargetList(), SelectedSchemeRow.Isin, out var err))
            MessageBox.Show(err ?? "Could not add.", "Watchlist", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    [RelayCommand]
    private void StartSip()
    {
        if (SipSelectedScheme is null)
        {
            MessageBox.Show("Select a scheme.", "SIP", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!decimal.TryParse(SipAmount.Trim(), out var amt) || amt <= 0)
        {
            MessageBox.Show("Enter a valid SIP amount.", "SIP", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        MessageBox.Show(
            $"SIP request queued (demo): {SipSelectedScheme.SchemeName}\nAmount: {amt:C} — {SipFrequency}",
            "Start SIP",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private static IEnumerable<ExploreMfRow> SeedSchemes()
    {
        (string n, string i, string c, string nav)[] rows =
        {
            ("Parag Parikh Flexi Cap Direct Growth", "INF879O01027", "Flexi cap", "62.4"),
            ("HDFC Mid-Cap Direct Growth", "INF179K01V48", "Mid cap", "142.1"),
            ("Axis Bluechip Direct Growth", "INF846K01A55", "Large cap", "49.2"),
            ("Nippon India Small Cap Direct Growth", "INF204K01407", "Small cap", "95.3"),
            ("ICICI Prudential Value Direct Growth", "INF109K01AA7", "Value", "201.0"),
        };
        return rows.Select(t => new ExploreMfRow
        {
            SchemeName = t.n,
            Isin = t.i,
            Category = t.c,
            Nav = decimal.Parse(t.nav, System.Globalization.CultureInfo.InvariantCulture)
        });
    }
}
