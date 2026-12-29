using System.Diagnostics;
using DustInTheWind.BarHop.UseCases;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user why the bars of the historical data could not be read.
/// </summary>
internal static class BarsNotReadMessage
{
	/// <summary>
	/// Creates the message for the historical data at a location.
	/// </summary>
	/// <param name="dataLocation">Where the data is, as the user gave it.</param>
	/// <param name="reason">Why its bars could not be read.</param>
	public static string Create(string dataLocation, BarsNotReadReason reason)
	{
		return reason switch
		{
			BarsNotReadReason.NotFound => $"There is nothing at '{dataLocation}'.",
			BarsNotReadReason.UnknownFormat => $"There is no historical data in a known format at '{dataLocation}'.",
			BarsNotReadReason.SeveralInstruments => $"The historical data at '{dataLocation}' is of several instruments. Give a "
				+ "file, or a folder, of one instrument.",
			BarsNotReadReason.SeveralTimeframes => $"The historical data at '{dataLocation}' is of several timeframes. Give a "
				+ "file, or a folder, of one timeframe.",
			_ => throw new UnreachableException()
		};
	}
}