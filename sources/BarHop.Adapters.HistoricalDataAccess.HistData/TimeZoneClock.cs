using System.Globalization;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The clock of a time zone, which a request names in place of HistData's, for data written on another clock.
/// </summary>
/// <param name="timeZone">The time zone.</param>
internal sealed class TimeZoneClock(TimeZoneInfo timeZone) : IDownloadClock
{
	/// <inheritdoc/>
	public DateTime ToUtc(DateTime time, string path)
	{
		if (timeZone.IsInvalidTime(time))
		{
			throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture,
				$"{path}: the clock {timeZone.Id} skips the time {time:yyyy-MM-dd HH:mm}, when daylight saving time starts."));
		}

		if (timeZone.IsAmbiguousTime(time))
		{
			throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture,
				$"{path}: the clock {timeZone.Id} reads the time {time:yyyy-MM-dd HH:mm} twice, when daylight saving time ends."));
		}

		return TimeZoneInfo.ConvertTimeToUtc(time, timeZone);
	}

	/// <inheritdoc/>
	public DateTime ToPeriodBoundary(DateTime time)
	{
		return ToFirstInstantReading(timeZone, time);
	}

	/// <summary>
	/// Gives the first instant, in UTC, at which the clock of a time zone reads a time or a later one: for a time it
	/// skips, the instant it jumps at, and for a time it reads twice, the first of the two instants.
	/// </summary>
	/// <param name="timeZone">The time zone.</param>
	/// <param name="time">The time, on its clock, to the minute, as the transitions of the tz database are.</param>
	public static DateTime ToFirstInstantReading(TimeZoneInfo timeZone, DateTime time)
	{
		while (timeZone.IsInvalidTime(time))
			time = time.AddMinutes(1);

		// Read first on daylight saving time, at the greater offset.
		TimeSpan offset = timeZone.IsAmbiguousTime(time)
			? timeZone.GetAmbiguousTimeOffsets(time).Max()
			: timeZone.GetUtcOffset(time);

		return DateTime.SpecifyKind(time - offset, DateTimeKind.Utc);
	}

	/// <inheritdoc/>
	public DateTime FromUtc(DateTime utcTime)
	{
		return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcTime, DateTimeKind.Utc), timeZone);
	}

	/// <inheritdoc/>
	public bool ReadsTwice(DateTime time)
	{
		return timeZone.IsAmbiguousTime(time);
	}
}