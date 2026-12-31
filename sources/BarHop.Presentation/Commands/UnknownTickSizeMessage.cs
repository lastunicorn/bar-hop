namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the tick the data is quoted in is not known, so that its prices are written as the
/// data writes them, rather than with the decimals of its tick, and how to give it.
/// </summary>
internal static class UnknownTickSizeMessage
{
	/// <summary>
	/// Creates the warning.
	/// </summary>
	public static string Create()
	{
		return "The tick size of the data is not known: the prices are displayed as the data writes them. Give it with "
			+ "--tick-size, such as 0.00001 for EURUSD.";
	}
}