namespace DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

/// <summary>
/// One bar, as an <see cref="IBarSource"/> gives it: plain data, not the domain's bar.
/// </summary>
/// <param name="Time">The time the bar's period starts.</param>
/// <param name="Open">The first price of the period.</param>
/// <param name="High">The highest price of the period.</param>
/// <param name="Low">The lowest price of the period.</param>
/// <param name="Close">The last price of the period.</param>
/// <param name="TickVolume">
/// The number of ticks of the period, each one a change of the price, or <c>null</c> if the data does not record it.
/// </param>
/// <param name="RealVolume">
/// The volume traded over the period, in the unit the data counts it in, such as lots or contracts, or <c>null</c> if
/// the data does not record it.
/// </param>
/// <param name="Spread">
/// The difference between the ask and the bid prices over the period, in the unit of the prices, as the data measures
/// it, or <c>null</c> if the data does not record it.
/// </param>
public sealed record BarDto(
	DateTime Time,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close,
	long? TickVolume,
	long? RealVolume,
	decimal? Spread);