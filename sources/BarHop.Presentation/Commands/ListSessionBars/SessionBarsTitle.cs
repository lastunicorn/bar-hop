namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// The title of a table of the sessions of historical data, which names the session when the table holds a single one,
/// and the day when it holds those starting on a day.
/// </summary>
/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
/// <param name="sessionName">The name of the session the table holds, or <c>null</c> if it holds several.</param>
/// <param name="date">The day, in UTC, the sessions of the table start on, or <c>null</c> for sessions of any day.</param>
internal sealed class SessionBarsTitle(string? instrument, string? sessionName, DateOnly? date = null)
{
	private const string DateFormat = "yyyy-MM-dd";

	/// <summary>
	/// Writes the title: "EURUSD London session", or "EURUSD sessions" for several, followed, for the sessions starting
	/// on a day, by "starting on 2025-01-02".
	/// </summary>
	public override string ToString()
	{
		string sessions = sessionName is null ? "sessions" : $"{sessionName} session";
		string subject = date is null ? sessions : $"{sessions} starting on {date.Value.ToString(DateFormat)}";

		return new InstrumentTitle(instrument, subject).ToString();
	}
}