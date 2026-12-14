namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A trading strategy: decides, bar by bar, which positions to open, and when to close them.
/// It keeps its open positions between calls, so one instance serves one backtest, given its bars in one or more calls.
/// </summary>
public interface IStrategy
{
	/// <summary>
	/// Goes through the bars and creates the positions the strategy opens on them.
	/// The positions still open from earlier calls may be closed on these bars.
	/// </summary>
	/// <param name="bars">
	/// The bars, in chronological order, following those given in earlier calls. They are enumerated once.
	/// </param>
	/// <param name="closeRemainingPositions">
	/// Whether to close the positions still open after the bars, as <see cref="CloseRemainingPositions"/> does.
	/// </param>
	/// <returns>
	/// The positions opened on these bars, in the order they were opened.
	/// Those still open are closed by later calls.
	/// </returns>
	IReadOnlyList<Position> CreatePositions(IEnumerable<Bar> bars, bool closeRemainingPositions = false);

	/// <summary>
	/// Closes the positions still open, at the close of the last bar given. Does nothing when none is open.
	/// </summary>
	void CloseRemainingPositions();
}