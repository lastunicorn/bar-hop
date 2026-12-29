using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Deciding which instrument historical data is of, the symbol asked for by name, if any, whatever the instrument the
/// data names, or the one the data names, shared by the use cases that write the prices of the bars they read.
/// </summary>
internal static class SymbolSteps
{
	/// <summary>
	/// Finds the known symbol having the name asked for, ignoring case, before the data is read.
	/// </summary>
	/// <param name="symbolName">The name of the symbol, or <c>null</c> when none is asked for.</param>
	/// <returns>
	/// The symbol, or <c>null</c> when none is asked for, or, when no known symbol has the name, the name with the known
	/// names, in the order of <see cref="KnownSymbols.All"/>.
	/// </returns>
	public static FindSymbolResult FindSymbol(string? symbolName)
	{
		if (symbolName is null)
			return FindSymbolResult.Success(null);

		Symbol? symbol = KnownSymbols.Find(symbolName);

		if (symbol is not null)
			return FindSymbolResult.Success(symbol);

		List<string> knownSymbolNames = KnownSymbols.All
			.Select(x => x.Name)
			.ToList();

		return FindSymbolResult.SymbolNotFound(symbolName, knownSymbolNames);
	}

	/// <summary>
	/// Identifies the instrument the bars are of: the symbol asked for, if any, even when the data names another
	/// instrument, which is then given as overridden, or, without one, the known symbol of the instrument the data names,
	/// found ignoring case, or, when no known symbol has it, the name the data gives it.
	/// </summary>
	/// <param name="symbol">The symbol asked for, or <c>null</c> when none is asked for.</param>
	/// <param name="dataInstrument">The instrument as the data names it, or <c>null</c> when it names none.</param>
	public static InstrumentIdentification IdentifyInstrument(Symbol? symbol, string? dataInstrument)
	{
		Symbol? dataSymbol = dataInstrument is null ? null : KnownSymbols.Find(dataInstrument);
		string? dataInstrumentName = dataSymbol?.Name ?? dataInstrument;

		if (symbol is null)
			return new InstrumentIdentification(dataInstrumentName, dataSymbol?.PriceDecimals, null);

		string? overriddenInstrument = dataSymbol == symbol ? null : dataInstrumentName;

		return new InstrumentIdentification(symbol.Name, symbol.PriceDecimals, overriddenInstrument);
	}
}