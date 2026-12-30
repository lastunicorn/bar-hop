namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The clock a download writes the times of its bars on, which it does not record: HistData's own,
/// <see cref="HistDataClock"/>, or the one a request names, <see cref="TimeZoneClock"/>.
/// </summary>
internal interface IDownloadClock
{
	/// <summary>
	/// Gives the instant, in UTC, that the clock reads as a time.
	/// </summary>
	/// <param name="time">The time, on the clock.</param>
	/// <param name="path">The download the time is read from, for the messages.</param>
	/// <exception cref="InvalidDataException">
	/// The clock skips the time, or reads it twice, as it does for an hour when daylight saving time starts or ends.
	/// </exception>
	DateTime ToUtc(DateTime time, string path);

	/// <summary>
	/// Gives the first instant, in UTC, at which the clock reads a time or a later one, so that a period starting at
	/// that time on the clock starts at that instant, even when the clock skips the time, or reads it twice.
	/// </summary>
	/// <param name="time">The time, on the clock.</param>
	DateTime ToPeriodBoundary(DateTime time);

	/// <summary>
	/// Gives the time the clock reads at an instant, which <see cref="ToUtc"/> takes back to the instant, unless the
	/// clock reads that time twice, as <see cref="ReadsTwice"/> tells.
	/// </summary>
	/// <param name="utcTime">The instant, in UTC.</param>
	DateTime FromUtc(DateTime utcTime);

	/// <summary>
	/// Tells whether the clock reads a time twice, for two instants an hour apart, as it does for an hour when daylight
	/// saving time ends, so that <see cref="ToUtc"/> cannot tell which one it is.
	/// </summary>
	/// <param name="time">The time, on the clock.</param>
	bool ReadsTwice(DateTime time);
}