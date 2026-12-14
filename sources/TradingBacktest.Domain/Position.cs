namespace DustInTheWind.TradingBacktest.Domain;

/// <summary>
/// One trade: opened at a time and a price, then closed at a later time and another price.
/// Prices are in the instrument's price units.
/// </summary>
public sealed class Position
{
	/// <summary>
	/// Opens a position.
	/// </summary>
	/// <exception cref="ArgumentException">The side is not a defined value.</exception>
	public Position(Side side, DateTime openTime, decimal openPrice)
	{
		if (!Enum.IsDefined(side))
		{
			throw new ArgumentException($"Unknown side: {side}.", nameof(side));
		}

		Side = side;
		OpenTime = openTime;
		OpenPrice = openPrice;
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
	/// When the position was closed; <c>null</c> while it is open.
	/// </summary>
	public DateTime? CloseTime { get; private set; }

	/// <summary>
	/// The price the position was closed at; <c>null</c> while it is open.
	/// </summary>
	public decimal? ClosePrice { get; private set; }

	/// <summary>
	/// Whether the position was closed.
	/// </summary>
	public bool IsClosed => CloseTime is not null;

	/// <summary>
	/// The price difference earned, in price units, negative for a loss; <c>null</c> while the position is open.
	/// </summary>
	public decimal? Profit => Side == Side.Long
		? ClosePrice - OpenPrice
		: OpenPrice - ClosePrice;

	/// <summary>
	/// Closes the position. A position is closed only once.
	/// </summary>
	/// <exception cref="InvalidOperationException">The position is already closed.</exception>
	/// <exception cref="ArgumentException">The close time is before the open time.</exception>
	public void Close(DateTime closeTime, decimal closePrice)
	{
		if (IsClosed)
		{
			throw new InvalidOperationException($"The position opened at {OpenTime} is already closed.");
		}

		if (closeTime < OpenTime)
		{
			throw new ArgumentException($"The close time ({closeTime}) is before the open time ({OpenTime}).", nameof(closeTime));
		}

		CloseTime = closeTime;
		ClosePrice = closePrice;
	}
}