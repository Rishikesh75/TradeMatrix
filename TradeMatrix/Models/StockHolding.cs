using CommunityToolkit.Mvvm.ComponentModel;

namespace TradeMatrix.Models;

public partial class StockHolding : ObservableObject
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CostBasis))]
    [NotifyPropertyChangedFor(nameof(MarketValue))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnL))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnLPercent))]
    private string symbol = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CostBasis))]
    [NotifyPropertyChangedFor(nameof(MarketValue))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnL))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnLPercent))]
    private int quantity;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CostBasis))]
    [NotifyPropertyChangedFor(nameof(MarketValue))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnL))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnLPercent))]
    private decimal buyPrice;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MarketValue))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnL))]
    [NotifyPropertyChangedFor(nameof(UnrealizedPnLPercent))]
    private decimal currentPrice;

    public decimal CostBasis => Quantity * BuyPrice;

    public decimal MarketValue => Quantity * CurrentPrice;

    public decimal UnrealizedPnL => MarketValue - CostBasis;

    public decimal UnrealizedPnLPercent => CostBasis == 0 ? 0 : UnrealizedPnL / CostBasis * 100m;

    public StockHolding Clone() => new()
    {
        Id = Id,
        Symbol = Symbol,
        Quantity = Quantity,
        BuyPrice = BuyPrice,
        CurrentPrice = CurrentPrice
    };
}
