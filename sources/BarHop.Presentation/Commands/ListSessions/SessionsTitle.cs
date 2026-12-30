namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The title of the table of the trading sessions starting on a day.
/// </summary>
internal static class SessionsTitle
{
	private const string DateFormat = "yyyy-MM-dd";

	/// <summary>
	/// Creates the title, which names the day: "Sessions starting on 2025-01-02".
	/// </summary>
	/// <param name="date">The day the sessions start on, on the clock of each one.</param>
	public static string Create(DateOnly date)
	{
		return $"Sessions starting on {date.ToString(DateFormat)}";
	}
}