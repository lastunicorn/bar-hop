namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// Why an <see cref="IBarStore"/> could not read the bars of the historical data at a location.
/// </summary>
public enum BarsFailure
{
	/// <summary>
	/// There is nothing at the location.
	/// </summary>
	NotFound,

	/// <summary>
	/// Nothing at the location is in a format the store reads, such as a file of another format, or a folder holding
	/// none of its format.
	/// </summary>
	UnknownFormat,

	/// <summary>
	/// The data at the location names several instruments, such as a folder holding the files of two, whose bars do not
	/// make one series.
	/// </summary>
	SeveralInstruments,

	/// <summary>
	/// The data at the location names several timeframes, such as a folder holding the one-minute and the five-minute
	/// bars of an instrument, whose bars do not make one series.
	/// </summary>
	SeveralTimeframes,

	/// <summary>
	/// The store does not read its format on the clock asked for, such as a format whose times are in UTC, which is
	/// read on no other clock.
	/// </summary>
	UnsupportedClock,

	/// <summary>
	/// The store does not read its format without a clock, since its format has no clock of its own, as MetaTrader's
	/// exports, which are on the clock of the broker's server, do not.
	/// </summary>
	ClockRequired,

	/// <summary>
	/// The data counts its spreads in points, as MetaTrader's exports do, its point being the tick of the broker, which
	/// it does not record, and the conventions give no tick size to take them to the unit of the prices.
	/// </summary>
	TickSizeRequired
}