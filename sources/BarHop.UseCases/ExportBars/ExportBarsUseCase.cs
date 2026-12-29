using System.Diagnostics;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ExportBars;

/// <summary>
/// Exports the historical bars of the <see cref="IBarStore"/>, as the data holds them or resampled to a timeframe, all
/// of them or those of a time interval, saving them through the same store, in its format, so that they are read
/// back.
/// </summary>
public sealed class ExportBarsUseCase(IBarStore barStore)
{
	/// <summary>
	/// Saves, at the output location given in the input, the bars of the historical data at the data location given in
	/// the input, resampled to the timeframe given in the input, if any, whose time is within the interval the input
	/// bounds, as <see cref="ListBars.ListBarsUseCase"/> lists them, as bars of their timeframe, the one they are
	/// resampled to, or, without one, the one the data names, which an output location naming a timeframe must name. The
	/// bars are read as they are saved, so that they need not all be in memory.
	/// </summary>
	public ExportBarsResult Execute(ExportBarsInput input)
	{
		switch (BarSteps.ReadBars(barStore, input.DataLocation, input.Timeframe, input.StartTime, input.EndTime))
		{
			case ReadBarsResult.SuccessResult success:
				return SaveBars(input.OutputLocation, success.Timeframe, success.Bars);

			case ReadBarsResult.InvalidTimeframeResult:
				return ExportBarsResult.InvalidTimeframe();

			case ReadBarsResult.InvalidTimeIntervalResult:
				return ExportBarsResult.InvalidTimeInterval();

			case ReadBarsResult.BarsNotReadResult barsNotRead:
				return ExportBarsResult.BarsNotRead(barsNotRead.Reason);

			case ReadBarsResult.TimeframeNotMultipleOfDataResult timeframeNotMultipleOfData:
				return ExportBarsResult.TimeframeNotMultipleOfData(timeframeNotMultipleOfData.DataTimeframe);

			default:
				throw new UnreachableException();
		}
	}

	private ExportBarsResult SaveBars(string outputLocation, TimeSpan? timeframe, IEnumerable<Bar> bars)
	{
		IEnumerable<BarDto> barDtos = bars
			.Select(x => new BarDto(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));

		switch (barStore.SaveBars(outputLocation, timeframe, barDtos))
		{
			case SaveBarsResult.SuccessResult success:
				return ExportBarsResult.Success(success.BarCount);

			case SaveBarsResult.NotSavedResult notSaved:
				return ExportBarsResult.BarsNotSaved(ToBarsNotSavedReason(notSaved.Reason));

			default:
				throw new UnreachableException();
		}
	}

	private static BarsNotSavedReason ToBarsNotSavedReason(SaveBarsFailure failure)
	{
		return failure switch
		{
			SaveBarsFailure.UnknownFormat => BarsNotSavedReason.UnknownFormat,
			SaveBarsFailure.AlreadyExists => BarsNotSavedReason.AlreadyExists,
			SaveBarsFailure.BarOutsidePeriod => BarsNotSavedReason.BarOutsidePeriod,
			SaveBarsFailure.AmbiguousTime => BarsNotSavedReason.AmbiguousTime,
			SaveBarsFailure.TimeframeMismatch => BarsNotSavedReason.TimeframeMismatch,
			_ => throw new UnreachableException()
		};
	}
}