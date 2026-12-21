using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The <c>bars</c> command: displays the historical data bars, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe.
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
	/// Lists the bars. The process exits with code 1 when the timeframe is not one or the bars could not be read.
	/// </summary>
	public Task<ListBarsViewModel> Execute()
	{
		ListBarsInput input = new(DataLocation, Timeframe);
		ListBarsResult result = listBars.Execute(input);

		if (result is not ListBarsResult.SuccessResult)
			Environment.ExitCode = 1;

		return Task.FromResult(new ListBarsViewModel(DataLocation, Timeframe, result));
	}
}