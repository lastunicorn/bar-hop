namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the bars of the data cannot be resampled to the timeframe given, which is not a
/// whole multiple of their length.
/// </summary>
internal static class TimeframeNotMultipleOfDataMessage
{
	/// <summary>
	/// Creates the message, which names the timeframe given and the length of the bars of the data.
	/// </summary>
	/// <param name="timeframe">The timeframe, as the user gave it.</param>
	/// <param name="dataTimeframe">The length of the bars of the data, as the data names it, or as the user gave it.</param>
	public static string Create(string? timeframe, TimeSpan dataTimeframe)
	{
		string dataTimeframeText = TimeframeFormat.Format(dataTimeframe);

		return $"The data is in {dataTimeframeText} bars, which cannot be resampled to '{timeframe}': the timeframe must "
			+ $"be a whole multiple of {dataTimeframeText}.";
	}
}