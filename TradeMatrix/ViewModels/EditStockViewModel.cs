using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TradeMatrix.Models;
using TradeMatrix.Services;

namespace TradeMatrix.ViewModels;

public partial class EditStockViewModel : ObservableObject
{
    private readonly StockHolding? _existing;
    private readonly IPortfolioService _portfolio;
    private readonly Action<bool?> _finish;

    [ObservableProperty]
    private string _symbol = string.Empty;

    [ObservableProperty]
    private int _quantity = 1;

    [ObservableProperty]
    private decimal _buyPrice;

    [ObservableProperty]
    private decimal _currentPrice;

    public string Title => _existing is null ? "Add holding" : "Edit holding";

    public EditStockViewModel(
        StockHolding? existing,
        IPortfolioService portfolio,
        Action<bool?> finish,
        string? prefillSymbol = null,
        decimal? prefillCurrentPrice = null,
        decimal? prefillBuyPrice = null)
    {
        _existing = existing;
        _portfolio = portfolio;
        _finish = finish;

        if (existing is not null)
        {
            Symbol = existing.Symbol;
            Quantity = existing.Quantity;
            BuyPrice = existing.BuyPrice;
            CurrentPrice = existing.CurrentPrice;
        }
        else if (!string.IsNullOrWhiteSpace(prefillSymbol))
        {
            Symbol = prefillSymbol.Trim().ToUpperInvariant();
            if (prefillCurrentPrice is decimal c)
            {
                CurrentPrice = c;
                BuyPrice = prefillBuyPrice ?? c;
            }
            else if (prefillBuyPrice is decimal b)
                BuyPrice = b;
        }
    }

    [RelayCommand]
    private void Save()
    {
        var symbol = Symbol.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(symbol) || Quantity <= 0 || BuyPrice < 0 || CurrentPrice < 0)
            return;

        if (_existing is null)
        {
            _portfolio.Add(new StockHolding
            {
                Symbol = symbol,
                Quantity = Quantity,
                BuyPrice = BuyPrice,
                CurrentPrice = CurrentPrice
            });
        }
        else
        {
            _portfolio.Update(new StockHolding
            {
                Id = _existing.Id,
                Symbol = symbol,
                Quantity = Quantity,
                BuyPrice = BuyPrice,
                CurrentPrice = CurrentPrice
            });
        }

        _finish(true);
    }

    [RelayCommand]
    private void Cancel() => _finish(false);
}
