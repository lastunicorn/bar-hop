namespace DustInTheWind.TradingBacktest.Domain;

/// <summary>
/// One bar of historical data: the prices of an instrument over one period, from its open to its close, with the
/// volumes and the spread of the period, when the data records them.
/// </summary>
public sealed class Bar
{
	/// <summary>
	/// Creates a bar. Its open and close must be within its low-high range, and its volumes and its spread, when known,
	/// must not be negative.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The low is above the high, the open or the close is outside the low-high range, or a volume or the spread is
	/// negative.
	/// </exception>
	public Bar(
		DateTime time,
		decimal open,
		decimal high,
		decimal low,
		decimal close,
		long? tickVolume,
		long? realVolume,
		decimal? spread)
	{
		if (low > high)
			throw new ArgumentException($"The low ({low}) is above the high ({high}).", nameof(low));

		if (open < low || open > high)
			throw new ArgumentException($"The open ({open}) is outside the low-high range ({low} - {high}).", nameof(open));

		if (close < low || close > high)
			throw new ArgumentException($"The close ({close}) is outside the low-high range ({low} - {high}).", nameof(close));

		if (tickVolume < 0)
			throw new ArgumentException($"The tick volume ({tickVolume}) is negative.", nameof(tickVolume));

		if (realVolume < 0)
			throw new ArgumentException($"The real volume ({realVolume}) is negative.", nameof(realVolume));

		if (spread < 0)
			throw new ArgumentException($"The spread ({spread}) is negative.", nameof(spread));

		Time = time;
		Open = open;
		High = high;
		Low = low;
		Close = close;
		TickVolume = tickVolume;
		RealVolume = realVolume;
		Spread = spread;
	}

	/// <summary>
	/// The time the bar's period starts.
	/// </summary>
	public DateTime Time { get; }

	/// <summary>
	/// The first price of the period.
	/// </summary>
	public decimal Open { get; }

	/// <summary>
	/// The highest price of the period.
	/// </summary>
	public decimal High { get; }

	/// <summary>
	/// The lowest price of the period.
	/// </summary>
	public decimal Low { get; }

	/// <summary>
	/// The last price of the period.
	/// </summary>
	public decimal Close { get; }

	/// <summary>
	/// The number of ticks of the period, each one a change of the price, or <c>null</c> if the data does not record
	/// it.
	/// </summary>
	public long? TickVolume { get; }

	/// <summary>
	/// The volume traded over the period, in the unit the data counts it in, such as lots or contracts, or <c>null</c>
	/// if the data does not record it.
	/// </summary>
	public long? RealVolume { get; }

	/// <summary>
	/// The difference between the ask and the bid prices over the period, in the unit of the prices, as the data
	/// measures it, or <c>null</c> if the data does not record it.
	/// </summary>
	public decimal? Spread { get; }
}