namespace DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

/// <summary>
/// One bar, as an <see cref="IBarSource"/> gives it: plain data, not the domain's bar.
/// </summary>
/// <param name="Time">The time the bar's period starts.</param>
/// <param name="Open">The first price of the period.</param>
/// <param name="High">The highest price of the period.</param>
/// <param name="Low">The lowest price of the period.</param>
/// <param name="Close">The last price of the period.</param>
public sealed record BarDto(
	DateTime Time,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close);