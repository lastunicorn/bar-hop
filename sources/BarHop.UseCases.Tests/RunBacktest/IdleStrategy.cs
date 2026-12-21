using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.UseCases.Tests.RunBacktest;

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