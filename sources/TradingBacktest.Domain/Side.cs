namespace DustInTheWind.TradingBacktest.Domain;

/// <summary>
/// The direction of a position: what price movement it profits from.
/// </summary>
public enum Side
{
	/// <summary>
	/// Bought first, sold at the close: profits when the price rises.
	/// </summary>
	Long,

	/// <summary>
	/// Sold first, bought back at the close: profits when the price falls.
	/// </summary>
	Short
}