namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// One bar of a MetaTrader export, as its line holds it.
/// </summary>
/// <param name="Time">
/// The time the bar starts, as the line writes it, on the clock of the export, which it does not record: usually that
/// of the broker's server.
/// </param>
/// <param name="Open">The first price of the bar.</param>
/// <param name="High">The highest price of the bar.</param>
/// <param name="Low">The lowest price of the bar.</param>
/// <param name="Close">The last price of the bar.</param>
/// <param name="TickVolume">
/// The number of ticks of the bar, or <c>null</c> when the export has no such column or the line leaves it blank.
/// </param>
/// <param name="RealVolume">
/// The volume traded over the bar, or <c>null</c> when the export has no such column or the line leaves it blank.
/// </param>
/// <param name="Spread">
/// The spread of the bar, in points, or <c>null</c> when the export has no such column or the line leaves it blank.
/// </param>
public sealed record MetaTraderRecord(
	DateTime Time,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close,
	long? TickVolume,
	long? RealVolume,
	long? Spread);