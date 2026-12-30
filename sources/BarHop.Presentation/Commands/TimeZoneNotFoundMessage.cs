namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that a time zone asked for, to display times on or to read data on, is no time zone.
/// </summary>
internal static class TimeZoneNotFoundMessage
{
	/// <summary>
	/// Creates the message, which tells how a time zone is given.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static string Create(string timeZone)
	{
		return $"There is no time zone '{timeZone}'. A time zone is given by its IANA id, such as Europe/London, "
			+ "America/New_York or UTC, as an offset from UTC, from UTC-14:00 to UTC+14:00, such as UTC+2 or UTC-05:30, "
			+ "or as ny-close, the New York close time many MetaTrader servers run on.";
	}
}