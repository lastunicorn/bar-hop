using System.Diagnostics;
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
	/// Runs the backtest of the strategy named in the input, on the historical data at the location given in the input.
	/// </summary>
	public RunBacktestResult Execute(RunBacktestInput input)
	{
		if (!CreateStrategy(input, out IStrategy? strategy, out RunBacktestResult? result))
			return result;

		if (!GetBars(input, out IEnumerable<Bar>? bars, out result))
			return result;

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

	private bool GetBars(RunBacktestInput input, [NotNullWhen(true)] out IEnumerable<Bar>? bars,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		switch (barSource.GetBars(input.DataLocation))
		{
			case BarsResult.SuccessResult success:
				bars = success.Bars.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));
				result = null;
				return true;

			case BarsResult.NotReadResult notRead:
				bars = null;
				result = RunBacktestResult.BarsNotRead(notRead.Reason);
				return false;

			default:
				throw new UnreachableException();
		}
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