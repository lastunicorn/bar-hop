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
	/// Lists the bars.
	/// </summary>
	public Task<ListBarsViewModel> Execute()
	{
		ListBarsInput input = new();
		IReadOnlyList<BarRow> bars = listBars.Execute(input);

		return Task.FromResult(new ListBarsViewModel(bars));
	}
}