namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the historical data names a timeframe other than the one given of it, which the
/// bars are taken to be of all the same.
/// </summary>
internal static class OverriddenDataTimeframeMessage
{
	/// <summary>
	/// Creates the warning, which names both timeframes.
	/// </summary>
	/// <param name="overriddenDataTimeframe">The length of the bars, as the data names it, which the one given overrides.</param>
	/// <param name="dataTimeframe">The length of the bars, as the user gave it with <c>--data-timeframe</c>.</param>
	public static string Create(TimeSpan overriddenDataTimeframe, string dataTimeframe)
	{
		return $"The data timeframe is {TimeframeFormat.Format(overriddenDataTimeframe)}, using {dataTimeframe} instead.";
	}
}