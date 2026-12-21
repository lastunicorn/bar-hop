namespace DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

/// <summary>
/// Where the historical bars a backtest runs on come from.
/// </summary>
public interface IBarSource
{
	/// <summary>
	/// Gives the bars, synchronously, in chronological order: each one starts after the one before it, and has its
	/// open and close within its low-high range. They may be produced while they are enumerated, and a new enumeration
	/// may give other bars, so a caller enumerates them once. A source without bars gives none. There is no expected
	/// failure.
	/// </summary>
	/// <returns>The bars, as plain data, for the caller to turn into the domain's bars.</returns>
	IEnumerable<BarDto> GetBars();
}