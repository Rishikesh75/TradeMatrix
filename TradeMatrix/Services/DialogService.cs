using System.Windows;
using TradeMatrix.Models;
using TradeMatrix.ViewModels;
using TradeMatrix.Views;

namespace TradeMatrix.Services;

public sealed class DialogService : IDialogService
{
    private readonly IPortfolioService _portfolio;

    public DialogService(IPortfolioService portfolio) => _portfolio = portfolio;

    public bool? ShowEditStock(
        StockHolding? existing,
        string? prefillSymbol = null,
        decimal? prefillCurrentPrice = null,
        decimal? prefillBuyPrice = null)
    {
        var window = new EditStockWindow();
        var vm = new EditStockViewModel(existing, _portfolio, ok =>
        {
            window.DialogResult = ok;
            window.Close();
        }, prefillSymbol, prefillCurrentPrice, prefillBuyPrice);
        window.DataContext = vm;
        if (Application.Current.MainWindow is Window owner)
            window.Owner = owner;
        return window.ShowDialog();
    }
}
