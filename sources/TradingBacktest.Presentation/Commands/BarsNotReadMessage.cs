using System.Diagnostics;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.Presentation.Commands;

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
	public static string Create(string dataLocation, BarsFailure reason)
	{
		return reason switch
		{
			BarsFailure.NotFound => $"There is nothing at '{dataLocation}'.",
			BarsFailure.UnknownFormat => $"There is no historical data in a known format at '{dataLocation}'.",
			_ => throw new UnreachableException()
		};
	}
}