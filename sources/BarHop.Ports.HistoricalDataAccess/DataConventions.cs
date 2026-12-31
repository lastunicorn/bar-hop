namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// How historical data writes what its format does not record, which the request reading or saving it tells the
/// <see cref="IBarStore"/>, as two brokers' exports of one format differ: the clock of its times, and the size of the
/// tick its prices are quoted in.
/// </summary>
/// <param name="Clock">
/// The clock the data writes the times of its bars on, which the store takes them to UTC from, or from UTC to, or
/// <c>null</c> for the format's own clock, such as UTC for Dukascopy's exports, which a format without one, such as
/// MetaTrader's, whose exports are on the clock of the broker's server, does not read or save on.
/// </param>
public sealed record DataConventions(TimeZoneInfo? Clock)
{
	/// <summary>
	/// The format's own conventions: its own clock, and no tick size.
	/// </summary>
	public static DataConventions None { get; } = new((TimeZoneInfo?)null);

	/// <summary>
	/// The size of a tick, in the unit of the prices: the smallest change of the price at the feed the data comes from,
	/// a broker or a vendor, such as <c>0.00001</c> for EURUSD, or <c>null</c> when it is not known. It is MetaTrader's
	/// point, which its exports count their spreads in, so that a format counting them so takes them to the unit of the
	/// prices with it, or saves them in it, and does not read or save spreads without it. A store whose format knows the
	/// tick of its data reports its own all the same, and one that knows none reports this one. It is positive, so that
	/// a store may divide by it. A property rather than a parameter, so that a store built against the conventions
	/// without it still runs.
	/// </summary>
	public decimal? TickSize { get; init; }
}