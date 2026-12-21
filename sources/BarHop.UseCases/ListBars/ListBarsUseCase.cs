using System.Diagnostics;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// Lists the historical bars of the <see cref="IBarSource"/>, the ones a backtest runs on, as the data holds them or
/// resampled to a timeframe, all of them or those of a time interval.
/// </summary>
public sealed class ListBarsUseCase(IBarSource barSource)
{
	/// <summary>
	/// Lists the bars of the historical data at the location given in the input, resampled to the timeframe given in
	/// the input, if any, whose time is within the interval the input bounds. When resampled, the bars listed are the
	/// resampled ones starting within the interval, each one made of all its bars, even those after the end time.
	/// </summary>
	public ListBarsResult Execute(ListBarsInput input)
	{
		Timeframe? timeframe = null;

		if (input.Timeframe is not null && !Timeframe.TryParse(input.Timeframe, out timeframe))
			return ListBarsResult.InvalidTimeframe();

		if (input.StartTime >= input.EndTime)
			return ListBarsResult.InvalidTimeInterval();

		TimeInterval interval = CreateInterval(input, timeframe);

		switch (barSource.GetBars(input.DataLocation, interval))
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

	/// <summary>
	/// The interval to ask the bars for: the one the input bounds or, when the bars are resampled, the one holding the
	/// bars of the periods starting within it, each bound rounded up to the start of a period.
	/// </summary>
	private static TimeInterval CreateInterval(ListBarsInput input, Timeframe? timeframe)
	{
		if (timeframe is null)
			return new TimeInterval(input.StartTime, input.EndTime);

		DateTime? start = input.StartTime is null ? null : timeframe.RoundUpToPeriodStart(input.StartTime.Value);
		DateTime? end = input.EndTime is null ? null : timeframe.RoundUpToPeriodStart(input.EndTime.Value);

		return new TimeInterval(start, end);
	}
}