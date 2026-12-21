using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data: the strategy asked for, created by its name, on the bars of the
/// <see cref="IBarSource"/>.
/// </summary>
public sealed class RunBacktestUseCase(PluginFactory<IStrategy> strategyFactory, IBarSource barSource)
{
	/// <summary>
	/// Runs the backtest of the strategy named in the input.
	/// </summary>
	public RunBacktestResult Execute(RunBacktestInput input)
	{
		IStrategy? strategy = strategyFactory.Create(input.StrategyName);
		if (strategy is null)
			return new RunBacktestResult.StrategyNotFound(strategyFactory.Names);

		IEnumerable<Bar> bars = barSource.GetBars()
			.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close));

		Backtest backtest = new(strategy);
		backtest.Process(bars);
		backtest.CloseAllPositions();

		List<PositionRow> positions = backtest.Positions
			.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
			.ToList();

		return new RunBacktestResult.Backtested(positions);
	}
}