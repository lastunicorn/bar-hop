namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The title of the table of the positions the backtest opened.
/// </summary>
/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
internal sealed class PositionsTitle(string? instrument)
{
	/// <summary>
	/// Writes the title, "EURUSD positions", or "Positions" for data that names no instrument.
	/// </summary>
	public override string ToString()
	{
		return new InstrumentTitle(instrument, "positions").ToString();
	}
}