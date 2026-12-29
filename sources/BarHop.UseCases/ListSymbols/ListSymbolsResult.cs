namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// The outcome of <see cref="ListSymbolsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListSymbolsResult
{
	private ListSymbolsResult()
	{
	}

	/// <summary>
	/// The symbols were listed.
	/// </summary>
	/// <param name="Symbols">The symbols, the forex pairs, the metals, then the index.</param>
	public sealed record SuccessResult(IReadOnlyList<SymbolRow> Symbols) : ListSymbolsResult;

	/// <summary>
	/// Creates the outcome of symbols that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="symbols">The symbols, the forex pairs, the metals, then the index.</param>
	public static ListSymbolsResult Success(IReadOnlyList<SymbolRow> symbols)
	{
		return new SuccessResult(symbols);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known symbol.
	/// </summary>
	/// <param name="UnknownSymbolNames">The names no known symbol has, in the order they were asked for.</param>
	/// <param name="KnownSymbolNames">The names of the known symbols.</param>
	public sealed record SymbolNotFoundResult(IReadOnlyList<string> UnknownSymbolNames, IReadOnlyList<string> KnownSymbolNames)
		: ListSymbolsResult;

	/// <summary>
	/// Creates the outcome of names that no known symbol has: a <see cref="SymbolNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSymbolNames">The names no known symbol has, in the order they were asked for.</param>
	/// <param name="knownSymbolNames">The names of the known symbols.</param>
	public static ListSymbolsResult SymbolNotFound(IReadOnlyList<string> unknownSymbolNames, IReadOnlyList<string> knownSymbolNames)
	{
		return new SymbolNotFoundResult(unknownSymbolNames, knownSymbolNames);
	}
}