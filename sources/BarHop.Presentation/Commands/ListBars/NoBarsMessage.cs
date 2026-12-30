namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The message telling the user that there are no bars to list, written instead of their table.
/// </summary>
internal static class NoBarsMessage
{
	/// <summary>
	/// Creates the message.
	/// </summary>
	public static string Create()
	{
		return "There are no bars.";
	}
}