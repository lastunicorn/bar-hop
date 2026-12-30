namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// How historical data writes what its format does not record, which the request reading or saving it tells the
/// <see cref="IBarStore"/>, as two brokers' exports of one format differ: the clock of its times, and the size of the
/// points its spreads are counted in.
/// </summary>
/// <param name="Clock">
/// The clock the data writes the times of its bars on, which the store takes them to UTC from, or from UTC to, or
/// <c>null</c> for the format's own clock, such as UTC for Dukascopy's exports, which a format without one, such as
/// MetaTrader's, whose exports are on the clock of the broker's server, does not read or save on.
/// </param>
public sealed record DataConventions(TimeZoneInfo? Clock)
{
	/// <summary>
	/// The format's own conventions: its own clock, and no point size.
	/// </summary>
	public static DataConventions None { get; } = new((TimeZoneInfo?)null);

	/// <summary>
	/// The size of a point, in the unit of the prices, for a format counting its spreads in points, such as MetaTrader's,
	/// whose point is the smallest change of the price at the broker, as <c>0.00001</c> for EURUSD, so that the store
	/// gives the spreads in the unit of the prices, or saves them in points, or <c>null</c> when it is not known, which
	/// such a format does not read or save spreads without. A property rather than a parameter, so that a store built
	/// against the conventions without it still runs.
	/// </summary>
	public decimal? PointSize { get; init; }
}