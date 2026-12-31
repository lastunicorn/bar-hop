using System.Globalization;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the tick size given is not one, with what a tick is.
/// </summary>
internal static class InvalidTickSizeMessage
{
	/// <summary>
	/// Creates the message, which names the tick size given.
	/// </summary>
	/// <param name="tickSize">The tick size, as the user gave it.</param>
	public static string Create(decimal? tickSize)
	{
		return $"{tickSize?.ToString(CultureInfo.InvariantCulture)} is not a tick size. A tick is the smallest price "
			+ "change of an instrument at the broker or the vendor of the data, which MetaTrader calls a point and counts "
			+ "the spreads in, so its size is a positive number, such as 0.00001 for EURUSD.";
	}
}