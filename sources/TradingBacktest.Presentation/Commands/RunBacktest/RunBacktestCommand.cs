using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;

/// <summary>
/// The <c>backtest</c> command: runs a backtest on historical data and displays the positions it opened.
/// </summary>
[NamedCommand("backtest", Description = "Runs a backtest on historical data.")]
public sealed class RunBacktestCommand(RunBacktestUseCase runBacktest) : IConsoleCommand<RunBacktestViewModel>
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