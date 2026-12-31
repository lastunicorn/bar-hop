using System.Globalization;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the historical data reports a tick size other than the one given of it, which the
/// prices are taken to be quoted in all the same.
/// </summary>
internal static class OverriddenTickSizeMessage
{
	/// <summary>
	/// Creates the warning, which names both tick sizes.
	/// </summary>
	/// <param name="overriddenTickSize">The size of the tick the data reports, which the one given overrides.</param>
	/// <param name="tickSize">The size of the tick, as the user gave it with <c>--tick-size</c>.</param>
	public static string Create(decimal overriddenTickSize, decimal tickSize)
	{
		return string.Create(CultureInfo.InvariantCulture,
			$"The data tick size is {overriddenTickSize}, using {tickSize} instead.");
	}
}