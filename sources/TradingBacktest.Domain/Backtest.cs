using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.Domain;

/// <summary>
/// A backtest of one strategy. It goes through the bars, asks the strategy for its decision after each one, and
/// carries it out at the open of the next bar: first the closings, then the positions whose time limit is reached,
/// then the openings. The bars may be given over several calls, in chronological order.
/// </summary>
public sealed class Backtest(IStrategy strategy)
{
	private readonly List<Position> positions = [];
	private readonly List<Position> openPositions = [];
	private readonly Dictionary<Position, int> closeBarIndexes = new();
	private BarDecision pendingDecision = BarDecision.None;
	private Bar? lastBar;
	private int barIndex;

	/// <summary>
	/// Every position opened so far, open or closed, in the order they were opened.
	/// </summary>
	public IReadOnlyList<Position> Positions => positions;

	/// <summary>
	/// Goes through the bars, after those given in earlier calls.
	/// </summary>
	/// <param name="bars">The bars, in chronological order. They are enumerated once.</param>
	/// <param name="closeRemainingPositions">
	/// Whether to close the positions still open after the bars, as <see cref="CloseRemainingPositions"/> does.
	/// </param>
	/// <exception cref="InvalidOperationException">The strategy asked to close a position that is not open.</exception>
	public void Process(IEnumerable<Bar> bars, bool closeRemainingPositions = false)
	{
		foreach (Bar bar in bars)
			ProcessBar(bar);

		if (closeRemainingPositions)
			CloseRemainingPositions();
	}

	private void ProcessBar(Bar bar)
	{
		foreach (Position position in pendingDecision.Closings)
			ClosePosition(position, bar);

		List<Position> positionsReachingTimeLimit = closeBarIndexes
			.Where(x => x.Value == barIndex)
			.Select(x => x.Key)
			.ToList();

		foreach (Position position in positionsReachingTimeLimit)
			ClosePosition(position, bar);

		foreach (PositionOpening opening in pendingDecision.Openings)
			OpenPosition(opening, bar);

		pendingDecision = strategy.Decide(bar, openPositions.ToList());
		lastBar = bar;
		barIndex++;
	}

	private void ClosePosition(Position position, Bar bar)
	{
		if (!openPositions.Remove(position))
			throw new InvalidOperationException($"The position opened at {position.OpenTime} is not open in this backtest.");

		closeBarIndexes.Remove(position);
		position.Close(bar.Time, bar.Open);
	}

	private void OpenPosition(PositionOpening opening, Bar bar)
	{
		Position position = new(opening.Side, bar.Time, bar.Open);
		positions.Add(position);
		openPositions.Add(position);

		if (opening.CloseAfterBars is int closeAfterBars)
			closeBarIndexes.Add(position, barIndex + closeAfterBars);
	}

	/// <summary>
	/// Closes the positions still open, at the close of the last bar given, and drops what the strategy decided
	/// after it. Does nothing when no position is open.
	/// </summary>
	public void CloseRemainingPositions()
	{
		pendingDecision = BarDecision.None;

		// With no bar given yet, no position was opened either.
		if (lastBar is null)
			return;

		foreach (Position position in openPositions)
			position.Close(lastBar.Time, lastBar.Close);

		openPositions.Clear();
		closeBarIndexes.Clear();
	}
}