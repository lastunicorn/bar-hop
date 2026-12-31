namespace DustInTheWind.BarHop.UseCases.ExportBars;

/// <summary>
/// Why the bars could not be saved at the output location: the failures of the bar store, in the words of
/// <see cref="ExportBarsUseCase"/>, so that its callers do not depend on the port.
/// </summary>
public enum BarsNotSavedReason
{
	/// <summary>
	/// The location is not one the bar store saves its format at, from which it would not read the bars back.
	/// </summary>
	UnknownFormat,

	/// <summary>
	/// There is something at the location already, or data beside it that the bars would be read with.
	/// </summary>
	AlreadyExists,

	/// <summary>
	/// The location holds the bars of a period, as a file named after it does, and one of the bars is outside it.
	/// </summary>
	BarOutsidePeriod,

	/// <summary>
	/// The time of one of the bars is one the format cannot write so as to read it back, its clock reading that time for
	/// two instants, as when daylight saving time ends.
	/// </summary>
	AmbiguousTime,

	/// <summary>
	/// The location names another timeframe than the one of the bars, which would be read back as bars of the wrong
	/// length.
	/// </summary>
	TimeframeMismatch,

	/// <summary>
	/// The bar store of the output format does not save its data on the clock asked for, such as a format whose times
	/// are in UTC.
	/// </summary>
	UnsupportedClock,

	/// <summary>
	/// The bar store of the output format does not save its data without a clock, since the format has none of its own,
	/// as MetaTrader's exports, on the clock of the broker's server, do not.
	/// </summary>
	ClockRequired,

	/// <summary>
	/// The output format counts its spreads in points, as MetaTrader's exports do, MetaTrader's name for the tick, some
	/// bar has a spread, and the tick of the data is not known: none was given, and the data reports none.
	/// </summary>
	TickSizeRequired
}