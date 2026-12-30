using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// Displays how many bars were saved, and where, or, on stderr, why they were not.
/// </summary>
internal sealed class ExportBarsView : ViewBase<ExportBarsViewModel>
{
	/// <summary>
	/// Displays the outcome of the export.
	/// </summary>
	public override void Display(ExportBarsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ExportBarsResult.SuccessResult success:
				Console.WriteLine(success.BarCount == 1
					? $"1 bar saved to '{viewModel.OutputLocation}'."
					: $"{success.BarCount} bars saved to '{viewModel.OutputLocation}'.");
				break;

			case ExportBarsResult.FormatNotFoundResult formatNotFound:
				WriteError(FormatNotFoundMessage.Create(formatNotFound.UnknownFormat, formatNotFound.KnownFormats));
				break;

			case ExportBarsResult.OutputFormatNotFoundResult outputFormatNotFound:
				WriteError(FormatNotFoundMessage.Create(outputFormatNotFound.UnknownFormat,
					outputFormatNotFound.KnownFormats));
				break;

			case ExportBarsResult.TimeZoneNotFoundResult timeZoneNotFound:
				WriteError(TimeZoneNotFoundMessage.Create(timeZoneNotFound.TimeZone));
				break;

			case ExportBarsResult.InvalidTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.Timeframe));
				break;

			case ExportBarsResult.InvalidTimeIntervalResult:
				WriteError("The end time is not after the start time. The bars saved are those starting from the start "
					+ "time, included, to the end time, excluded.");
				break;

			case ExportBarsResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, viewModel.DataFormat, viewModel.DataTimeZone,
					barsNotRead.Reason));
				break;

			case ExportBarsResult.TimeframeNotMultipleOfDataResult notMultiple:
				WriteError(TimeframeNotMultipleOfDataMessage.Create(viewModel.Timeframe, notMultiple.DataTimeframe));
				break;

			case ExportBarsResult.BarsNotSavedResult barsNotSaved:
				WriteError(CreateNotSavedMessage(viewModel.OutputLocation, viewModel.OutputFormat, viewModel.Timeframe,
					barsNotSaved.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static string CreateNotSavedMessage(string outputLocation, string outputFormat, string? timeframe,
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
			_ => throw new UnreachableException()
		};
	}
}