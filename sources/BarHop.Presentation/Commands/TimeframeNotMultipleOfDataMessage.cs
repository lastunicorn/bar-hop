using System.Globalization;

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
	/// <param name="dataTimeframe">The length of the bars of the data, as the data names it.</param>
	public static string Create(string? timeframe, TimeSpan dataTimeframe)
	{
		string dataTimeframeText = FormatTimeframe(dataTimeframe);

		return $"The data is in {dataTimeframeText} bars, which cannot be resampled to '{timeframe}': the timeframe must "
			+ $"be a whole multiple of {dataTimeframeText}.";
	}

	/// <summary>
	/// Writes a length as a timeframe is written, a whole number followed by its largest unit that divides it:
	/// <c>5m</c>, <c>1h</c>, <c>7d</c>, or <c>30s</c> for seconds.
	/// </summary>
	private static string FormatTimeframe(TimeSpan length)
	{
		if (length.Ticks % TimeSpan.TicksPerDay == 0)
			return string.Create(CultureInfo.InvariantCulture, $"{length.Ticks / TimeSpan.TicksPerDay}d");

		if (length.Ticks % TimeSpan.TicksPerHour == 0)
			return string.Create(CultureInfo.InvariantCulture, $"{length.Ticks / TimeSpan.TicksPerHour}h");

		if (length.Ticks % TimeSpan.TicksPerMinute == 0)
			return string.Create(CultureInfo.InvariantCulture, $"{length.Ticks / TimeSpan.TicksPerMinute}m");

		return string.Create(CultureInfo.InvariantCulture, $"{length.TotalSeconds}s");
	}
}