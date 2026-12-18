using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.Strategies;

/// <summary>
/// A strategy that trades at random. After each bar, about once every <see cref="AverageBarsBetweenPositions"/> bars,
/// it asks for a position with a random side, to be closed <see cref="MinBarsHeld"/> to <see cref="MaxBarsHeld"/>
/// bars later. Positions may overlap. The numbers come from <see cref="Random.Shared"/>.
/// </summary>
[Plugin("random")]
public sealed class RandomStrategy : IStrategy
{
	/// <summary>
	/// The average number of bars between two positions being opened.
	/// </summary>
	public const int AverageBarsBetweenPositions = 60;

	/// <summary>
	/// The fewest bars a position is held, unless the backtest closes it as remaining first.
	/// </summary>
	public const int MinBarsHeld = 30;

	/// <summary>
	/// The most bars a position is held.
	/// </summary>
	public const int MaxBarsHeld = 60;

	/// <inheritdoc/>
	public BarDecision Decide(Bar bar, IReadOnlyList<Position> openPositions)
	{
		Random random = Random.Shared;

		if (random.Next(AverageBarsBetweenPositions) != 0)
			return BarDecision.None;

		Side side = random.Next(2) == 0 ? Side.Long : Side.Short;
		int barsHeld = random.Next(MinBarsHeld, MaxBarsHeld + 1);

		return new BarDecision([new PositionOpening(side, barsHeld)], []);
	}
}