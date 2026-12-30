namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The message telling the user that the backtest opened no positions, written instead of their table.
/// </summary>
internal static class NoPositionsMessage
{
	/// <summary>
	/// Creates the message.
	/// </summary>
	public static string Create()
	{
		return "The backtest opened no positions.";
	}
}