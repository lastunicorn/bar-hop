namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Why the bars of the historical data at a location could not be read: the failures of the bar store, in the words of
/// the use cases, so that their callers do not depend on the port.
/// </summary>
public enum BarsNotReadReason
{
	/// <summary>
	/// There is nothing at the location.
	/// </summary>
	NotFound,

	/// <summary>
	/// Nothing at the location is in a format the bar store reads.
	/// </summary>
	UnknownFormat,

	/// <summary>
	/// The data at the location names several instruments, whose bars do not make one series.
	/// </summary>
	SeveralInstruments,

	/// <summary>
	/// The data at the location names several timeframes, whose bars do not make one series.
	/// </summary>
	SeveralTimeframes,

	/// <summary>
	/// The store of the format does not read its data on the clock asked for, such as a format whose times are in UTC.
	/// </summary>
	UnsupportedClock,

	/// <summary>
	/// The store of the format does not read its data without a clock, since the format has none of its own, as
	/// MetaTrader's exports, on the clock of the broker's server, do not.
	/// </summary>
	ClockRequired,

	/// <summary>
	/// The data counts its spreads in points, as MetaTrader's exports do, MetaTrader's name for the tick, which it does
	/// not record, and no tick size was given.
	/// </summary>
	TickSizeRequired
}