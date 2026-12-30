namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the data names another timeframe than the one given of it, which is given only
/// for data naming none.
/// </summary>
internal static class DataTimeframeMismatchMessage
{
	/// <summary>
	/// Creates the message, which names both timeframes.
	/// </summary>
	/// <param name="statedTimeframe">The length of the bars of the data, as the user gave it.</param>
	/// <param name="dataTimeframe">The length of the bars of the data, as the data names it.</param>
	public static string Create(TimeSpan statedTimeframe, TimeSpan dataTimeframe)
	{
		return $"The data names its timeframe, {TimeframeFormat.Format(dataTimeframe)}, which is not "
			+ $"{TimeframeFormat.Format(statedTimeframe)}, the one given with --data-timeframe. Give --data-timeframe "
			+ "only for data naming no timeframe.";
	}
}