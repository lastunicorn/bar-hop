namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The title of the table of the positions the backtest opened.
/// </summary>
internal static class PositionsTitle
{
	/// <summary>
	/// Creates the title, "EURUSD positions", or "Positions" for data that names no instrument.
	/// </summary>
	/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
	public static string Create(string? instrument)
	{
		return InstrumentTitle.Create(instrument, "positions");
	}
}