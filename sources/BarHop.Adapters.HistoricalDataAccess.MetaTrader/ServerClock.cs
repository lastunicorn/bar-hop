using System.Globalization;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;

/// <summary>
/// The clock of the broker's server, which a MetaTrader export writes the times of its bars on without recording it,
/// and which the request names.
/// </summary>
/// <param name="timeZone">The time zone of the clock.</param>
internal sealed class ServerClock(TimeZoneInfo timeZone)
{
	/// <summary>
	/// Gives the instant, in UTC, that the clock reads as a time.
	/// </summary>
	/// <param name="time">The time, on the clock.</param>
	/// <param name="path">The export the time is read from, for the messages.</param>
	/// <exception cref="InvalidDataException">
	/// The clock skips the time, or reads it twice, as it does for an hour when daylight saving time starts or ends.
	/// </exception>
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

	/// <summary>
	/// Gives the time the clock reads at an instant, which <see cref="ToUtc"/> takes back to the instant, unless the
	/// clock reads that time twice, as <see cref="ReadsTwice"/> tells.
	/// </summary>
	/// <param name="utcTime">The instant, in UTC.</param>
	public DateTime FromUtc(DateTime utcTime)
	{
		return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcTime, DateTimeKind.Utc), timeZone);
	}

	/// <summary>
	/// Tells whether the clock reads a time twice, for two instants an hour apart, as it does for an hour when daylight
	/// saving time ends, so that <see cref="ToUtc"/> cannot tell which one it is.
	/// </summary>
	/// <param name="time">The time, on the clock.</param>
	public bool ReadsTwice(DateTime time)
	{
		return timeZone.IsAmbiguousTime(time);
	}
}