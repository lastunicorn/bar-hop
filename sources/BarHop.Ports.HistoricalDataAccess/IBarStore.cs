namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// Where the historical bars a backtest runs on are kept: they are read from it, and bars are saved to it as
/// historical data, in its format, so that they are read back.
/// </summary>
/// <remarks>
/// The stores are plug-ins, which may be built apart from the application, against another version of this port, and
/// are given the application's when they are loaded. A change to the port, such as a member added to this interface or
/// a parameter to the constructor of one of its records, breaks the stores built against an earlier version.
/// </remarks>
public interface IBarStore
{
	/// <summary>
	/// Gives the bars of the historical data at a location whose time is within an interval, synchronously. Whether
	/// there is data at the location is known at once, whatever the interval, while its bars may be read as they are
	/// enumerated, so a caller enumerates them once. They come in the order the data holds them, which is chronological
	/// for well-formed data, with the prices it records: nothing is sorted, deduplicated or repaired, so the data's own
	/// anomalies reach the caller, and each bar is kept or left out by its own time, wherever it is in the data. The
	/// times are in UTC, taken from the clock the conventions name, or from the format's own. A volume or a spread the
	/// data does not record is <c>null</c>, and a spread is in the unit of the prices, taken from points with the tick
	/// size of the conventions for data counting its spreads in points, MetaTrader's name for the tick. Data without bars
	/// in the interval gives none. The instrument the data is of is given as the data names it, as a file name does, or
	/// not at all when the data does not name it, and data naming several is not read. So is the timeframe of its bars,
	/// their length: it is given as the data names it, without checking that the bars are that long, or not at all when
	/// the data does not name one, or names one without a fixed length, such as a month, and data naming several is not
	/// read. The tick its prices are quoted in is given too: the one the store knows of the data, such as the tick its
	/// format quotes the instrument in, even when the conventions give another, which the store never refuses, or, when
	/// it knows none, the one the conventions give, or none when they give none. Like whether there is data, all three
	/// are known at once, whatever the interval.
	/// </summary>
	/// <param name="location">
	/// Where the data is, in the form the store understands: the path of a file or a folder, a table, the key of a data
	/// set. How to reach the place holding it, such as a database's connection string, is the store's own
	/// configuration.
	/// </param>
	/// <param name="interval">
	/// The interval the time of each bar given is within, or <see cref="TimeInterval.Unbounded"/> for every bar. The
	/// store may skip, unread, the data it knows to be outside it.
	/// </param>
	/// <param name="conventions">
	/// How the data writes what its format does not record: the clock of its times and the size of its tick, which a
	/// format counting its spreads in points counts them in, or <see cref="DataConventions.None"/> for the format's own
	/// clock, without a tick size.
	/// </param>
	/// <returns>
	/// The bars, as plain data, for the caller to turn into the domain's bars, with the instrument and the timeframe the
	/// data names, and the tick it is quoted in, or why there are none: nothing at the location, nothing there in a
	/// format the store reads, data naming several instruments, or several timeframes, a clock the store does not read
	/// its format on, no clock for a format without one of its own, or no tick size for data counting its spreads in
	/// points.
	/// </returns>
	/// <exception cref="InvalidDataException">
	/// While the bars are enumerated: the data turned out to be malformed, which is not an expected failure, as is a
	/// time the clock of the data skips, or reads twice, when daylight saving time starts or ends.
	/// </exception>
	BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions);

	/// <summary>
	/// Saves bars as historical data at a location where there is nothing yet, in the store's format, synchronously,
	/// so that <see cref="GetBars"/> gives them back from it, in the order given, but for the volumes and the spreads
	/// the format does not record, which are not saved. The bars are enumerated once, as they are saved, so that they
	/// need not all be in memory. When they cannot all be saved, or their enumeration throws, nothing is left at the
	/// location. A location that names a timeframe, as a file named after the length of its bars does, holds bars of
	/// that timeframe only, so that the data names it truly, and <see cref="GetBars"/> gives it back.
	/// </summary>
	/// <param name="location">
	/// Where to save the data, in the form the store understands, as for <see cref="GetBars"/>. The folders of a path
	/// that do not exist yet are created.
	/// </param>
	/// <param name="timeframe">
	/// The length of the bars, which a location naming a timeframe must name, or <c>null</c> when it is not known, which
	/// any location takes, giving the bars back with the timeframe it names, if any.
	/// </param>
	/// <param name="bars">The bars, as plain data, which the caller made from the domain's bars.</param>
	/// <param name="conventions">
	/// How to write what the format does not record: the clock to write the times on, so that <see cref="GetBars"/>
	/// given that clock reads them back, and the size of the tick to count the spreads in, for a format counting them in
	/// points, or <see cref="DataConventions.None"/> for the format's own clock, without a tick size.
	/// </param>
	/// <returns>
	/// The number of bars saved, or why they were not: a clock the store does not save its format on, no clock for a
	/// format without one of its own, a location the store does not save its format at, one naming another timeframe
	/// than the bars', something there already, a bar the location or the format cannot hold, or a bar with a spread
	/// and no tick size to count it in, for a format counting its spreads in points.
	/// </returns>
	/// <exception cref="IOException">The data could not be written, as on a full disk.</exception>
	SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars, DataConventions conventions);
}