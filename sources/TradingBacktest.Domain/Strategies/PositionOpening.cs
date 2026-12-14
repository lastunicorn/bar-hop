namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A position a strategy asks to open.
/// </summary>
public sealed record PositionOpening
{
	/// <summary>
	/// Asks for a position, with or without a time limit.
	/// </summary>
	/// <exception cref="ArgumentException">The time limit is less than one bar.</exception>
	public PositionOpening(Side side, int? closeAfterBars = null)
	{
		if (closeAfterBars < 1)
			throw new ArgumentOutOfRangeException(nameof(closeAfterBars), closeAfterBars, "A position is held for one bar at least.");

		Side = side;
		CloseAfterBars = closeAfterBars;
	}

	/// <summary>
	/// Whether the position profits from a rising or a falling price.
	/// </summary>
	public Side Side { get; }

	/// <summary>
	/// The time limit: the position is closed at the open of the bar that many bars after the one it was opened on,
	/// unless the strategy closes it first; <c>null</c> for none.
	/// </summary>
	public int? CloseAfterBars { get; }
}