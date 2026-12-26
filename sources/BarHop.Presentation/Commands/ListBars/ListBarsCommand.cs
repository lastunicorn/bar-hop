using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ExportBars;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The <c>bars</c> command: displays the historical data bars, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe, all of them or those starting within a time interval, or saves them to a file instead, in
/// the format they are read in.
/// </summary>
[NamedCommand("bars", Description = "Displays the historical data bars, or saves them to a file.")]
public sealed class ListBarsCommand(ListBarsUseCase listBars, ExportBarsUseCase exportBars) : IConsoleCommand<IHasExitCode>
{
	/// <summary>
	/// Where the historical data is.
	/// </summary>
	[NamedParameter("data", ShortName = 'd',
		Description = "Where the historical data is: a file, or a folder of files.")]
	public string DataLocation { get; set; } = string.Empty;

	/// <summary>
	/// The timeframe to resample the bars to, or <c>null</c> to display them as the data holds them.
	/// </summary>
	[NamedParameter("timeframe", ShortName = 't', IsMandatory = false,
		Description = "The timeframe to resample the bars to, such as 5m, 15m, 1h, 4h or 1d. The bars as the data holds them by default.")]
	public string? Timeframe { get; set; }

	/// <summary>
	/// The first time a bar displayed may start at, or <c>null</c> to display from the first bar.
	/// </summary>
	[NamedParameter("start-time", ShortName = 's', IsMandatory = false,
		Description = "The first time a bar displayed, or saved, may start at, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. From the first bar by default.")]
	public DateTime? StartTime { get; set; }

	/// <summary>
	/// The time from which the bars are no longer displayed, or <c>null</c> to display to the last bar.
	/// </summary>
	[NamedParameter("end-time", ShortName = 'e', IsMandatory = false,
		Description = "The time from which the bars are no longer displayed, or saved, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. To the last bar by default.")]
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// Where to save the bars instead of displaying them, or <c>null</c> to display them.
	/// </summary>
	[NamedParameter("output", ShortName = 'o', IsMandatory = false,
		Description = "The file to save the bars to, instead of displaying them, in the format of the historical data, named as that format names its files, so that it can be read back with --data. It must not exist yet. The bars are displayed by default.")]
	public string? OutputLocation { get; set; }

	/// <summary>
	/// Lists the bars, or exports them when an output is given. Commando takes a time given with an offset, such as
	/// <c>2026-01-05T10:00Z</c>, to UTC, the clock of the bars' times, and keeps a time without an offset as given.
	/// </summary>
	/// <returns>
	/// A <see cref="ListBarsViewModel"/> or an <see cref="ExportBarsViewModel"/>, each displayed by its own view, since
	/// Commando picks the views by the type of the view model returned.
	/// </returns>
	public Task<IHasExitCode> Execute()
	{
		IHasExitCode viewModel = OutputLocation is null
			? ListBars()
			: ExportBars(OutputLocation);

		return Task.FromResult(viewModel);
	}

	private ListBarsViewModel ListBars()
	{
		ListBarsInput input = new(DataLocation, Timeframe, StartTime, EndTime);
		ListBarsResult result = listBars.Execute(input);

		return new ListBarsViewModel(DataLocation, Timeframe, result);
	}

	private ExportBarsViewModel ExportBars(string outputLocation)
	{
		ExportBarsInput input = new(DataLocation, Timeframe, StartTime, EndTime, outputLocation);
		ExportBarsResult result = exportBars.Execute(input);

		return new ExportBarsViewModel(DataLocation, Timeframe, outputLocation, result);
	}
}