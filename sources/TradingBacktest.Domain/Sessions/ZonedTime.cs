namespace DustInTheWind.TradingBacktest.Domain.Sessions;

/// <summary>
/// A time of day on the clock of a time zone, such as 08:00 in London: a different instant from day to day when the
/// zone's offset from UTC changes, with daylight saving time.
/// </summary>
/// <param name="Time">The time of day, on the clock of the zone.</param>
/// <param name="TimeZone">The time zone whose clock the time is on.</param>
public sealed record ZonedTime(TimeOnly Time, TimeZoneInfo TimeZone)
{
	/// <summary>
	/// The instant the time is on a day, in UTC. A time the clock skips, when it moves forward, is taken at the offset
	/// before the move: 02:30 is 03:30 on the night New York's clock moves from 02:00 to 03:00. A time the clock shows
	/// twice, when it moves back, is taken the first time.
	/// </summary>
	/// <param name="date">The day, on the clock of the zone.</param>
	public DateTime ToUtc(DateOnly date)
	{
		DateTime localTime = date.ToDateTime(Time);
		TimeSpan offset = GetUtcOffset(localTime);

		return DateTime.SpecifyKind(localTime - offset, DateTimeKind.Utc);
	}

	private TimeSpan GetUtcOffset(DateTime localTime)
	{
		// The clock moves at most once a day, so a day before, the offset is the one before the move.
		if (TimeZone.IsInvalidTime(localTime))
			return TimeZone.GetUtcOffset(localTime.AddDays(-1));

		// The greater offset is the one before the clock moves back, so it gives the first of the two instants.
		if (TimeZone.IsAmbiguousTime(localTime))
			return TimeZone.GetAmbiguousTimeOffsets(localTime).Max();

		return TimeZone.GetUtcOffset(localTime);
	}
}