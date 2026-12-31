namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// Why an <see cref="IBarStore"/> could not save bars as historical data at a location.
/// </summary>
public enum SaveBarsFailure
{
	/// <summary>
	/// The location is not one the store saves its format at, such as the path of a file its format does not name
	/// so, from which it would not read the bars back.
	/// </summary>
	UnknownFormat,

	/// <summary>
	/// There is something at the location already, which the store does not replace, or data the bars saved there
	/// would be read with, such as the other side of the same prices.
	/// </summary>
	AlreadyExists,

	/// <summary>
	/// The location holds the bars of a period, as a file named after it does, and the time of one of the bars is
	/// outside it.
	/// </summary>
	BarOutsidePeriod,

	/// <summary>
	/// The time of one of the bars is one the format cannot write so as to read it back: the clock it writes the times
	/// on reads that time for two instants, as when daylight saving time ends.
	/// </summary>
	AmbiguousTime,

	/// <summary>
	/// The location names a timeframe, as a file named after the length of its bars does, and the bars are of another
	/// one, so that they would be read back as bars of the wrong length.
	/// </summary>
	TimeframeMismatch,

	/// <summary>
	/// The store does not save its format on the clock asked for, such as a format whose times are in UTC, which is
	/// written on no other clock.
	/// </summary>
	UnsupportedClock,

	/// <summary>
	/// The store does not save its format without a clock, since its format has no clock of its own, as MetaTrader's
	/// exports, which are on the clock of the broker's server, do not.
	/// </summary>
	ClockRequired,

	/// <summary>
	/// The format counts its spreads in points, as MetaTrader's exports do, its point being the tick of the broker, one
	/// of the bars has a spread, and the conventions give no tick size to count it in.
	/// </summary>
	TickSizeRequired
}