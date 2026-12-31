using System.Diagnostics;
using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// A backtest of one strategy. It goes through the bars, asks the strategy for its decision after each one, and
/// carries it out at the open of the next bar: first the closings, then the positions whose time limit is reached,
/// then the openings, each one opened only when the open is strictly between its levels, and kept as skipped otherwise.
/// During the bar, each open position, those just opened included, is closed when the bar reaches one of its levels:
/// the low reaching a long's stop loss or a short's take profit, the high a long's take profit or a short's stop loss.
/// It is closed at the level itself, even when the bar opens past it, at the bar's time, since the bar does not tell
/// when within it the level was reached, and a bar reaching both levels is settled by the ambiguity policy. The bars
/// may be given over several calls, in chronological order.
/// </summary>
/// <param name="strategy">The strategy to backtest.</param>
/// <param name="ambiguityPolicy">What to do with a position when one bar reaches both its levels.</param>
/// <exception cref="ArgumentException">The ambiguity policy is not a defined value.</exception>
public sealed class Backtest(IStrategy strategy, AmbiguityPolicy ambiguityPolicy = AmbiguityPolicy.Exclude)
{
	/// <summary>
	/// What to do with a position when one bar reaches both its levels.
	/// </summary>
	private readonly AmbiguityPolicy ambiguityPolicy = Enum.IsDefined(ambiguityPolicy)
		? ambiguityPolicy
		: throw new ArgumentException($"Unknown ambiguity policy: {ambiguityPolicy}.", nameof(ambiguityPolicy));

	/// <summary>
	/// The list of all positions opened so far, open or closed, in the order they were opened.
	/// </summary>
	private readonly List<Position> positions = [];

	/// <summary>
	/// The positions still open, in the order they were opened.
	/// </summary>
	private readonly List<Position> openPositions = [];

	/// <summary>
	/// The bar index at which each position should be closed, if it was opened with a time limit.
	/// </summary>
	private readonly Dictionary<Position, int> closeBarIndexes = new();

	/// <summary>
	/// The positions asked for that were not opened, in the order they were to be opened.
	/// </summary>
	private readonly List<SkippedOpening> skippedOpenings = [];

	/// <summary>
	/// The decision the strategy made after the last bar given, to be carried out at the open of the next bar.
	/// </summary>
	private BarDecision pendingDecision = BarDecision.None;

	/// <summary>
	/// The last bar given to the backtest, or <c>null</c> if no bar was given yet.
	/// </summary>
	private Bar? lastBar;

	/// <summary>
	/// The index of the last bar given to the backtest. It starts at 0, so the first bar given has index 1.
	/// </summary>
	private int barIndex;

	/// <summary>
	/// Every position opened so far, open or closed, in the order they were opened.
	/// </summary>
	public IReadOnlyList<Position> Positions => positions;

	/// <summary>
	/// The positions the strategy asked for that were not opened, since the open of the bar they were to be filled at
	/// was not strictly between their levels, in the order they were to be opened.
	/// </summary>
	public IReadOnlyList<SkippedOpening> SkippedOpenings => skippedOpenings;

	/// <summary>
	/// Goes through the bars, after those given in earlier calls. The positions still open after them stay open,
	/// until later bars or <see cref="CloseAllPositions"/> close them.
	/// </summary>
	/// <param name="bars">The bars, in chronological order. They are enumerated once.</param>
	/// <exception cref="InvalidOperationException">The strategy asked to close a position that is not open.</exception>
	public void Process(IEnumerable<Bar> bars)
	{
		foreach (Bar bar in bars)
			ProcessBar(bar);
	}

	private void ProcessBar(Bar bar)
	{
		foreach (Position position in pendingDecision.Closings)
			ClosePosition(position, bar.Time, bar.Open, PositionOutcome.ClosedByStrategy);

		List<Position> positionsReachingTimeLimit = closeBarIndexes
			.Where(x => x.Value == barIndex)
			.Select(x => x.Key)
			.ToList();

		foreach (Position position in positionsReachingTimeLimit)
			ClosePosition(position, bar.Time, bar.Open, PositionOutcome.TimeLimitReached);

		foreach (PositionOpening opening in pendingDecision.Openings)
			OpenPosition(opening, bar);

		foreach (Position position in openPositions.ToList())
			ClosePositionReachingALevel(position, bar);

		pendingDecision = strategy.Decide(bar, openPositions.ToList());
		lastBar = bar;
		barIndex++;
	}

