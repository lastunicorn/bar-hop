namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// A strategy that opens positions at random: a random number of them, each with a random side,
/// at random times and prices. Each position is closed before the next one is opened.
/// The numbers come from <see cref="Random.Shared"/>.
/// </summary>
public sealed class RandomStrategy : IStrategy
{
	private const decimal FirstPrice = 1.10000m;
	private const decimal PriceStep = 0.00001m;

	private static readonly DateTime FirstOpenTime = new(2026, 1, 5, 9, 0, 0);

	/// <inheritdoc/>
	public IReadOnlyList<Position> CreatePositions()
	{
		Random random = Random.Shared;
		List<Position> positions = [];
		DateTime time = FirstOpenTime;
		decimal price = FirstPrice;
		int count = random.Next(5, 16);

		for (int i = 0; i < count; i++)
		{
			time = time.AddHours(random.Next(1, 25));
			price += random.Next(-100, 101) * PriceStep;
			Side side = random.Next(2) == 0 ? Side.Long : Side.Short;
			Position position = new(side, time, price);

			time = time.AddHours(random.Next(1, 49));
			price += random.Next(-200, 201) * PriceStep;
			position.Close(time, price);

			positions.Add(position);
		}

		return positions;
	}
}