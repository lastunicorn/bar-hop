namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// The direction of a position, in a <see cref="PositionRow"/>: what price movement it profits from.
/// </summary>
public enum PositionSide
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