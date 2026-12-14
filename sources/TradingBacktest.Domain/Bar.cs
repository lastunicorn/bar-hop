namespace DustInTheWind.TradingBacktest.Domain;

/// <summary>
/// One bar of historical data: the prices of an instrument over one period, from its open to its close.
/// </summary>
public sealed class Bar
{
	/// <summary>
	/// Creates a bar. Its open and close must be within its low-high range.
	/// </summary>
	/// <exception cref="ArgumentException">The low is above the high, or the open or the close is outside the low-high range.</exception>
	public Bar(DateTime time, decimal open, decimal high, decimal low, decimal close)
	{
		if (low > high)
		{
			throw new ArgumentException($"The low ({low}) is above the high ({high}).", nameof(low));
		}

		if (open < low || open > high)
		{
			throw new ArgumentException($"The open ({open}) is outside the low-high range ({low} - {high}).", nameof(open));
		}

		if (close < low || close > high)
		{
			throw new ArgumentException($"The close ({close}) is outside the low-high range ({low} - {high}).", nameof(close));
		}

		Time = time;
		Open = open;
		High = high;
		Low = low;
		Close = close;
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
}