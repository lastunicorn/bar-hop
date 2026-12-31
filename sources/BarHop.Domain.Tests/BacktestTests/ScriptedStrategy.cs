using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain.Tests.BacktestTests;

/// <summary>
/// A strategy for the tests, which does what its script tells it to, bar by bar: after the bars it names by their
/// index, from 0, it asks for the positions it was told to, or closes every position open. It records the positions it
/// was given open after each bar.
/// </summary>
internal sealed class ScriptedStrategy : IStrategy
{
	/// <summary>
	/// The positions to ask for after each bar, by the index of the bar.
	/// </summary>
	private readonly Dictionary<int, List<PositionOpening>> openings = new();

	/// <summary>
	/// The indexes of the bars after which every position open is to be closed.
	/// </summary>
	private readonly HashSet<int> closingBarIndexes = [];

	/// <summary>
	/// The positions given open after each bar, by the index of the bar.
	/// </summary>
	private readonly List<IReadOnlyList<Position>> openPositionsGiven = [];

	/// <summary>
	/// The positions the strategy was given open after each bar, by the index of the bar.
	/// </summary>
	public IReadOnlyList<IReadOnlyList<Position>> OpenPositionsGiven => openPositionsGiven;

	/// <summary>
	/// Tells the strategy to ask for a position after a bar, besides those it was told to already.
	/// </summary>
	/// <param name="barIndex">The index of the bar, from 0.</param>
	/// <param name="opening">The position to ask for.</param>
	/// <returns>The strategy itself.</returns>
	public ScriptedStrategy OpenAfterBar(int barIndex, PositionOpening opening)
	{
		if (!openings.TryGetValue(barIndex, out List<PositionOpening>? barOpenings))
		{
			barOpenings = [];
			openings.Add(barIndex, barOpenings);
		}

		barOpenings.Add(opening);
		return this;
	}

	/// <summary>
	/// Tells the strategy to close every position open after a bar.
	/// </summary>
	/// <param name="barIndex">The index of the bar, from 0.</param>
	/// <returns>The strategy itself.</returns>
	public ScriptedStrategy CloseAllAfterBar(int barIndex)
	{
		closingBarIndexes.Add(barIndex);
		return this;
	}

	/// <inheritdoc/>
	public BarDecision Decide(Bar bar, IReadOnlyList<Position> openPositions)
	{
		int barIndex = openPositionsGiven.Count;
		openPositionsGiven.Add(openPositions);

		IReadOnlyList<PositionOpening> barOpenings = openings.GetValueOrDefault(barIndex) ?? [];
		IReadOnlyList<Position> closings = closingBarIndexes.Contains(barIndex) ? openPositions : [];

		return new BarDecision(barOpenings, closings);
	}
}