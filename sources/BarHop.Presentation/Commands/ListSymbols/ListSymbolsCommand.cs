using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSymbols;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSymbols;

/// <summary>
/// The <c>symbols</c> command: displays the known symbols, all of them or those named, with the size of their pip and of
/// their tick, and the decimals their prices are written with. It is the only <c>symbols</c> command, so its optional
/// <c>--symbols</c> ties with no other command.
/// </summary>
[NamedCommand("symbols", Description = "Displays the known symbols, with their pip size, tick size and price decimals.")]
[CommandOrder(40)]
public sealed class ListSymbolsCommand(ListSymbolsUseCase listSymbols) : IConsoleCommand<ListSymbolsViewModel>
{
	/// <summary>
	/// The names of the symbols to display, or none for every known symbol.
	/// </summary>
	[NamedParameter("symbols", ShortName = 's', IsMandatory = false, DefaultValueText = "all of them",
		Description = "The names of the symbols, separated by commas, such as \"EURUSD,XAUUSD\".")]
	public List<string> SymbolNames { get; set; } = [];

	/// <summary>
	/// Lists the symbols named, or every known symbol.
	/// </summary>
	public Task<ListSymbolsViewModel> Execute()
	{
		ListSymbolsInput input = new(SymbolNames);
		ListSymbolsResult result = listSymbols.Execute(input);

		return Task.FromResult(new ListSymbolsViewModel(result));
	}
}