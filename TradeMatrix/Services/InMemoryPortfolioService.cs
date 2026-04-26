using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using TradeMatrix.Models;

namespace TradeMatrix.Services;

public sealed class InMemoryPortfolioService : IPortfolioService
{
    public ObservableCollection<StockHolding> Holdings { get; } = new();

    private decimal _cashBalance = 100_000m;

    public decimal CashBalance
    {
        get => _cashBalance;
        set
        {
            if (_cashBalance == value) return;
            _cashBalance = value;
            HoldingsChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? HoldingsChanged;

    public InMemoryPortfolioService()
    {
        Holdings.CollectionChanged += OnHoldingsCollectionChanged;
        SeedSampleData();
    }

    private void OnHoldingsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.OldItems is not null)
        {
            foreach (StockHolding h in e.OldItems)
                h.PropertyChanged -= OnHoldingPropertyChanged;
        }

        if (e.NewItems is not null)
        {
            foreach (StockHolding h in e.NewItems)
                h.PropertyChanged += OnHoldingPropertyChanged;
        }

        HoldingsChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnHoldingPropertyChanged(object? sender, PropertyChangedEventArgs e) =>
        HoldingsChanged?.Invoke(this, EventArgs.Empty);

    private void SeedSampleData()
    {
        Holdings.Add(new StockHolding
        {
            Symbol = "TCS",
            Quantity = 10,
            BuyPrice = 3500m,
            CurrentPrice = 3650m
        });
        Holdings.Add(new StockHolding
        {
            Symbol = "RELIANCE",
            Quantity = 5,
            BuyPrice = 2400m,
            CurrentPrice = 2380m
        });
    }

    public void Add(StockHolding holding)
    {
        if (holding.Id == Guid.Empty)
            holding.Id = Guid.NewGuid();
        Holdings.Add(holding);
    }

    public void Update(StockHolding holding)
    {
        var existing = GetById(holding.Id);
        if (existing is null) return;

        existing.Symbol = holding.Symbol;
        existing.Quantity = holding.Quantity;
        existing.BuyPrice = holding.BuyPrice;
        existing.CurrentPrice = holding.CurrentPrice;
    }

    public bool Remove(Guid id)
    {
        var existing = GetById(id);
        if (existing is null) return false;
        existing.PropertyChanged -= OnHoldingPropertyChanged;
        return Holdings.Remove(existing);
    }

    public StockHolding? GetById(Guid id) =>
        Holdings.FirstOrDefault(h => h.Id == id);
}
