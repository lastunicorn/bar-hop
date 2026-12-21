using System.Diagnostics;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// Lists the historical bars of the <see cref="IBarSource"/>, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe.
/// </summary>
public sealed class ListBarsUseCase(IBarSource barSource)
{
	/// <summary>
	/// Lists the bars of the historical data at the location given in the input, resampled to the timeframe given in
	/// the input, if any.
	/// </summary>
	public ListBarsResult Execute(ListBarsInput input)
	{
		Timeframe? timeframe = null;

		if (input.Timeframe is not null && !Timeframe.TryParse(input.Timeframe, out timeframe))
			return ListBarsResult.InvalidTimeframe();

		switch (barSource.GetBars(input.DataLocation))
		{
			case BarsResult.SuccessResult success:
				IEnumerable<Bar> bars = success.Bars
					.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));

				if (timeframe is not null)
					bars = timeframe.Resample(bars);

				List<BarRow> rows = bars
					.Select(x => new BarRow(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread))
					.ToList();

				return ListBarsResult.Success(rows);

			case BarsResult.NotReadResult notRead:
				return ListBarsResult.BarsNotRead(notRead.Reason);

			default:
				throw new UnreachableException();
		}
	}
}