using System.Diagnostics.CodeAnalysis;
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
		if (!CreateStrategy(input, out IStrategy? strategy, out RunBacktestResult? result))
			return result;

		IEnumerable<Bar> bars = GetBars();
		List<PositionRow> positions = RunBacktest(strategy, bars);

		return RunBacktestResult.Success(positions);
	}

	private bool CreateStrategy(RunBacktestInput input, [NotNullWhen(true)] out IStrategy? strategy,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		strategy = strategyFactory.Create(input.StrategyName);
		if (strategy is null)
		{
			result = RunBacktestResult.StrategyNotFound(strategyFactory.Names);
			return false;
		}

		result = null;
		return true;
	}

	private IEnumerable<Bar> GetBars()
	{
		return barSource.GetBars()
			.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close));
	}

	private static List<PositionRow> RunBacktest(IStrategy strategy, IEnumerable<Bar> bars)
	{
		Backtest backtest = new(strategy);
		backtest.Process(bars);
		backtest.CloseAllPositions();

		return backtest.Positions
			.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
			.ToList();
	}
}