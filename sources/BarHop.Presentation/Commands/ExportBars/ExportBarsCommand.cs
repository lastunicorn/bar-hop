using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// The <c>bars</c> command given an output: saves the historical data bars that the <c>bars</c> command without one
/// displays to a file, in the output format given, or, without one, in the format they are read in. Commando runs it
/// rather than the other, which does not take <c>--output</c>.
/// </summary>
[NamedCommand("bars", Description = "Saves the historical data bars to a file.")]
[CommandOrder(21)]
public sealed class ExportBarsCommand(ExportBarsUseCase exportBars) : IConsoleCommand<ExportBarsViewModel>
{
	/// <summary>
	/// Where the historical data is.
	/// </summary>
	[NamedParameter("data", ShortName = 'd',
		Description = "Where the historical data is: a file, or a folder of files.")]
	public string DataLocation { get; set; } = string.Empty;

	/// <summary>
	/// The name of the format the historical data is in.
	/// </summary>
	[NamedParameter("data-format", ShortName = 'f', IsMandatory = false, DefaultValueText = DefaultDataFormat.Name,
		Description = "The format the historical data is in, such as histdata or dukascopy: the name of a bar store.")]
	public string DataFormat { get; set; } = DefaultDataFormat.Name;

	/// <summary>
	/// The id of the time zone the historical data writes its times on, or <c>null</c> for the format's own clock.
	/// </summary>
	[NamedParameter("data-timezone", IsMandatory = false, DefaultValueText = "the format's own clock",
		Description = "The clock the historical data writes its times on, case ignored: an IANA time zone, such as America/New_York, an offset from UTC, such as UTC+2, or ny-close, the New York close time many MetaTrader servers run on: New York's plus 7 hours, midnight at 17:00 in New York.")]
	public string? DataTimeZone { get; set; }

	/// <summary>
	/// The timeframe to resample the bars to, or <c>null</c> to save them as the data holds them.
	/// </summary>
	[NamedParameter("timeframe", ShortName = 't', IsMandatory = false,
		Description = "The timeframe to resample the bars to, such as 5m, 15m, 1h, 4h or 1d. It must be a whole multiple of the timeframe the data names, as 15m of M5 data. The bars as the data holds them by default.")]
	public string? Timeframe { get; set; }

	/// <summary>
	/// The first time a bar saved may start at, or <c>null</c> to save from the first bar.
	/// </summary>
	[NamedParameter("start-time", ShortName = 's', IsMandatory = false,
		Description = "The first time a bar saved may start at, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. From the first bar by default.")]
	public DateTime? StartTime { get; set; }

	/// <summary>
	/// The time from which the bars are no longer saved, or <c>null</c> to save to the last bar.
	/// </summary>
	[NamedParameter("end-time", ShortName = 'e', IsMandatory = false,
		Description = "The time from which the bars are no longer saved, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. To the last bar by default.")]
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// Where to save the bars.
	/// </summary>
	[NamedParameter("output", ShortName = 'o',
		Description = "The file to save the bars to, in the output format, named as that format names its files, after the timeframe of the bars, such as DAT_MT_EURUSD_M5_2025.csv for HistData's 5m bars, so that it can be read back with --data and --data-format. It must not exist yet.")]
	public string OutputLocation { get; set; } = string.Empty;

	/// <summary>
	/// The name of the format to save the bars in, or <c>null</c> to save them in the format they are read in.
	/// </summary>
	[NamedParameter("output-format", IsMandatory = false, DefaultValueText = "the format of the historical data",
		Description = "The format to save the bars in, such as histdata or dukascopy: the name of a bar store. The bars are saved on its own clock, whatever --data-timezone.")]
	public string? OutputFormat { get; set; }

	/// <summary>
	/// Exports the bars. Commando takes a time given with an offset, such as <c>2026-01-05T10:00Z</c>, to UTC, the clock
	/// of the bars' times, and keeps a time without an offset as given.
	/// </summary>
	public Task<ExportBarsViewModel> Execute()
	{
		ExportBarsInput input = new(DataLocation, DataFormat, DataTimeZone, Timeframe, StartTime, EndTime, OutputLocation,
			OutputFormat);
		ExportBarsResult result = exportBars.Execute(input);

		return Task.FromResult(new ExportBarsViewModel(DataLocation, DataFormat, DataTimeZone, Timeframe,
			OutputLocation, OutputFormat ?? DataFormat, result));
	}
}