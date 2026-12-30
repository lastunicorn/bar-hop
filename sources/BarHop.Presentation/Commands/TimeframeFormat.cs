using System.Globalization;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// How the length of bars is written to the user: as a timeframe is given, a whole number followed by its unit.
/// </summary>
internal static class TimeframeFormat
{
	/// <summary>
	/// Writes a length as a timeframe is written, a whole number followed by its largest unit that divides it:
	/// <c>5m</c>, <c>1h</c>, <c>7d</c>, or <c>30s</c> for seconds.
	/// </summary>
	public static string Format(TimeSpan length)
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