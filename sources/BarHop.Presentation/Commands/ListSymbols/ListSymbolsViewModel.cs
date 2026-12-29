using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSymbols;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSymbols;

/// <summary>
/// What <see cref="ListSymbolsView"/> displays.
/// </summary>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListSymbolsViewModel(ListSymbolsResult Result) : IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when a name is the name of no known symbol, and 0 when the symbols are listed.
	/// </summary>
	public int ExitCode => Result is ListSymbolsResult.SuccessResult ? 0 : 1;
}