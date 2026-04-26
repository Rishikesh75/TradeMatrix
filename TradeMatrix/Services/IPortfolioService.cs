using System.Collections.ObjectModel;
using TradeMatrix.Models;

namespace TradeMatrix.Services;

public interface IPortfolioService
{
    ObservableCollection<StockHolding> Holdings { get; }

    decimal CashBalance { get; set; }

    event EventHandler? HoldingsChanged;

    void Add(StockHolding holding);

    void Update(StockHolding holding);

    bool Remove(Guid id);

    StockHolding? GetById(Guid id);
}
