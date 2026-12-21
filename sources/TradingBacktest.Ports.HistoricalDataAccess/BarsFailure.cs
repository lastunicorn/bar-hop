namespace DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

/// <summary>
/// Why an <see cref="IBarSource"/> could not read the bars of the historical data at a location.
/// </summary>
public enum BarsFailure
{
	/// <summary>
	/// There is nothing at the location.
	/// </summary>
	NotFound,

	/// <summary>
	/// Nothing at the location is in a format the source reads, such as a file of another format, or a folder holding
	/// none of its format.
	/// </summary>
	UnknownFormat
}