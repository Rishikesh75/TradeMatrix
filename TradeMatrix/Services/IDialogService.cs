using TradeMatrix.Models;

namespace TradeMatrix.Services;

public interface IDialogService
{
    /// <param name="prefillSymbol">When <paramref name="existing"/> is null, seeds the add form.</param>
    /// <param name="prefillCurrentPrice">When <paramref name="existing"/> is null, seeds current price.</param>
    /// <param name="prefillBuyPrice">When <paramref name="existing"/> is null, seeds buy price; if null, uses <paramref name="prefillCurrentPrice"/> when set.</param>
    bool? ShowEditStock(
        StockHolding? existing,
        string? prefillSymbol = null,
        decimal? prefillCurrentPrice = null,
        decimal? prefillBuyPrice = null);
}
