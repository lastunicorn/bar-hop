namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the end time given is not after the start time, with what the interval selects.
/// </summary>
internal static class InvalidTimeIntervalMessage
{
	/// <summary>
	/// Creates the message, which tells that the interval selects what starts from its start time, included, to its end
	/// time, excluded.
	/// </summary>
	/// <param name="selection">
	/// What the interval selects, as it reads before "starting from the start time": "The bars displayed are those",
	/// "The backtest runs on the bars".
	/// </param>
	public static string Create(string selection)
	{
		return $"The end time is not after the start time. {selection} starting from the start time, included, to the "
			+ "end time, excluded.";
	}
}