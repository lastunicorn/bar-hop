namespace DustInTheWind.TradingBacktest.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// The side of the prices a Dukascopy export holds.
/// </summary>
internal enum PriceSide
{
	/// <summary>
	/// The bid prices: those at which the instrument is sold.
	/// </summary>
	Bid,

	/// <summary>
	/// The ask prices: those at which the instrument is bought.
	/// </summary>
	Ask
}