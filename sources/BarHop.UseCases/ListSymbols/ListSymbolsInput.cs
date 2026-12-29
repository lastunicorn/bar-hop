namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// The input of <see cref="ListSymbolsUseCase"/>.
/// </summary>
/// <param name="SymbolNames">
/// The names of the symbols to list, case ignored, or none for every known symbol.
/// </param>
public sealed record ListSymbolsInput(IReadOnlyList<string> SymbolNames);