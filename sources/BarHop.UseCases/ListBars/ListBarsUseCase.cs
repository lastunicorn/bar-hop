using System.Diagnostics;
using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// Lists the historical bars of the <see cref="IBarStore"/>, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe, all of them or those of a time interval.
/// </summary>
public sealed class ListBarsUseCase(IBarStore barStore)
{
	/// <summary>
	/// Lists the bars of the historical data at the location given in the input, resampled to the timeframe given in
	/// the input, if any, whose time is within the interval the input bounds. When resampled, the bars listed are the
	/// resampled ones starting within the interval, each one made of all its bars, even those after the end time.
	/// </summary>
	public ListBarsResult Execute(ListBarsInput input)
	{
		switch (BarSteps.ReadBars(barStore, input.DataLocation, input.Timeframe, input.StartTime, input.EndTime))
		{
			case ReadBarsResult.SuccessResult success:
				List<BarRow> rows = success.Bars
					.Select(x => new BarRow(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread))
					.ToList();

				Symbol? symbol = success.Instrument is null ? null : KnownSymbols.Find(success.Instrument);

				return ListBarsResult.Success(symbol?.Name ?? success.Instrument, symbol?.PriceDecimals, rows);

			case ReadBarsResult.InvalidTimeframeResult:
				return ListBarsResult.InvalidTimeframe();

			case ReadBarsResult.InvalidTimeIntervalResult:
				return ListBarsResult.InvalidTimeInterval();

			case ReadBarsResult.BarsNotReadResult barsNotRead:
				return ListBarsResult.BarsNotRead(barsNotRead.Reason);

			default:
				throw new UnreachableException();
		}
	}
}