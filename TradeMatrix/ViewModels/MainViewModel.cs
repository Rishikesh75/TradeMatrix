using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using TradeMatrix.Models;
using TradeMatrix.Services;

namespace TradeMatrix.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDialogService _dialogs;
    private readonly StocksViewModel _stocksVm;
    private readonly FnoViewModel _fnoVm;
    private readonly FixedDepositsViewModel _fixedDepositsVm;
    private readonly MutualFundsViewModel _mutualFundsVm;
    private readonly BlogsViewModel _blogsVm;
    private readonly FeedViewModel _feedVm;

    [ObservableProperty]
    private object? _currentViewModel;

    [ObservableProperty]
    private bool _isAuthenticated;

    [ObservableProperty]
    private bool _isProfileDrawerOpen;

    [ObservableProperty]
    private string _displayName = "Demo User";

    [ObservableProperty]
    private string _accountId = "TM-102938";

    [ObservableProperty]
    private string _accountEmail = "you@example.com";

    [ObservableProperty]
    private string _newBankName = string.Empty;

    [ObservableProperty]
    private string _newBankLast4 = string.Empty;

    [ObservableProperty]
    private BrokerageSegment _brokerageSegment = BrokerageSegment.Delivery;

    [ObservableProperty]
    private string _brokerageTurnoverInput = string.Empty;

    [ObservableProperty]
    private string _estimatedBrokerageDisplay = "—";

    [ObservableProperty]
    private string _brokerageCalculationNote = string.Empty;

    public ObservableCollection<BankLink> Banks { get; } = new();

    public IReadOnlyList<BrokerageSegment> BrokerageSegmentOptions { get; } =
        new[] { BrokerageSegment.Delivery, BrokerageSegment.Intraday };

    public string BrokerageScheduleSummary => BrokerageSchedule.SummaryText;

    public string AboutBlurb =>
        "TradeMatrix is a portfolio workspace for tracking holdings and exploring charges. Rates shown are illustrative — confirm with your broker before trading.";

    public MainViewModel(IPortfolioService portfolio, IDialogService dialogs, IWatchlistService watchlist)
    {
        _dialogs = dialogs;
        _stocksVm = new StocksViewModel(portfolio, dialogs, watchlist);
        _fnoVm = new FnoViewModel(watchlist);
        _fixedDepositsVm = new FixedDepositsViewModel();
        _mutualFundsVm = new MutualFundsViewModel(watchlist);
        _blogsVm = new BlogsViewModel();
        _feedVm = new FeedViewModel();
        CurrentViewModel = new LoginViewModel(CompleteLogin);
    }

    private void CompleteLogin()
    {
        IsAuthenticated = true;
        CurrentViewModel = _stocksVm;
    }

    partial void OnBrokerageSegmentChanged(BrokerageSegment value) => RefreshBrokerage();

    partial void OnBrokerageTurnoverInputChanged(string value) => RefreshBrokerage();

    partial void OnIsProfileDrawerOpenChanged(bool value)
    {
        if (!value)
            return;
        RefreshBrokerage();
    }

    private void RefreshBrokerage()
    {
        var text = BrokerageTurnoverInput.Trim();
        if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out var turnover)
            && !decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out turnover))
        {
            EstimatedBrokerageDisplay = string.IsNullOrWhiteSpace(BrokerageTurnoverInput) ? "—" : "Invalid amount";
            BrokerageCalculationNote = string.Empty;
            return;
        }

        var (amount, note) = BrokerageCalculator.Compute(BrokerageSegment, turnover);
        EstimatedBrokerageDisplay = amount.ToString("C", CultureInfo.CurrentCulture);
        BrokerageCalculationNote = note;
    }

    [RelayCommand]
    private void ToggleProfileDrawer() => IsProfileDrawerOpen = !IsProfileDrawerOpen;

    [RelayCommand]
    private void CloseProfileDrawer() => IsProfileDrawerOpen = false;

    [RelayCommand]
    private void ShowStocks() => CurrentViewModel = _stocksVm;

    [RelayCommand]
    private void ShowFno() => CurrentViewModel = _fnoVm;

    [RelayCommand]
    private void ShowFixedDeposits() => CurrentViewModel = _fixedDepositsVm;

    [RelayCommand]
    private void ShowMutualFunds() => CurrentViewModel = _mutualFundsVm;

    [RelayCommand]
    private void ShowBlogs() => CurrentViewModel = _blogsVm;

    [RelayCommand]
    private void ShowFeed() => CurrentViewModel = _feedVm;

    [RelayCommand]
    private void Logout()
    {
        IsProfileDrawerOpen = false;
        IsAuthenticated = false;
        CurrentViewModel = new LoginViewModel(CompleteLogin);
    }

    [RelayCommand]
    private void AddMoney() =>
        MessageBox.Show(
            "Add money will connect to your funding flow when available.",
            "TradeMatrix",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

    [RelayCommand]
    private void AddBank()
    {
        var name = NewBankName.Trim();
        if (name.Length == 0)
        {
            MessageBox.Show("Enter a bank name.", "TradeMatrix", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var last = NewBankLast4.Trim();
        if (last.Length != 4 || !last.All(char.IsDigit))
        {
            MessageBox.Show("Enter exactly 4 digits for the account last four.", "TradeMatrix", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        Banks.Add(new BankLink
        {
            BankName = name,
            AccountMask = "****" + last,
            AutopayEnabled = false
        });
        NewBankName = string.Empty;
        NewBankLast4 = string.Empty;
    }

    [RelayCommand]
    private void EmailSupport()
    {
        try
        {
            Process.Start(new ProcessStartInfo("mailto:support@tradematrix.example") { UseShellExecute = true });
        }
        catch
        {
            MessageBox.Show("support@tradematrix.example", "Email us", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    [RelayCommand]
    private void CallSupport()
    {
        try
        {
            Process.Start(new ProcessStartInfo("tel:+18005550199") { UseShellExecute = true });
        }
        catch
        {
            MessageBox.Show("+1 (800) 555-0199", "Call us", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    [RelayCommand]
    private void ChatWithUs() =>
        MessageBox.Show(
            "Live chat will open in a browser or embedded widget when connected.",
            "Chat with us",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

    [RelayCommand]
    private void OpenFaqs() =>
        MessageBox.Show(
            "• How do I add holdings? Use Stocks → Add.\n" +
            "• Blogs and Feed are in-app: search and publish blogs, or open Feed for reel-style cards.\n" +
            "• Stocks, F&O, and Mutual funds use Explore / positions or Dashboard / watchlists in-memory (demo).\n" +
            "• Fixed deposits remains a simple placeholder page.\n" +
            "• Are charges final? Calculator shows brokerage only; statutory charges are extra.\n" +
            "• Where is my data stored? This demo uses in-memory storage.",
            "FAQs",
            MessageBoxButton.OK,
            MessageBoxImage.Information);

    [RelayCommand]
    private void TaxReports() =>
        MessageBox.Show("Tax reports export is not wired up yet.", "Reports", MessageBoxButton.OK, MessageBoxImage.Information);

    [RelayCommand]
    private void AccountStatements() =>
        MessageBox.Show("Account statements are not wired up yet.", "Statements", MessageBoxButton.OK, MessageBoxImage.Information);
}
