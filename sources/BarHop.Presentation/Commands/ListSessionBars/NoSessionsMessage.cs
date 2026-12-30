namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// The message telling the user that the data has no sessions to list, written instead of their tables.
/// </summary>
internal static class NoSessionsMessage
{
	/// <summary>
	/// Creates the message.
	/// </summary>
	public static string Create()
	{
		return "There are no sessions.";
	}
}