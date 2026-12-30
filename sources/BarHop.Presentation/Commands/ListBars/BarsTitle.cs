namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// The title of the table of the bars.
/// </summary>
/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
internal sealed class BarsTitle(string? instrument)
{
	/// <summary>
	/// Writes the title, "EURUSD bars", or "Bars" for data that names no instrument.
	/// </summary>
	public override string ToString()
	{
		return new InstrumentTitle(instrument, "bars").ToString();
	}
}