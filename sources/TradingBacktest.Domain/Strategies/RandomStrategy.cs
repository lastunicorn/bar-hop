namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A strategy that trades at random. On each bar, it opens a position with a random side, about once every
/// <see cref="AverageBarsBetweenPositions"/> bars, and closes it <see cref="MinBarsHeld"/> to
/// <see cref="MaxBarsHeld"/> bars later. Positions may overlap. They are opened and closed at the open of their bar,
/// except those still open at the end of the bars, which are closed at the close of the last bar.
/// The numbers come from <see cref="Random.Shared"/>.
/// </summary>
public sealed class RandomStrategy : IStrategy
{
	/// <summary>
	/// The average number of bars between two positions being opened.
	/// </summary>
	public const int AverageBarsBetweenPositions = 60;

	/// <summary>
	/// The fewest bars a position is held, unless the bars end first.
	/// </summary>
	public const int MinBarsHeld = 30;

	/// <summary>
	/// The most bars a position is held.
	/// </summary>
	public const int MaxBarsHeld = 60;

	/// <inheritdoc/>
	public IReadOnlyList<Position> CreatePositions(IEnumerable<Bar> bars)
	{
		Random random = Random.Shared;
		List<Position> positions = [];
		List<(Position Position, int CloseBarIndex)> openPositions = [];
		Bar? lastBar = null;
		int barIndex = 0;

		foreach (Bar bar in bars)
		{
			foreach ((Position position, int closeBarIndex) in openPositions)
			{
				if (closeBarIndex == barIndex)
				{
					position.Close(bar.Time, bar.Open);
				}
			}

			openPositions.RemoveAll(openPosition => openPosition.Position.IsClosed);

			if (random.Next(AverageBarsBetweenPositions) == 0)
			{
				Side side = random.Next(2) == 0 ? Side.Long : Side.Short;
				Position position = new(side, bar.Time, bar.Open);
				positions.Add(position);

				int closeBarIndex = barIndex + random.Next(MinBarsHeld, MaxBarsHeld + 1);
				openPositions.Add((position, closeBarIndex));
			}

			lastBar = bar;
			barIndex++;
		}

		if (lastBar is not null)
		{
			foreach ((Position position, _) in openPositions)
			{
				position.Close(lastBar.Time, lastBar.Close);
			}
		}

		return positions;
	}
}