using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ExportBars;

/// <summary>
/// Exports the historical bars, read with the <see cref="IBarStore"/> of their format, as the data holds them or
/// resampled to a timeframe, all of them or those of a time interval, saving them with the store of the output format,
/// the one they are read in by default, so that they are read back in it.
/// </summary>
public sealed class ExportBarsUseCase(BarStoreCatalog barStoreCatalog)
{
	/// <summary>
	/// Saves, at the output location given in the input, in the output format named in the input, or, without one, in
	/// the format of the data, on the clock of the output time zone named in the input, or, without one, on the output
	/// format's own, the bars of the historical data at the data location given in the input, read with the bar store
	/// of the format named in the input, on the clock of the time zone named in the input, if any, resampled to the
	/// timeframe given in the input, if any, whose time is within the interval the input bounds, as <see
	/// cref="ListBars.ListBarsUseCase"/> lists them, as bars of their timeframe, the one they are resampled to, or,
	/// without one, the one the data names, or, when it names none, the one the input gives, which an output location
	/// naming a timeframe must name. The point size given in the input, if any, is the one the spreads are read in and
	/// saved in, for a format counting them in points. The bars are read as they are saved, so that they need not all be
	/// in memory.
	/// </summary>
	public ExportBarsResult Execute(ExportBarsInput input)
	{
		if (!FindStore(input, out IBarStore? barStore, out ExportBarsResult? result))
			return result;

		if (!FindOutputStore(input, barStore, out IBarStore? outputBarStore, out result))
			return result;

		if (!FindConventions(input, out DataConventions? conventions, out result))
			return result;

		if (!FindOutputConventions(input, out DataConventions? outputConventions, out result))
			return result;

		switch (BarSteps.ReadBars(barStore, input.DataLocation, conventions, input.Timeframe, input.DataTimeframe,
			input.StartTime, input.EndTime))
		{
			case ReadBarsResult.SuccessResult success:
				return SaveBars(outputBarStore, input.OutputLocation, success.Timeframe, success.Bars, outputConventions);

			case ReadBarsResult.InvalidTimeframeResult:
				return ExportBarsResult.InvalidTimeframe();

			case ReadBarsResult.InvalidDataTimeframeResult:
				return ExportBarsResult.InvalidDataTimeframe();

			case ReadBarsResult.InvalidTimeIntervalResult:
				return ExportBarsResult.InvalidTimeInterval();

			case ReadBarsResult.BarsNotReadResult barsNotRead:
				return ExportBarsResult.BarsNotRead(barsNotRead.Reason);

			case ReadBarsResult.TimeframeNotMultipleOfDataResult timeframeNotMultipleOfData:
				return ExportBarsResult.TimeframeNotMultipleOfData(timeframeNotMultipleOfData.DataTimeframe);

			case ReadBarsResult.DataTimeframeMismatchResult dataTimeframeMismatch:
				return ExportBarsResult.DataTimeframeMismatch(dataTimeframeMismatch.StatedTimeframe,
					dataTimeframeMismatch.DataTimeframe);

			default:
				throw new UnreachableException();
		}
	}

	private bool FindStore(ExportBarsInput input, [NotNullWhen(true)] out IBarStore? barStore,
		[NotNullWhen(false)] out ExportBarsResult? result)
	{
		switch (BarStoreSteps.FindStore(barStoreCatalog, input.DataFormat))
		{
			case FindStoreResult.SuccessResult success:
				barStore = success.BarStore;
				result = null;
				return true;

			case FindStoreResult.FormatNotFoundResult formatNotFound:
				barStore = null;
				result = ExportBarsResult.FormatNotFound(formatNotFound.UnknownFormat, formatNotFound.KnownFormats);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	// Without an output format, the bars are saved with the store that reads them.
	private bool FindOutputStore(ExportBarsInput input, IBarStore barStore,
		[NotNullWhen(true)] out IBarStore? outputBarStore, [NotNullWhen(false)] out ExportBarsResult? result)
	{
		if (input.OutputFormat is null)
		{
			outputBarStore = barStore;
			result = null;
			return true;
		}

		switch (BarStoreSteps.FindStore(barStoreCatalog, input.OutputFormat))
		{
			case FindStoreResult.SuccessResult success:
				outputBarStore = success.BarStore;
				result = null;
				return true;

			case FindStoreResult.FormatNotFoundResult formatNotFound:
				outputBarStore = null;
				result = ExportBarsResult.OutputFormatNotFound(formatNotFound.UnknownFormat, formatNotFound.KnownFormats);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindConventions(ExportBarsInput input, [NotNullWhen(true)] out DataConventions? conventions,
		[NotNullWhen(false)] out ExportBarsResult? result)
	{
		switch (ConventionsSteps.FindConventions(input.DataTimeZone, input.PointSize))
		{
			case FindConventionsResult.SuccessResult success:
				conventions = success.Conventions;
				result = null;
				return true;

			case FindConventionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				conventions = null;
				result = ExportBarsResult.TimeZoneNotFound(timeZoneNotFound.TimeZone);
				return false;

			case FindConventionsResult.InvalidPointSizeResult:
				conventions = null;
				result = ExportBarsResult.InvalidPointSize();
				return false;

			default:
				throw new UnreachableException();
		}
	}

	// The bars are saved in points of the point size they are read with, for a format counting its spreads so.
	private static bool FindOutputConventions(ExportBarsInput input, [NotNullWhen(true)] out DataConventions? conventions,
		[NotNullWhen(false)] out ExportBarsResult? result)
	{
		switch (ConventionsSteps.FindConventions(input.OutputTimeZone, input.PointSize))
		{
			case FindConventionsResult.SuccessResult success:
				conventions = success.Conventions;
				result = null;
				return true;

			case FindConventionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				conventions = null;
				result = ExportBarsResult.OutputTimeZoneNotFound(timeZoneNotFound.TimeZone);
				return false;

			case FindConventionsResult.InvalidPointSizeResult:
				conventions = null;
				result = ExportBarsResult.InvalidPointSize();
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static ExportBarsResult SaveBars(IBarStore barStore, string outputLocation, TimeSpan? timeframe,
		IEnumerable<Bar> bars, DataConventions conventions)
	{
		IEnumerable<BarDto> barDtos = bars
			.Select(x => new BarDto(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread));

		switch (barStore.SaveBars(outputLocation, timeframe, barDtos, conventions))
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
			SaveBarsFailure.UnsupportedClock => BarsNotSavedReason.UnsupportedClock,
			SaveBarsFailure.ClockRequired => BarsNotSavedReason.ClockRequired,
			SaveBarsFailure.PointSizeRequired => BarsNotSavedReason.PointSizeRequired,
			_ => throw new UnreachableException()
		};
	}
}