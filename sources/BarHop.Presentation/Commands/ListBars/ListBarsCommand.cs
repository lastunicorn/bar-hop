using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The <c>bars</c> command: displays the historical data bars, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe, all of them or those starting within a time interval.
/// </summary>
[NamedCommand("bars", Description = "Displays the historical data bars.")]
public sealed class ListBarsCommand(ListBarsUseCase listBars) : IConsoleCommand<ListBarsViewModel>
{
	/// <summary>
	/// Where the historical data is.
	/// </summary>
	[NamedParameter("data", ShortName = 'd', Description = "Where the historical data is: a file, or a folder of files.")]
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
		Description = "The first time a bar displayed may start at, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. From the first bar by default.")]
	public DateTime? StartTime { get; set; }

	/// <summary>
	/// The time from which the bars are no longer displayed, or <c>null</c> to display to the last bar.
	/// </summary>
	[NamedParameter("end-time", ShortName = 'e', IsMandatory = false,
		Description = "The time from which the bars are no longer displayed, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. To the last bar by default.")]
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// Lists the bars. The process exits with code 1 when the timeframe is not one, the end time is not after the start
	/// time, or the bars could not be read.
	/// </summary>
	public Task<ListBarsViewModel> Execute()
	{
		ListBarsInput input = new(DataLocation, Timeframe, ToBarsClock(StartTime), ToBarsClock(EndTime));
		ListBarsResult result = listBars.Execute(input);

		if (result is not ListBarsResult.SuccessResult)
			Environment.ExitCode = 1;

		return Task.FromResult(new ListBarsViewModel(DataLocation, Timeframe, result));
	}

	/// <summary>
	/// Commando reads a time given with an offset, such as <c>2026-01-05T10:00Z</c>, on the local clock: it is taken to
	/// UTC, the clock of the bars' times. A time without an offset is kept as given.
	/// </summary>
	private static DateTime? ToBarsClock(DateTime? time)
	{
		return time?.Kind == DateTimeKind.Local
			? time.Value.ToUniversalTime()
			: time;
	}
}