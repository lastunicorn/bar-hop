using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.UseCases.Tests.RunBacktest;

/// <summary>
/// A strategy for the tests, which asks for one long position after the first bar, with the stop loss
/// <see cref="StopLoss"/>, the take profit <see cref="TakeProfit"/> and a time limit of one bar, so that it is opened at
/// the open of the second bar, when that open is between the levels, and closed at the open of the third, unless the
/// second reaches a level.
/// </summary>
[Plugin("long-with-levels-after-first-bar")]
public sealed class LongWithLevelsAfterFirstBarStrategy : IStrategy
{
	/// <summary>
	/// The stop loss of the position asked for.
	/// </summary>
	public const decimal StopLoss = 1.10000m;

	/// <summary>
	/// The take profit of the position asked for.
	/// </summary>
	public const decimal TakeProfit = 1.10030m;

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
		return new BarDecision([new PositionOpening(Side.Long, 1, StopLoss, TakeProfit)], []);
	}
}