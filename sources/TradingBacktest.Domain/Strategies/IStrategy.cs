namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A trading strategy: decides, bar by bar, which positions to open and which to close.
/// A <see cref="Backtest"/> asks for its decision after each bar, in chronological order, and carries it out at the
/// open of the next bar. A strategy may keep state between bars, so one instance serves one backtest.
/// </summary>
public interface IStrategy
{
	/// <summary>
	/// Decides what to do after a bar.
	/// </summary>
	/// <param name="bar">The bar that just ended.</param>
	/// <param name="openPositions">
	/// The positions open at the end of the bar. The strategy closes one by asking for it in its decision.
	/// </param>
	/// <returns>The positions to open, and those to close, at the open of the next bar.</returns>
	BarDecision Decide(Bar bar, IReadOnlyList<Position> openPositions);
}