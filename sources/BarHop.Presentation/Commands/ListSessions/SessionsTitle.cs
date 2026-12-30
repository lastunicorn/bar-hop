namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The title of the table of the trading sessions starting on a day.
/// </summary>
/// <param name="date">The day the sessions start on, on the clock of each one.</param>
internal sealed class SessionsTitle(DateOnly date)
{
	private const string DateFormat = "yyyy-MM-dd";

	/// <summary>
	/// Writes the title, which names the day: "Sessions starting on 2025-01-02".
	/// </summary>
	public override string ToString()
	{
		return $"Sessions starting on {date.ToString(DateFormat)}";
	}
}