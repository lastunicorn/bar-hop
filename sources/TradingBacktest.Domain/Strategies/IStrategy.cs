namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A trading strategy: decides which positions to open, and when.
/// </summary>
public interface IStrategy
{
	/// <summary>
	/// Creates the positions the strategy opens.
	/// </summary>
	/// <returns>The positions, in the order they were opened.</returns>
	IReadOnlyList<Position> CreatePositions();
}