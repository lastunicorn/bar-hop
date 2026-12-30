using System.Globalization;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The clock HistData's downloads write the times of their bars on, which they do not record. HistData describes it as
/// EST without daylight saving time, which the data contradicts: it is New York's clock until 2019, and London's minus
/// 5 hours from then on. That one is at UTC-5 in winter and UTC-4 in summer, as New York's, but switches on the European
/// dates, the last Sundays of March and October, instead of the American ones, so that it is an hour behind New York's
/// in the weeks between them. The FX week shows it, opening on Sunday at 17:00 in New York: in those weeks, the
/// downloads write 16:00 from 2019, and 17:00 before. The clock changed between November 2018 and March 2019, while both
/// clocks are at UTC-5, so that any time between them gives the same instants: 2019-01-01 is taken.
/// </summary>
internal sealed class HistDataClock : IDownloadClock
{
	/// <summary>
	/// The time from which the clock is London's minus 5 hours, on the clock itself.
	/// </summary>
	private static readonly DateTime LondonClockStart = new(2019, 1, 1, 0, 0, 0);

	/// <summary>
	/// How far London's clock is ahead of HistData's, from <see cref="LondonClockStart"/>.
	/// </summary>
	private static readonly TimeSpan LondonLead = TimeSpan.FromHours(5);

	private static readonly TimeZoneInfo NewYorkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	private static readonly TimeZoneInfo LondonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	private HistDataClock()
	{
	}

	/// <summary>
	/// The clock.
	/// </summary>
	public static HistDataClock Instance { get; } = new();

	/// <summary>
	/// Gives the instant, in UTC, that the clock reads as a time.
	/// </summary>
	/// <param name="time">The time, on HistData's clock.</param>
	/// <param name="path">The download the time is read from, for the messages.</param>
	/// <exception cref="InvalidDataException">
	/// The clock skips the time, or reads it twice, as it does for an hour when daylight saving time starts or ends: on
	/// a Sunday morning before 2019, and on a Saturday evening from then on, when the FX market is closed, so that no
	/// bar starts then.
	/// </exception>
	public DateTime ToUtc(DateTime time, string path)
	{
		(TimeZoneInfo timeZone, DateTime zoneTime) = ToZoneTime(time);

		if (timeZone.IsInvalidTime(zoneTime))
		{
			throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture,
				$"{path}: HistData's clock skips the time {time:yyyy-MM-dd HH:mm}, when daylight saving time starts."));
		}

		if (timeZone.IsAmbiguousTime(zoneTime))
		{
			throw new InvalidDataException(string.Create(CultureInfo.InvariantCulture,
				$"{path}: HistData's clock reads the time {time:yyyy-MM-dd HH:mm} twice, when daylight saving time ends."));
		}

		return TimeZoneInfo.ConvertTimeToUtc(zoneTime, timeZone);
	}

	/// <summary>
	/// Gives the time zone whose clock the time is read on, New York's or London's, and the time on that clock.
	/// </summary>
	private static (TimeZoneInfo TimeZone, DateTime ZoneTime) ToZoneTime(DateTime time)
	{
		return time < LondonClockStart
			? (NewYorkTimeZone, time)
			: (LondonTimeZone, time + LondonLead);
	}

	/// <inheritdoc/>
	public DateTime ToPeriodBoundary(DateTime time)
	{
		(TimeZoneInfo timeZone, DateTime zoneTime) = ToZoneTime(time);
		return TimeZoneClock.ToFirstInstantReading(timeZone, zoneTime);
	}

	/// <summary>
	/// Gives the time the clock reads at an instant, which <see cref="ToUtc"/> takes back to the instant, unless the
	/// clock reads that time twice, as <see cref="ReadsTwice"/> tells.
	/// </summary>
	/// <param name="utcTime">The instant, in UTC.</param>
	public DateTime FromUtc(DateTime utcTime)
	{
		DateTime instant = DateTime.SpecifyKind(utcTime, DateTimeKind.Utc);
		DateTime newYorkTime = TimeZoneInfo.ConvertTimeFromUtc(instant, NewYorkTimeZone);

		// Both clocks are at UTC-5 when the clock changes, so New York's tells which one reads the instant.
		return newYorkTime < LondonClockStart
			? newYorkTime
			: TimeZoneInfo.ConvertTimeFromUtc(instant, LondonTimeZone) - LondonLead;
	}

	/// <summary>
	/// Tells whether the clock reads a time twice, for two instants an hour apart, as it does for an hour when daylight
	/// saving time ends, so that <see cref="ToUtc"/> cannot tell which one it is.
	/// </summary>
	/// <param name="time">The time, on HistData's clock.</param>
	public bool ReadsTwice(DateTime time)
	{
		(TimeZoneInfo timeZone, DateTime zoneTime) = ToZoneTime(time);
		return timeZone.IsAmbiguousTime(zoneTime);
	}
}