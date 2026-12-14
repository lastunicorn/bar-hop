using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data. For now, it runs the <see cref="RandomStrategy"/>:
/// there are no bars to read yet.
/// </summary>
public sealed class RunBacktestUseCase
{
	/// <summary>
	/// Runs the backtest.
	/// </summary>
	/// <returns>The positions opened, in the order they were opened.</returns>
	public IReadOnlyList<PositionRow> Execute()
	{
		IStrategy strategy = new RandomStrategy();

		return strategy.CreatePositions()
			.Select(x => new PositionRow(x.Side, x.OpenTime, x.OpenPrice, x.CloseTime, x.ClosePrice, x.Profit))
			.ToList();
	}
}