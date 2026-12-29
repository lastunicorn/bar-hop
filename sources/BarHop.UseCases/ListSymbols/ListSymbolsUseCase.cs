using System.Diagnostics;
using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// Lists the known symbols by their specification: the size of their pip and of their tick, and the decimals their
/// prices are written with.
/// </summary>
public sealed class ListSymbolsUseCase
{
	/// <summary>
	/// Lists the symbols named in the input, or every known symbol when it names none, in the order the known symbols are
	/// kept in: the forex pairs, the metals, then the index.
	/// </summary>
	public ListSymbolsResult Execute(ListSymbolsInput input)
	{
		if (input.SymbolNames.Count == 0)
			return ListSymbolsResult.Success(ToSymbolRows(KnownSymbols.All));

		SymbolSelection selection = KnownSymbols.Select(input.SymbolNames);

		if (selection.UnknownNames.Count == 0)
			return ListSymbolsResult.Success(ToSymbolRows(selection.Symbols));

		List<string> knownSymbolNames = KnownSymbols.All
			.Select(x => x.Name)
			.ToList();

		return ListSymbolsResult.SymbolNotFound(selection.UnknownNames, knownSymbolNames);
	}

	private static List<SymbolRow> ToSymbolRows(IEnumerable<Symbol> symbols)
	{
		return symbols
			.Select(x => new SymbolRow(x.Name, x.Description, ToSymbolRowCategory(x.Category), x.PipSize, x.TickSize,
				x.PriceDecimals))
			.ToList();
	}

	private static SymbolRowCategory ToSymbolRowCategory(SymbolCategory category)
	{
		return category switch
		{
			SymbolCategory.Forex => SymbolRowCategory.Forex,
			SymbolCategory.Commodity => SymbolRowCategory.Commodity,
			SymbolCategory.Index => SymbolRowCategory.Index,
			_ => throw new UnreachableException()
		};
	}
}