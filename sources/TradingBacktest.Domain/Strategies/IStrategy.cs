namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A trading strategy: decides, bar by bar, which positions to open, and when to close them.
/// </summary>
public interface IStrategy
{
	/// <summary>
	/// Goes through the bars and creates the positions the strategy opens on them.
	/// </summary>
	/// <param name="bars">The bars, in chronological order. They are enumerated once.</param>
	/// <returns>
	/// The positions, in the order they were opened. Each one is closed, at the latest at the end of the bars.
	/// </returns>
	IReadOnlyList<Position> CreatePositions(IEnumerable<Bar> bars);
}