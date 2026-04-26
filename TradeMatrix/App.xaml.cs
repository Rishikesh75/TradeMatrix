using System.Windows;
using TradeMatrix.Services;
using TradeMatrix.ViewModels;

namespace TradeMatrix;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var portfolio = new InMemoryPortfolioService();
        var watchlist = new InMemoryWatchlistService();
        var dialogs = new DialogService(portfolio);
        var mainVm = new MainViewModel(portfolio, dialogs, watchlist);

        var mainWindow = new MainWindow { DataContext = mainVm };
        MainWindow = mainWindow;
        mainWindow.Show();
    }
}
