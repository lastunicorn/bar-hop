namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// One symbol, by its specification: a read model, one row of the symbols list.
/// </summary>
/// <param name="Name">The name the symbol is known by, its ticker, such as EURUSD.</param>
/// <param name="Description">What the instrument is, such as Euro / U.S. Dollar.</param>
/// <param name="Category">What kind of instrument it is.</param>
/// <param name="PipSize">The size of a pip, in the unit of the prices.</param>
public sealed record SymbolRow(
	string Name,
	string Description,
	SymbolRowCategory Category,
	decimal PipSize);