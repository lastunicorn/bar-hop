using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.UseCases.Tests.RunBacktest;

/// <summary>
/// A strategy for the tests, which never trades.
/// </summary>
[Plugin("idle")]
public sealed class IdleStrategy : IStrategy
{
	/// <inheritdoc/>
	public BarDecision Decide(Bar bar, IReadOnlyList<Position> openPositions)
	{
		return BarDecision.None;
	}
}