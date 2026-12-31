namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the instrument of the data is no known symbol, so that what a symbol gives, such as
/// the size of its pip, is not known of it.
/// </summary>
internal static class UnknownSymbolMessage
{
	/// <summary>
	/// Creates the warning.
	/// </summary>
	/// <param name="instrument">The name the data gives the instrument.</param>
	public static string Create(string instrument)
	{
		return $"'{instrument}' is not a known symbol: its pip size is not known.";
	}
}