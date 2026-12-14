using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Cli.Commands.RunBacktest;

/// <summary>
/// The default command: runs a backtest on historical data and displays the positions it opened.
/// </summary>
[NamedCommand("backtest", Description = "Runs a backtest on historical data.")]
internal sealed class RunBacktestCommand(RunBacktestUseCase runBacktest) : IConsoleCommand<RunBacktestViewModel>
{
	/// <summary>
	/// Runs the backtest.
	/// </summary>
	public Task<RunBacktestViewModel> Execute()
	{
		IReadOnlyList<PositionRow> positions = runBacktest.Execute();
		return Task.FromResult(new RunBacktestViewModel(positions));
	}
}