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
	TimeframeMismatch
}