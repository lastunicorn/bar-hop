namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the instrument of the data is no known symbol, so that its prices are written as the
/// data writes them, rather than with the decimals of a symbol.
/// </summary>
internal static class UnknownSymbolMessage
{
	/// <summary>
	/// Creates the warning.
	/// </summary>
	/// <param name="instrument">The name the data gives the instrument.</param>
	public static string Create(string instrument)
	{
		return $"'{instrument}' is not a known symbol: the prices are displayed as the data writes them.";
	}
}