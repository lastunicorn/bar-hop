using System.Diagnostics;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// The message telling the user why the bars were not saved at the output location.
/// </summary>
internal static class BarsNotSavedMessage
{
	/// <summary>
	/// Creates the message for the bars to be saved at a location, in a format, on a clock.
	/// </summary>
	/// <param name="outputLocation">Where the bars were to be saved, as the user gave it.</param>
	/// <param name="outputFormat">The name of the format the bars were to be saved in.</param>
	/// <param name="outputTimeZone">The id of the time zone the bars were to be saved on, as given, or <c>null</c>.</param>
	/// <param name="timeframe">The timeframe the bars are resampled to, as the user gave it, or <c>null</c> for none.</param>
	/// <param name="reason">Why the bars were not saved.</param>
	public static string Create(string outputLocation, string outputFormat, string? outputTimeZone, string? timeframe,
		BarsNotSavedReason reason)
	{
		return reason switch
		{
			BarsNotSavedReason.UnknownFormat => $"The bars cannot be saved to '{outputLocation}': it is not named "
				+ $"as the {outputFormat} format names its files, so that they could not be read back. Name it so, or "
				+ "give another format with --output-format.",
			BarsNotSavedReason.AlreadyExists => $"The bars are not saved to '{outputLocation}': there is something there "
				+ "already, or data beside it that they would be read with.",
			BarsNotSavedReason.BarOutsidePeriod => $"The bars are not saved to '{outputLocation}': its name gives the "
				+ "period of its bars, and some bar starts outside it, on the clock the format writes the times on. "
				+ "Choose a start time and an end time within that period, or another name.",
			BarsNotSavedReason.AmbiguousTime => $"The bars are not saved to '{outputLocation}': the format writes the "
				+ "times on a clock that reads the time of some bar twice, when daylight saving time ends, so that it "
				+ "could not be read back.",
			BarsNotSavedReason.TimeframeMismatch => timeframe is null
				? $"The bars are not saved to '{outputLocation}': its name gives another timeframe than that of the "
					+ "historical data, so that they would be read back as bars of the wrong length. Name it after the "
					+ "timeframe of the data, or resample the bars to the one it gives."
				: $"The bars are not saved to '{outputLocation}': its name gives another timeframe than {timeframe}, "
					+ "the one they are resampled to, so that they would be read back as bars of the wrong length. Name "
					+ $"it after {timeframe}.",
			BarsNotSavedReason.UnsupportedClock => $"The bars are not saved to '{outputLocation}': the {outputFormat} "
				+ $"format writes its times on a clock of its own, not on that of '{outputTimeZone}'. Give no "
				+ "--output-timezone.",
			BarsNotSavedReason.ClockRequired => $"The bars are not saved to '{outputLocation}': the {outputFormat} format "
				+ "writes its times on the clock of the broker's server, which its files do not record. Give it with "
				+ "--output-timezone, such as ny-close, the New York close time many MetaTrader servers run on.",
			BarsNotSavedReason.TickSizeRequired => $"The bars are not saved to '{outputLocation}': the {outputFormat} "
				+ "format counts the spreads in points, MetaTrader's name for the tick, the smallest price change of the "
				+ "instrument, some bar has a spread, and the tick of the historical data is not known. Give it with "
				+ "--tick-size, such as 0.00001 for EURUSD.",
			_ => throw new UnreachableException()
		};
	}
}