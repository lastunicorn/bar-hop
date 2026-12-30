using System.Diagnostics;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// The message telling the user why the bars were not saved at the output location.
/// </summary>
internal static class BarsNotSavedMessage
{
	/// <summary>
	/// Creates the message for the bars to be saved at a location, in a format.
	/// </summary>
	/// <param name="outputLocation">Where the bars were to be saved, as the user gave it.</param>
	/// <param name="outputFormat">The name of the format the bars were to be saved in.</param>
	/// <param name="timeframe">The timeframe the bars are resampled to, as the user gave it, or <c>null</c> for none.</param>
	/// <param name="reason">Why the bars were not saved.</param>
	public static string Create(string outputLocation, string outputFormat, string? timeframe, BarsNotSavedReason reason)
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
			_ => throw new UnreachableException()
		};
	}
}