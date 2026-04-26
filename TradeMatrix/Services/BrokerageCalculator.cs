using TradeMatrix.Models;

namespace TradeMatrix.Services;

public static class BrokerageCalculator
{
    public static (decimal Brokerage, string Note) Compute(BrokerageSegment segment, decimal turnover)
    {
        if (turnover < 0m)
            turnover = 0m;

        return segment switch
        {
            BrokerageSegment.Delivery => ComputeDelivery(turnover),
            BrokerageSegment.Intraday => ComputeIntraday(turnover),
            _ => (0m, string.Empty)
        };
    }

    private static (decimal, string) ComputeDelivery(decimal turnover)
    {
        var pct = BrokerageSchedule.DeliveryPercentOfTurnover;
        var min = BrokerageSchedule.DeliveryMinimumPerOrder;
        var fromPct = turnover * pct / 100m;
        var brokerage = Math.Max(fromPct, min);
        if (pct == 0m && min == 0m)
            return (0m, "Delivery: published schedule is ₹0 brokerage.");
        return (brokerage, $"Delivery: max({pct:F3}% of turnover, ₹{min:F2} minimum).");
    }

    private static (decimal, string) ComputeIntraday(decimal turnover)
    {
        var pct = BrokerageSchedule.IntradayPercentOfTurnover;
        var cap = BrokerageSchedule.IntradayCapPerOrder;
        var fromPct = turnover * pct / 100m;
        var brokerage = Math.Min(fromPct, cap);
        var note = $"Intraday: lesser of {pct:F3}% of turnover (₹{fromPct:F2}) and ₹{cap:F2} cap → ₹{brokerage:F2}.";
        return (brokerage, note);
    }
}
