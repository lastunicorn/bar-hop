namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// The title of a table of the sessions of historical data, which names the session when the table holds a single one,
/// and the day when it holds those starting on a day.
/// </summary>
internal static class SessionBarsTitle
{
	private const string DateFormat = "yyyy-MM-dd";

	/// <summary>
	/// Creates the title of a table of sessions of any day: "EURUSD London session", or "EURUSD sessions" for several.
	/// </summary>
	/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
	/// <param name="sessionName">The name of the session the table holds, or <c>null</c> if it holds several.</param>
	public static string Create(string? instrument, string? sessionName)
	{
		return InstrumentTitle.Create(instrument, NameSessions(sessionName));
	}

	private static string NameSessions(string? sessionName)
	{
		return sessionName is null ? "sessions" : $"{sessionName} session";
	}

	/// <summary>
	/// Creates the title of a table of the sessions starting on a day: "EURUSD London session starting on 2025-01-02",
	/// or "EURUSD sessions starting on 2025-01-02" for several.
	/// </summary>
	/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
	/// <param name="sessionName">The name of the session the table holds, or <c>null</c> if it holds several.</param>
	/// <param name="date">The day, in UTC, the sessions of the table start on.</param>
	public static string Create(string? instrument, string? sessionName, DateOnly date)
	{
		return InstrumentTitle.Create(instrument, $"{NameSessions(sessionName)} starting on {date.ToString(DateFormat)}");
	}
}