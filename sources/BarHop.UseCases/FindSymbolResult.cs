using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="SymbolSteps.FindSymbol"/> returns: one of the records nested in it, which each use case turns into its
/// own outcome.
/// </summary>
internal abstract record FindSymbolResult
{
	private FindSymbolResult()
	{
	}

	/// <summary>
	/// The symbol was found, or none was asked for.
	/// </summary>
	/// <param name="Symbol">The known symbol having the name asked for, or <c>null</c> when no name was asked for.</param>
	public sealed record SuccessResult(Symbol? Symbol) : FindSymbolResult;

	/// <summary>
	/// Creates the outcome of a symbol that was found, or of none asked for: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="symbol">The known symbol having the name asked for, or <c>null</c> when no name was asked for.</param>
	public static FindSymbolResult Success(Symbol? symbol)
	{
		return new SuccessResult(symbol);
	}

	/// <summary>
	/// The name asked for is the name of no known symbol.
	/// </summary>
	/// <param name="UnknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="KnownSymbolNames">The names of the known symbols.</param>
	public sealed record SymbolNotFoundResult(string UnknownSymbolName, IReadOnlyList<string> KnownSymbolNames)
		: FindSymbolResult;

	/// <summary>
	/// Creates the outcome of a name that no known symbol has: a <see cref="SymbolNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="knownSymbolNames">The names of the known symbols.</param>
	public static FindSymbolResult SymbolNotFound(string unknownSymbolName, IReadOnlyList<string> knownSymbolNames)
	{
		return new SymbolNotFoundResult(unknownSymbolName, knownSymbolNames);
	}
}