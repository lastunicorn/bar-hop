using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Domain.Strategies;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data: the strategy asked for, created by its name, on the bars of the
/// <see cref="IBarStore"/>, all of them or those of a time interval.
/// </summary>
public sealed class RunBacktestUseCase(PluginFactory<IStrategy> strategyFactory, IBarStore barStore)
{
	/// <summary>
	/// Runs the backtest of the strategy named in the input, on the bars of the historical data at the location given in
	/// the input whose time is within the interval the input bounds. The positions still open after the last of them are
	/// closed at its close.
	/// </summary>
	public RunBacktestResult Execute(RunBacktestInput input)
	{
		if (!CreateStrategy(input, out IStrategy? strategy, out RunBacktestResult? result))
			return result;

		if (input.StartTime >= input.EndTime)
			return RunBacktestResult.InvalidTimeInterval();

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
		TimeInterval interval = new(input.StartTime, input.EndTime);

		switch (barStore.GetBars(input.DataLocation, interval))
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