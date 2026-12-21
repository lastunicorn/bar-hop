using System.Diagnostics;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// Lists the historical bars of the <see cref="IBarSource"/>, the ones a backtest runs on.
/// </summary>
public sealed class ListBarsUseCase(IBarSource barSource)
{
	/// <summary>
	/// Lists the bars of the historical data at the location given in the input.
	/// </summary>
	public ListBarsResult Execute(ListBarsInput input)
	{
		switch (barSource.GetBars(input.DataLocation))
		{
			case BarsResult.SuccessResult success:
				List<BarRow> bars = success.Bars
					.Select(x => new BarRow(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread))
					.ToList();

				return ListBarsResult.Success(bars);

			case BarsResult.NotReadResult notRead:
				return ListBarsResult.BarsNotRead(notRead.Reason);

			default:
				throw new UnreachableException();
		}
	}
}