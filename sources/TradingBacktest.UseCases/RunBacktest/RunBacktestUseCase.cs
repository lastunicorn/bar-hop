using DustInTheWind.TradingBacktest.Domain;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data. For now, it makes its positions up at random:
/// there are no bars to read nor a strategy to open the positions yet.
/// </summary>
public sealed class RunBacktestUseCase
{
	private const decimal FirstPrice = 1.10000m;
	private const decimal PriceStep = 0.00001m;

	private static readonly DateTime FirstOpenTime = new(2026, 1, 5, 9, 0, 0);

	/// <summary>
	/// Runs the backtest.
	/// </summary>
	/// <returns>The positions opened, in the order they were opened.</returns>
	public IReadOnlyList<PositionRow> Execute()
	{
		return CreateRandomPositions()
			.Select(position => new PositionRow(position.Side, position.OpenTime, position.OpenPrice, position.CloseTime, position.ClosePrice, position.Profit))
			.ToList();
	}

	private static List<Position> CreateRandomPositions()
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