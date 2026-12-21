namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// One bar of historical data: a read model, one row of the bars list.
/// </summary>
/// <param name="Time">The time the bar's period starts.</param>
/// <param name="Open">The first price of the period.</param>
/// <param name="High">The highest price of the period.</param>
/// <param name="Low">The lowest price of the period.</param>
/// <param name="Close">The last price of the period.</param>
/// <param name="TickVolume">The number of ticks of the period, or <c>null</c> if the data does not record it.</param>
/// <param name="RealVolume">The volume traded over the period, or <c>null</c> if the data does not record it.</param>
/// <param name="Spread">
/// The difference between the ask and the bid prices over the period, in the unit of the prices, or <c>null</c> if the
/// data does not record it.
/// </param>
public sealed record BarRow(
	DateTime Time,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close,
	long? TickVolume,
	long? RealVolume,
	decimal? Spread);