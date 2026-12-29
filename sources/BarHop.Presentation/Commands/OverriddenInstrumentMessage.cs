namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The warning telling the user that the historical data names an instrument other than the symbol given, which the data
/// is taken to be of all the same.
/// </summary>
internal static class OverriddenInstrumentMessage
{
	/// <summary>
	/// Creates the warning.
	/// </summary>
	/// <param name="overriddenInstrument">The instrument the data names, which the symbol given overrides.</param>
	/// <param name="symbolName">The name of the symbol given.</param>
	public static string Create(string overriddenInstrument, string symbolName)
	{
		return $"The data instrument is '{overriddenInstrument}', using {symbolName} instead.";
	}
}