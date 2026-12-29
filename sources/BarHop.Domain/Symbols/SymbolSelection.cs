namespace DustInTheWind.BarHop.Domain.Symbols;

/// <summary>
/// The known symbols selected by their names, and the names asked for that no known symbol has.
/// </summary>
/// <param name="Symbols">The symbols having one of the names, each one once, in the order of <see cref="KnownSymbols.All"/>.</param>
/// <param name="UnknownNames">The names no known symbol has, each one once, in the order they were asked for.</param>
public sealed record SymbolSelection(IReadOnlyList<Symbol> Symbols, IReadOnlyList<string> UnknownNames);