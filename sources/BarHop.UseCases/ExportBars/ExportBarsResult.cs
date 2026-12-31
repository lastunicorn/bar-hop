namespace DustInTheWind.BarHop.UseCases.ExportBars;

/// <summary>
/// The outcome of <see cref="ExportBarsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ExportBarsResult
{
	private ExportBarsResult()
	{
	}

	/// <summary>
	/// The bars were exported.
	/// </summary>
	/// <param name="BarCount">The number of bars saved.</param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when the input gives none, or the data names none, or names that one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	public sealed record SuccessResult(int BarCount, TimeSpan? OverriddenDataTimeframe, decimal? OverriddenTickSize)
		: ExportBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were exported: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="barCount">The number of bars saved.</param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	public static ExportBarsResult Success(int barCount, TimeSpan? overriddenDataTimeframe, decimal? overriddenTickSize)
	{
		return new SuccessResult(barCount, overriddenDataTimeframe, overriddenTickSize);
	}

	/// <summary>
	/// The format the historical data is in, as asked for, is the format of no bar store.
	/// </summary>
	/// <param name="UnknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="KnownFormats">The names of the formats of the bar stores.</param>
	public sealed record FormatNotFoundResult(string UnknownFormat, IReadOnlyList<string> KnownFormats)
		: ExportBarsResult;

	/// <summary>
	/// Creates the outcome of a format of the data that no bar store has: a <see cref="FormatNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static ExportBarsResult FormatNotFound(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		return new FormatNotFoundResult(unknownFormat, knownFormats);
	}

	/// <summary>
	/// The format to save the bars in, as asked for, is the format of no bar store.
	/// </summary>
	/// <param name="UnknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="KnownFormats">The names of the formats of the bar stores.</param>
	public sealed record OutputFormatNotFoundResult(string UnknownFormat, IReadOnlyList<string> KnownFormats)
		: ExportBarsResult;

	/// <summary>
	/// Creates the outcome of an output format that no bar store has: an <see cref="OutputFormatNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static ExportBarsResult OutputFormatNotFound(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		return new OutputFormatNotFoundResult(unknownFormat, knownFormats);
	}

	/// <summary>
	/// The id of the time zone asked for, the clock of the data, is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static ExportBarsResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}

	/// <summary>
	/// The id of the time zone asked for, the clock to save the bars on, is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record OutputTimeZoneNotFoundResult(string TimeZone) : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of an id of the output clock that no time zone has: an
	/// <see cref="OutputTimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static ExportBarsResult OutputTimeZoneNotFound(string timeZone)
	{
		return new OutputTimeZoneNotFoundResult(timeZone);
	}

	/// <summary>
	/// The tick size asked for, the size of the tick the data is quoted in, is not positive.
	/// </summary>
	public sealed record InvalidTickSizeResult : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of a tick size that is not positive: an <see cref="InvalidTickSizeResult"/>.
	/// </summary>
	public static ExportBarsResult InvalidTickSize()
	{
		return new InvalidTickSizeResult();
	}

	/// <summary>
	/// The timeframe asked for is not one: not a whole number of minutes, hours or days followed by its unit, or not a
	/// duration that divides a day.
	/// </summary>
	public sealed record InvalidTimeframeResult : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not one: an <see cref="InvalidTimeframeResult"/>.
	/// </summary>
	public static ExportBarsResult InvalidTimeframe()
	{
		return new InvalidTimeframeResult();
	}

	/// <summary>
	/// The timeframe asked for of the data, the length of its bars, is not one: not a whole number of minutes, hours or
	/// days followed by its unit, or not a duration that divides a day.
	/// </summary>
	public sealed record InvalidDataTimeframeResult : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe of the data that is not one: an <see cref="InvalidDataTimeframeResult"/>.
	/// </summary>
	public static ExportBarsResult InvalidDataTimeframe()
	{
		return new InvalidDataTimeframeResult();
	}

	/// <summary>
	/// The end time asked for is not after the start time, so that no time is within the interval they bound.
	/// </summary>
	public sealed record InvalidTimeIntervalResult : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of an end time that is not after the start time: an <see cref="InvalidTimeIntervalResult"/>.
	/// </summary>
	public static ExportBarsResult InvalidTimeInterval()
	{
		return new InvalidTimeIntervalResult();
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsNotReadReason Reason) : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ExportBarsResult BarsNotRead(BarsNotReadReason reason)
	{
		return new BarsNotReadResult(reason);
	}

	/// <summary>
	/// The timeframe asked for is not a whole multiple of the timeframe of the data, the length of its bars, so that
	/// they cannot be resampled to it, as five-minute bars cannot be resampled to one minute.
	/// </summary>
	/// <param name="DataTimeframe">
	/// The length of the bars, as the input gives it, or, without one, as the data names it.
	/// </param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when the input gives none, or the data names none, or names that one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	public sealed record TimeframeNotMultipleOfDataResult(TimeSpan DataTimeframe, TimeSpan? OverriddenDataTimeframe,
		decimal? OverriddenTickSize) : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not a whole multiple of the data's: a
	/// <see cref="TimeframeNotMultipleOfDataResult"/>.
	/// </summary>
	/// <param name="dataTimeframe">
	/// The length of the bars, as the input gives it, or, without one, as the data names it.
	/// </param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	public static ExportBarsResult TimeframeNotMultipleOfData(TimeSpan dataTimeframe, TimeSpan? overriddenDataTimeframe,
		decimal? overriddenTickSize)
	{
		return new TimeframeNotMultipleOfDataResult(dataTimeframe, overriddenDataTimeframe, overriddenTickSize);
	}

	/// <summary>
	/// The bars could not be saved at the output location, where nothing was left.
	/// </summary>
	/// <param name="Reason">Why.</param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when the input gives none, or the data names none, or names that one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	public sealed record BarsNotSavedResult(BarsNotSavedReason Reason, TimeSpan? OverriddenDataTimeframe,
		decimal? OverriddenTickSize) : ExportBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be saved: a <see cref="BarsNotSavedResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	public static ExportBarsResult BarsNotSaved(BarsNotSavedReason reason, TimeSpan? overriddenDataTimeframe,
		decimal? overriddenTickSize)
	{
		return new BarsNotSavedResult(reason, overriddenDataTimeframe, overriddenTickSize);
	}
}