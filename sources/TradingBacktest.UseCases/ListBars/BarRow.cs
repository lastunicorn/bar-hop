namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// One bar of historical data: a read model, one row of the bars list.
/// </summary>
/// <param name="Time">The time the bar's period starts.</param>
/// <param name="Open">The first price of the period.</param>
/// <param name="High">The highest price of the period.</param>
/// <param name="Low">The lowest price of the period.</param>
/// <param name="Close">The last price of the period.</param>
public sealed record BarRow(
	DateTime Time,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close);