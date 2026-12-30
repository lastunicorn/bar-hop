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
				Console.WriteLine(BarsSavedMessage.Create(success.BarCount, viewModel.OutputLocation));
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

			case ExportBarsResult.OutputTimeZoneNotFoundResult outputTimeZoneNotFound:
				WriteError(TimeZoneNotFoundMessage.Create(outputTimeZoneNotFound.TimeZone));
				break;

			case ExportBarsResult.InvalidPointSizeResult:
				WriteError(InvalidPointSizeMessage.Create(viewModel.PointSize));
				break;

			case ExportBarsResult.InvalidTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.Timeframe));
				break;

			case ExportBarsResult.InvalidDataTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.DataTimeframe));
				break;

			case ExportBarsResult.InvalidTimeIntervalResult:
				WriteError(InvalidTimeIntervalMessage.Create("The bars saved are those"));
				break;

			case ExportBarsResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, viewModel.DataFormat, viewModel.DataTimeZone,
					false, barsNotRead.Reason));
				break;

			case ExportBarsResult.TimeframeNotMultipleOfDataResult notMultiple:
				WriteError(TimeframeNotMultipleOfDataMessage.Create(viewModel.Timeframe, notMultiple.DataTimeframe));
				break;

			case ExportBarsResult.DataTimeframeMismatchResult mismatch:
				WriteError(DataTimeframeMismatchMessage.Create(mismatch.StatedTimeframe, mismatch.DataTimeframe));
				break;

			case ExportBarsResult.BarsNotSavedResult barsNotSaved:
				WriteError(BarsNotSavedMessage.Create(viewModel.OutputLocation, viewModel.OutputFormat,
					viewModel.OutputTimeZone, viewModel.Timeframe, barsNotSaved.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}
}