using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.TradingBacktest.UseCases.ListBars;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListBars;

/// <summary>
/// The <c>bars</c> command: displays the historical data bars, the ones a backtest runs on.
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
	/// Lists the bars. The process exits with code 1 when they could not be read.
	/// </summary>
	public Task<ListBarsViewModel> Execute()
	{
		ListBarsInput input = new(DataLocation);
		ListBarsResult result = listBars.Execute(input);

		if (result is not ListBarsResult.SuccessResult)
			Environment.ExitCode = 1;

		return Task.FromResult(new ListBarsViewModel(DataLocation, result));
	}
}