using System.Globalization;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that the point size given is not one, with what a point is.
/// </summary>
internal static class InvalidPointSizeMessage
{
	/// <summary>
	/// Creates the message, which names the point size given.
	/// </summary>
	/// <param name="pointSize">The point size, as the user gave it.</param>
	public static string Create(decimal? pointSize)
	{
		return $"{pointSize?.ToString(CultureInfo.InvariantCulture)} is not a point size. A point is the smallest price "
			+ "change of an instrument at the broker, which MetaTrader counts the spreads in, so its size is a positive "
			+ "number, such as 0.00001 for EURUSD.";
	}
}