namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the timeframe given is not one, with what a timeframe is.
/// </summary>
internal static class InvalidTimeframeMessage
{
	/// <summary>
	/// Creates the message, which names the timeframe given.
	/// </summary>
	/// <param name="timeframe">The timeframe, as the user gave it.</param>
	public static string Create(string? timeframe)
	{
		return $"'{timeframe}' is not a timeframe. A timeframe is a whole number of minutes (m), hours (h) or days (d) "
			+ "that divides a day, such as 5m, 15m, 1h, 4h or 1d.";
	}
}