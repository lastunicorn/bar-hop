using System.Diagnostics;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Reading the bars asked for, as the data holds them or resampled to a timeframe, all of them or those of a time
/// interval, shared by the use cases that list them and export them.
/// </summary>
internal static class BarSteps
{
	/// <summary>
	/// Reads the bars of the historical data at a location, resampled to a timeframe, if any, whose time is from the start
	/// time, included, to the end time, excluded, when given. When resampled, the bars read are the resampled ones
	/// starting within the interval, each one made of all its bars, even those after the end time.
	/// </summary>
	/// <param name="barStore">The store the bars are read from.</param>
	/// <param name="dataLocation">Where the historical data is.</param>
	/// <param name="conventions">How the data writes what its format does not record, such as its clock.</param>
	/// <param name="timeframe">The timeframe, as the user gave it, or <c>null</c> to read the bars as the data holds them.</param>
	/// <param name="startTime">The first time a bar may start at, or <c>null</c> to read from the first bar.</param>
	/// <param name="endTime">The time from which the bars are no longer read, or <c>null</c> to read to the last bar.</param>
	/// <returns>
	/// The bars, read as they are enumerated, with the instrument the data names, or why there are none: a timeframe that is not one or an end time not after
	/// the start time, found before the store is asked, or bars the store could not read.
	/// </returns>
	public static ReadBarsResult ReadBars(IBarStore barStore, string dataLocation, DataConventions conventions,
		string? timeframe, DateTime? startTime, DateTime? endTime)
	{
		Timeframe? parsedTimeframe = null;

		if (timeframe is not null && !Timeframe.TryParse(timeframe, out parsedTimeframe))
			return ReadBarsResult.InvalidTimeframe();

		if (startTime >= endTime)
			return ReadBarsResult.InvalidTimeInterval();

		TimeInterval interval = CreateInterval(parsedTimeframe, startTime, endTime);

		switch (barStore.GetBars(dataLocation, interval, conventions))
		{
			case BarsResult.SuccessResult success:
				return ResampleBars(success, parsedTimeframe);

			case BarsResult.NotReadResult notRead:
				return ReadBarsResult.BarsNotRead(ToBarsNotReadReason(notRead.Reason));

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// The interval to ask the bars for: the one the times bound or, when the bars are resampled, the one holding the
	/// bars of the periods starting within it, each bound rounded up to the start of a period.
	/// </summary>
	private static TimeInterval CreateInterval(Timeframe? timeframe, DateTime? startTime, DateTime? endTime)
	{
		if (timeframe is null)
			return new TimeInterval(startTime, endTime);

		DateTime? start = startTime is null ? null : timeframe.RoundUpToPeriodStart(startTime.Value);
		DateTime? end = endTime is null ? null : timeframe.RoundUpToPeriodStart(endTime.Value);

		return new TimeInterval(start, end);
	}

	private static ReadBarsResult ResampleBars(BarsResult.SuccessResult data, Timeframe? timeframe)
	{
		// Checked before any bar is read, since the data names its timeframe at once.
		if (timeframe is not null && data.Timeframe is TimeSpan dataTimeframe && !timeframe.IsMultipleOf(dataTimeframe))
			return ReadBarsResult.TimeframeNotMultipleOfData(dataTimeframe);

		IEnumerable<Bar> bars = data.Bars
			.Select(x => new Bar(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));

		if (timeframe is null)
			return ReadBarsResult.Success(data.Instrument, data.Timeframe, bars);

		return ReadBarsResult.Success(data.Instrument, timeframe.Duration, timeframe.Resample(bars));
	}

	/// <summary>
	/// Gives the reason the use cases return for bars the store could not read.
	/// </summary>
	/// <param name="failure">Why the store could not read them.</param>
	public static BarsNotReadReason ToBarsNotReadReason(BarsFailure failure)
	{
		return failure switch
		{
			BarsFailure.NotFound => BarsNotReadReason.NotFound,
			BarsFailure.UnknownFormat => BarsNotReadReason.UnknownFormat,
			BarsFailure.SeveralInstruments => BarsNotReadReason.SeveralInstruments,
			BarsFailure.SeveralTimeframes => BarsNotReadReason.SeveralTimeframes,
			BarsFailure.UnsupportedClock => BarsNotReadReason.UnsupportedClock,
			_ => throw new UnreachableException()
		};
	}
}