using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.UseCases.Tests.RunBacktest;

/// <summary>
/// A strategy for the tests, which asks for one long position after the first bar, with no time limit, and never
/// closes it, so that it is opened at the open of the second bar and still open after the last one.
/// </summary>
[Plugin("long-after-first-bar")]
public sealed class LongAfterFirstBarStrategy : IStrategy
{
	/// <summary>
	/// Whether the position was asked for already.
	/// </summary>
	private bool hasAsked;

	/// <inheritdoc/>
	public BarDecision Decide(Bar bar, IReadOnlyList<Position> openPositions)
	{
		if (hasAsked)
			return BarDecision.None;

		hasAsked = true;
		return new BarDecision([new PositionOpening(Side.Long)], []);
	}
}