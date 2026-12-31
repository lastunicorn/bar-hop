namespace DustInTheWind.BarHop.Domain.Strategies;

/// <summary>
/// A position a strategy asks to open, at the open of the next bar, with or without a time limit, a stop loss and a
/// take profit. The levels are prices, which the strategy takes from the bars it was given, so that the open they are
/// to be filled at, which it does not know yet, may be past one of them: the backtest then does not open it.
/// </summary>
public sealed record PositionOpening
{
	/// <summary>
	/// Asks for a position, with or without a time limit, a stop loss and a take profit.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException">The time limit is less than one bar.</exception>
	/// <exception cref="ArgumentException">
	/// The stop loss and the take profit are on the wrong sides of each other: for a long, the stop loss is not below the
	/// take profit, and for a short, not above it.
	/// </exception>
	public PositionOpening(Side side, int? closeAfterBars = null, decimal? stopLoss = null, decimal? takeProfit = null)
	{
		if (closeAfterBars < 1)
			throw new ArgumentOutOfRangeException(nameof(closeAfterBars), closeAfterBars, "A position is held for one bar at least.");

		if (stopLoss is not null && takeProfit is not null)
		{
			bool areOnTheirSides = side == Side.Long
				? stopLoss < takeProfit
				: stopLoss > takeProfit;

			if (!areOnTheirSides)
				throw new ArgumentException($"The stop loss ({stopLoss}) of a {side} position is on the wrong side of its take profit ({takeProfit}).", nameof(stopLoss));
		}

		Side = side;
		CloseAfterBars = closeAfterBars;
		StopLoss = stopLoss;
		TakeProfit = takeProfit;
	}

	/// <summary>
	/// Whether the position profits from a rising or a falling price.
	/// </summary>
	public Side Side { get; }

	/// <summary>
	/// The time limit: the position is closed at the open of the bar that many bars after the one it was opened on,
	/// unless the strategy closes it first, or a level is reached; <c>null</c> for none.
	/// </summary>
	public int? CloseAfterBars { get; }

	/// <summary>
	/// The price the position is closed at, at a loss, once a bar reaches it: below the open for a long, above it for a
	/// short; <c>null</c> for none.
	/// </summary>
	public decimal? StopLoss { get; }

	/// <summary>
	/// The price the position is closed at, at a profit, once a bar reaches it: above the open for a long, below it for
	/// a short; <c>null</c> for none.
	/// </summary>
	public decimal? TakeProfit { get; }

	/// <summary>
	/// Whether the position can be opened at a price: whether the price is strictly between its levels, those it has,
	/// above the stop loss and below the take profit for a long, the other way round for a short.
	/// </summary>
	public bool CanOpenAt(decimal price)
	{
		return Position.AreLevelsAround(Side, price, StopLoss, TakeProfit);
	}
}