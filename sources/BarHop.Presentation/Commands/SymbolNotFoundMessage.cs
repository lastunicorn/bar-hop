namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user which of the symbol names asked for are the names of no known symbol.
/// </summary>
internal static class SymbolNotFoundMessage
{
	/// <summary>
	/// Creates the message, which lists the known names.
	/// </summary>
	/// <param name="unknownSymbolNames">The names no known symbol has, in the order they were asked for.</param>
	/// <param name="knownSymbolNames">The names of the known symbols.</param>
	public static string Create(IReadOnlyList<string> unknownSymbolNames, IReadOnlyList<string> knownSymbolNames)
	{
		string unknownSymbols = unknownSymbolNames.Count == 1
			? $"There is no symbol named '{unknownSymbolNames[0]}'."
			: $"There are no symbols named {string.Join(", ", unknownSymbolNames.Select(x => $"'{x}'"))}.";

		return $"{unknownSymbols} The symbols are: {string.Join(", ", knownSymbolNames)}.";
	}
}