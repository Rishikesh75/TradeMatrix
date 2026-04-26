namespace TradeMatrix.Services;

/// <summary>
/// Published brokerage knobs — edit here to keep schedule text and calculator aligned.
/// </summary>
public static class BrokerageSchedule
{
    /// <summary>Equity delivery: percent of turnover (0 = zero brokerage).</summary>
    public const decimal DeliveryPercentOfTurnover = 0m;

    public const decimal DeliveryMinimumPerOrder = 0m;

    /// <summary>Intraday: percent of turnover (e.g. 0.03 = 0.03%).</summary>
    public const decimal IntradayPercentOfTurnover = 0.03m;

    /// <summary>Intraday: brokerage is the lesser of percent-based amount and this cap (₹ per order).</summary>
    public const decimal IntradayCapPerOrder = 20m;

    public static string SummaryText =>
        "Brokerage (equity)\n" +
        "• Delivery: ₹0 brokerage on executed equity delivery trades.\n" +
        "• Intraday: ₹20 or 0.03% of turnover per executed order, whichever is lower.\n\n" +
        "Other statutory and exchange charges (STT, stamp duty, GST, etc.) apply as per regulations and are billed separately.";
}
