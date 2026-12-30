namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// How historical data writes what its format does not record, which the request reading or saving it tells the
/// <see cref="IBarStore"/>, as two brokers' exports of one format differ: so far, the clock of its times.
/// </summary>
/// <param name="Clock">
/// The clock the data writes the times of its bars on, which the store takes them to UTC from, or from UTC to, or
/// <c>null</c> for the format's own clock, such as UTC for Dukascopy's exports.
/// </param>
public sealed record DataConventions(TimeZoneInfo? Clock)
{
	/// <summary>
	/// The format's own conventions: its own clock.
	/// </summary>
	public static DataConventions None { get; } = new((TimeZoneInfo?)null);
}