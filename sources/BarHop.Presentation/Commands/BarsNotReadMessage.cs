using System.Diagnostics;
using DustInTheWind.BarHop.UseCases;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user why the bars of the historical data could not be read.
/// </summary>
internal static class BarsNotReadMessage
{
	/// <summary>
	/// Creates the message for the historical data at a location, read in a format, on a clock.
	/// </summary>
	/// <param name="dataLocation">Where the data is, as the user gave it.</param>
	/// <param name="dataFormat">The name of the format the data was read in.</param>
	/// <param name="dataTimeZone">The id of the time zone the data was read on, as given, or <c>null</c>.</param>
	/// <param name="takesSymbol">
	/// Whether the command takes <c>--symbol</c>, whose tick size is taken for the size of the points of the spreads.
	/// </param>
	/// <param name="reason">Why its bars could not be read.</param>
	public static string Create(string dataLocation, string dataFormat, string? dataTimeZone, bool takesSymbol,
		BarsNotReadReason reason)
	{
		return reason switch
		{
			BarsNotReadReason.NotFound => $"There is nothing at '{dataLocation}'.",
			BarsNotReadReason.UnknownFormat => $"There is no historical data in the {dataFormat} format at "
				+ $"'{dataLocation}'. Give the format it is in with --data-format.",
			BarsNotReadReason.SeveralInstruments => $"The historical data at '{dataLocation}' is of several instruments. Give a "
				+ "file, or a folder, of one instrument.",
			BarsNotReadReason.SeveralTimeframes => $"The historical data at '{dataLocation}' is of several timeframes. Give a "
				+ "file, or a folder, of one timeframe.",
			BarsNotReadReason.UnsupportedClock => $"The {dataFormat} format is not read on the clock of '{dataTimeZone}': "
				+ "it writes its times on a clock of its own. Give no --data-timezone.",
			BarsNotReadReason.ClockRequired => $"The {dataFormat} format writes its times on the clock of the broker's "
				+ "server, which its files do not record. Give it with --data-timezone, such as ny-close, the New York "
				+ "close time many MetaTrader servers run on.",
			BarsNotReadReason.PointSizeRequired => $"The historical data at '{dataLocation}' counts its spreads in points, "
				+ "the smallest price change of the instrument at the broker, whose size it does not record. "
				+ (takesSymbol
					? "Give its symbol with --symbol, whose tick size is taken, or the size with --point-size, such as "
						+ "0.00001 for EURUSD."
					: "Give the size with --point-size, such as 0.00001 for EURUSD."),
			_ => throw new UnreachableException()
		};
	}
}