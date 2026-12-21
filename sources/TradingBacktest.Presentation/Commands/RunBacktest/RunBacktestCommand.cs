using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;

/// <summary>
/// The <c>backtest</c> command: runs a backtest of a strategy on historical data and displays the positions it opened.
/// </summary>
[NamedCommand("backtest", Description = "Runs a backtest on historical data.")]
public sealed class RunBacktestCommand(RunBacktestUseCase runBacktest) : IConsoleCommand<RunBacktestViewModel>
{
	/// <summary>
	/// The name of the strategy to backtest.
	/// </summary>
	[NamedParameter("strategy", ShortName = 's', Description = "The name of the strategy to backtest.")]
	public string StrategyName { get; set; } = string.Empty;

	/// <summary>
	/// Where the historical data to run the backtest on is.
	/// </summary>
	[NamedParameter("data", ShortName = 'd', Description = "Where the historical data is: a file, or a folder of files.")]
	public string DataLocation { get; set; } = string.Empty;

	/// <summary>
	/// Runs the backtest. The process exits with code 1 when no strategy has the name given, or when the bars of the
	/// historical data could not be read.
	/// </summary>
	public Task<RunBacktestViewModel> Execute()
	{
		RunBacktestInput input = new(StrategyName, DataLocation);
		RunBacktestResult result = runBacktest.Execute(input);

		if (result is not RunBacktestResult.SuccessResult)
			Environment.ExitCode = 1;

		return Task.FromResult(new RunBacktestViewModel(StrategyName, DataLocation, result));
	}
}