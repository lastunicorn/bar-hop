namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// One trade: opened at a time and a price, with or without a stop loss and a take profit, then closed at a later time
/// and another price, or at no price when it ended <see cref="PositionOutcome.Ambiguous"/>, its outcome telling how.
/// Prices are in the instrument's price units.
/// </summary>
public sealed class Position
{
	/// <summary>
	/// Opens a position, its open price strictly between its levels, those it has: above the stop loss and below the
	/// take profit for a long, the other way round for a short.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The side is not a defined value, or the open price is not strictly between the levels.
	/// </exception>
	public Position(Side side, DateTime openTime, decimal openPrice, decimal? stopLoss = null,
		decimal? takeProfit = null)
	{
		if (!Enum.IsDefined(side))
			throw new ArgumentException($"Unknown side: {side}.", nameof(side));

		if (!AreLevelsAround(side, openPrice, stopLoss, takeProfit))
			throw new ArgumentException($"The open price ({openPrice}) of a {side} position is not between its stop loss ({stopLoss}) and its take profit ({takeProfit}).", nameof(openPrice));

		Side = side;
		OpenTime = openTime;
		OpenPrice = openPrice;
		StopLoss = stopLoss;
		TakeProfit = takeProfit;
	}

	/// <summary>
	/// Whether a price is strictly between the levels given, those that are not <c>null</c>, on their sides for a
	/// position of the side given: above the stop loss and below the take profit for a long, the other way round for a
	/// short.
	/// </summary>
	internal static bool AreLevelsAround(Side side, decimal price, decimal? stopLoss, decimal? takeProfit)
	{
		return side == Side.Long
			? (stopLoss is null || stopLoss < price) && (takeProfit is null || price < takeProfit)
			: (stopLoss is null || stopLoss > price) && (takeProfit is null || price > takeProfit);
	}

	/// <summary>
	/// Whether the position profits from a rising or a falling price.
	/// </summary>
	public Side Side { get; }

	/// <summary>
	/// When the position was opened.
	/// </summary>
	public DateTime OpenTime { get; }

	/// <summary>
	/// The price the position was opened at.
	/// </summary>
	public decimal OpenPrice { get; }

	/// <summary>
	/// The price the position is closed at, at a loss, once a bar reaches it; <c>null</c> for none.
	/// </summary>
	public decimal? StopLoss { get; }

	/// <summary>
	/// The price the position is closed at, at a profit, once a bar reaches it; <c>null</c> for none.
	/// </summary>
	public decimal? TakeProfit { get; }

	/// <summary>
	/// When the position was closed; <c>null</c> while it is open.
	/// </summary>
	public DateTime? CloseTime { get; private set; }

	/// <summary>
	/// The price the position was closed at; <c>null</c> while it is open, or when it ended
	/// <see cref="PositionOutcome.Ambiguous"/>.
	/// </summary>
	public decimal? ClosePrice { get; private set; }

	/// <summary>
	/// How the position ended; <c>null</c> while it is open.
	/// </summary>
	public PositionOutcome? Outcome { get; private set; }

	/// <summary>
	/// Whether the position was closed.
	/// </summary>
	public bool IsClosed => Outcome is not null;

	/// <summary>
	/// The price difference earned, in price units, negative for a loss; <c>null</c> while the position is open, or when
	/// it ended <see cref="PositionOutcome.Ambiguous"/>.
	/// </summary>
	public decimal? Profit => Side == Side.Long
		? ClosePrice - OpenPrice
		: OpenPrice - ClosePrice;

	/// <summary>
	/// Closes the position at a price. A position is closed only once.
	/// </summary>
	/// <exception cref="InvalidOperationException">The position is already closed.</exception>
	/// <exception cref="ArgumentException">
	/// The close time is before the open time, or the outcome is not a defined value, or is
	/// <see cref="PositionOutcome.Ambiguous"/>, which has no price: <see cref="CloseAmbiguous"/> closes so.
	/// </exception>
	public void Close(DateTime closeTime, decimal closePrice, PositionOutcome outcome)
	{
		if (!Enum.IsDefined(outcome))
			throw new ArgumentException($"Unknown outcome: {outcome}.", nameof(outcome));

		if (outcome == PositionOutcome.Ambiguous)
			throw new ArgumentException("An ambiguous position is closed at no price.", nameof(outcome));

		CloseAt(closeTime, closePrice, outcome);
	}

	private void CloseAt(DateTime closeTime, decimal? closePrice, PositionOutcome outcome)
	{
		if (IsClosed)
			throw new InvalidOperationException($"The position opened at {OpenTime} is already closed.");

		if (closeTime < OpenTime)
			throw new ArgumentException($"The close time ({closeTime}) is before the open time ({OpenTime}).", nameof(closeTime));

		CloseTime = closeTime;
		ClosePrice = closePrice;
		Outcome = outcome;
	}

	/// <summary>
	/// Closes the position as <see cref="PositionOutcome.Ambiguous"/>, at no price, so that it has no profit. A position
	/// is closed only once.
	/// </summary>
	/// <exception cref="InvalidOperationException">The position is already closed.</exception>
	/// <exception cref="ArgumentException">The close time is before the open time.</exception>
	public void CloseAmbiguous(DateTime closeTime)
	{
		CloseAt(closeTime, null, PositionOutcome.Ambiguous);
	}
}