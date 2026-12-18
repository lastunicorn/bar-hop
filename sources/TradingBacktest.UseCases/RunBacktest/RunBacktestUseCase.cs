using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data: the strategy asked for, created by its name, on bars it makes up at random,
/// for now, as there is no port to read real bars from yet.
/// </summary>
public sealed class RunBacktestUseCase(PluginFactory<IStrategy> strategyFactory)
{
	private const int BarCount = 1000;
	private const decimal FirstPrice = 1.10000m;
	private const decimal PriceStep = 0.00001m;

	private static readonly DateTime FirstBarTime = new(2026, 1, 5, 0, 0, 0);
	private static readonly TimeSpan BarDuration = TimeSpan.FromMinutes(1);

	/// <summary>
	/// Runs the backtest of the strategy named in the input.
	/// </summary>
	public RunBacktestResult Execute(RunBacktestInput input)
	{
		IStrategy? strategy = strategyFactory.Create(input.StrategyName);
		if (strategy is null)
			return new RunBacktestResult.StrategyNotFound(strategyFactory.Names);

		List<Bar> bars = CreateRandomBars();

		Backtest backtest = new(strategy);
		backtest.Process(bars);
		backtest.CloseRemainingPositions();

		List<PositionRow> positions = backtest.Positions
			.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
			.ToList();

		return new RunBacktestResult.Backtested(positions);
	}

	private static List<Bar> CreateRandomBars()
	{
		Random random = Random.Shared;
		List<Bar> bars = [];
		DateTime time = FirstBarTime;
		decimal open = FirstPrice;

		for (int i = 0; i < BarCount; i++)
		{
			decimal close = open + random.Next(-100, 101) * PriceStep;
			decimal high = Math.Max(open, close) + random.Next(0, 51) * PriceStep;
			decimal low = Math.Min(open, close) - random.Next(0, 51) * PriceStep;
			bars.Add(new Bar(time, open, high, low, close));

			time += BarDuration;
			open = close;
		}

		return bars;
	}
}