namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The title of the table of the bars.
/// </summary>
internal static class BarsTitle
{
	/// <summary>
	/// Creates the title, "EURUSD bars", or "Bars" for data that names no instrument.
	/// </summary>
	/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
	public static string Create(string? instrument)
	{
		return InstrumentTitle.Create(instrument, "bars");
	}
}