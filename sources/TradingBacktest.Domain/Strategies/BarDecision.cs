namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// What a strategy decides after a bar: the positions to open and those to close, at the open of the next bar.
/// </summary>
/// <param name="Openings">The positions to open.</param>
/// <param name="Closings">The open positions to close.</param>
public sealed record BarDecision(
	IReadOnlyList<PositionOpening> Openings,
	IReadOnlyList<Position> Closings)
{
	/// <summary>
	/// Nothing to open nor to close.
	/// </summary>
	public static BarDecision None { get; } = new([], []);
}