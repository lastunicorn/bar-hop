using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// One symbol, by its specification: a read model, one row of the symbols list.
/// </summary>
/// <param name="Name">The name the symbol is known by, its ticker, such as EURUSD.</param>
/// <param name="Description">What the instrument is, such as Euro / U.S. Dollar.</param>
/// <param name="Category">What kind of instrument it is.</param>
/// <param name="PipSize">The size of a pip, in the unit of the prices.</param>
/// <param name="TickSize">The size of a tick, the smallest change of the price, in the unit of the prices.</param>
/// <param name="PriceDecimals">The number of decimals a price is written with: those of the tick size.</param>
public sealed record SymbolRow(
	string Name,
	string Description,
	SymbolCategory Category,
	decimal PipSize,
	decimal TickSize,
	int PriceDecimals);