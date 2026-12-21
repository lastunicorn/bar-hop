using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// Lists the historical bars of the <see cref="IBarSource"/>, the ones a backtest runs on.
/// </summary>
public sealed class ListBarsUseCase(IBarSource barSource)
{
	/// <summary>
	/// Lists the bars, in chronological order.
	/// </summary>
	public IReadOnlyList<BarRow> Execute(ListBarsInput input)
	{
		return barSource.GetBars()
			.Select(x => new BarRow(x.Time, x.Open, x.High, x.Low, x.Close))
			.ToList();
	}
}