	private void ClosePosition(Position position, DateTime time, decimal price, PositionOutcome outcome)
	{
		RemoveOpenPosition(position);
		position.Close(time, price, outcome);
	}

	private void RemoveOpenPosition(Position position)
	{
		if (!openPositions.Remove(position))
			throw new InvalidOperationException($"The position opened at {position.OpenTime} is not open in this backtest.");

		closeBarIndexes.Remove(position);
	}

	private void OpenPosition(PositionOpening opening, Bar bar)
	{
		if (!opening.CanOpenAt(bar.Open))
		{
			skippedOpenings.Add(new SkippedOpening(opening, bar.Time, bar.Open));
			return;
		}

		Position position = new(opening.Side, bar.Time, bar.Open, opening.StopLoss, opening.TakeProfit);
		positions.Add(position);
		openPositions.Add(position);

		if (opening.CloseAfterBars is int closeAfterBars)
			closeBarIndexes.Add(position, barIndex + closeAfterBars);
	}

	private void ClosePositionReachingALevel(Position position, Bar bar)
	{
		switch ((FindStopLossReached(position, bar), FindTakeProfitReached(position, bar)))
		{
			case (decimal stopLoss, decimal takeProfit):
				CloseAmbiguousPosition(position, bar.Time, stopLoss, takeProfit);
				break;

			case (decimal stopLoss, null):
				ClosePosition(position, bar.Time, stopLoss, PositionOutcome.StopLossHit);
				break;

			case (null, decimal takeProfit):
				ClosePosition(position, bar.Time, takeProfit, PositionOutcome.TakeProfitHit);
				break;
		}
	}

	/// <summary>
	/// The stop loss of the position, when the bar reaches it, its low for a long and its high for a short, or
	/// <c>null</c> when it does not, or the position has none.
	/// </summary>
	private static decimal? FindStopLossReached(Position position, Bar bar)
	{
		if (position.StopLoss is not decimal stopLoss)
			return null;

		bool isReached = position.Side == Side.Long
			? bar.Low <= stopLoss
			: bar.High >= stopLoss;

		return isReached ? stopLoss : null;
	}

	/// <summary>
	/// The take profit of the position, when the bar reaches it, its high for a long and its low for a short, or
	/// <c>null</c> when it does not, or the position has none.
	/// </summary>
	private static decimal? FindTakeProfitReached(Position position, Bar bar)
	{
		if (position.TakeProfit is not decimal takeProfit)
			return null;

		bool isReached = position.Side == Side.Long
			? bar.High >= takeProfit
			: bar.Low <= takeProfit;

		return isReached ? takeProfit : null;
	}

	private void CloseAmbiguousPosition(Position position, DateTime time, decimal stopLoss, decimal takeProfit)
	{
		switch (ambiguityPolicy)
		{
			case AmbiguityPolicy.Exclude:
				RemoveOpenPosition(position);
				position.CloseAmbiguous(time);
				break;

			case AmbiguityPolicy.AssumeStopLoss:
				ClosePosition(position, time, stopLoss, PositionOutcome.StopLossHit);
				break;

			case AmbiguityPolicy.AssumeTakeProfit:
				ClosePosition(position, time, takeProfit, PositionOutcome.TakeProfitHit);
				break;

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// Closes the positions still open, at the close of the last bar given, as <see cref="PositionOutcome.EndOfData"/>,
	/// and drops what the strategy decided after it. Does nothing when no position is open.
	/// </summary>
	public void CloseAllPositions()
	{
		pendingDecision = BarDecision.None;

		// With no bar given yet, no position was opened either.
		if (lastBar is null)
			return;

		foreach (Position position in openPositions)
			position.Close(lastBar.Time, lastBar.Close, PositionOutcome.EndOfData);

		openPositions.Clear();
		closeBarIndexes.Clear();
	}
}