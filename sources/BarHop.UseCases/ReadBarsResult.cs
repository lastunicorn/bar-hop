using DustInTheWind.BarHop.Domain;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="BarSteps.ReadBars"/> returns: one of the records nested in it, which each use case turns into its
/// own outcome.
/// </summary>
internal abstract record ReadBarsResult
{
	private ReadBarsResult()
	{
	}

	/// <summary>
	/// The bars were read.
	/// </summary>
	/// <param name="Instrument">
	/// The instrument the bars are of, as the data names it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="Timeframe">
	/// The length of the bars: the timeframe they are resampled to, or, without one, the one stated of the data, or,
	/// without one, the one the data names, or <c>null</c> when it names none.
	/// </param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the one stated of the data overrides, or <c>null</c> when none
	/// is stated, or the data names none, or names that one.
	/// </param>
	/// <param name="TickSize">
	/// The size of the tick the bars are quoted in: the one stated of the data, or, without one, the one the data
	/// reports, or <c>null</c> when it reports none.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the one stated of it overrides, or <c>null</c> when none is stated,
	/// or the data reports none, or reports that one.
	/// </param>
	/// <param name="Bars">
	/// The bars within the time interval asked for, in the order the data holds them, resampled when a timeframe was
	/// asked for, read as they are enumerated, so they are enumerated once.
	/// </param>
	public sealed record SuccessResult(string? Instrument, TimeSpan? Timeframe, TimeSpan? OverriddenDataTimeframe,
		decimal? TickSize, decimal? OverriddenTickSize, IEnumerable<Bar> Bars) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were read: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">The instrument the bars are of, as the data names it, or <c>null</c>.</param>
	/// <param name="timeframe">The length of the bars, or <c>null</c> if it is not known.</param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="tickSize">The size of the tick the bars are quoted in, or <c>null</c> if it is not known.</param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="bars">The bars, read as they are enumerated.</param>
	public static ReadBarsResult Success(string? instrument, TimeSpan? timeframe, TimeSpan? overriddenDataTimeframe,
		decimal? tickSize, decimal? overriddenTickSize, IEnumerable<Bar> bars)
	{
		return new SuccessResult(instrument, timeframe, overriddenDataTimeframe, tickSize, overriddenTickSize, bars);
	}

	/// <summary>
	/// The timeframe asked for is not one.
	/// </summary>
	public sealed record InvalidTimeframeResult : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not one: an <see cref="InvalidTimeframeResult"/>.
	/// </summary>
	public static ReadBarsResult InvalidTimeframe()
	{
		return new InvalidTimeframeResult();
	}

	/// <summary>
	/// The timeframe stated of the data, the length of its bars, is not one.
	/// </summary>
	public sealed record InvalidDataTimeframeResult : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe of the data that is not one: an <see cref="InvalidDataTimeframeResult"/>.
	/// </summary>
	public static ReadBarsResult InvalidDataTimeframe()
	{
		return new InvalidDataTimeframeResult();
	}

	/// <summary>
	/// The end time asked for is not after the start time.
	/// </summary>
	public sealed record InvalidTimeIntervalResult : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of an end time that is not after the start time: an <see cref="InvalidTimeIntervalResult"/>.
	/// </summary>
	public static ReadBarsResult InvalidTimeInterval()
	{
		return new InvalidTimeIntervalResult();
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsNotReadReason Reason) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ReadBarsResult BarsNotRead(BarsNotReadReason reason)
	{
		return new BarsNotReadResult(reason);
	}

	/// <summary>
	/// The timeframe asked for is not a whole multiple of the timeframe of the data, the length of its bars, so that
	/// they cannot be resampled to it.
	/// </summary>
	/// <param name="DataTimeframe">The length of the bars, as stated of the data, or, without one, as the data names it.</param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	public sealed record TimeframeNotMultipleOfDataResult(TimeSpan DataTimeframe, TimeSpan? OverriddenDataTimeframe,
		decimal? OverriddenTickSize) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not a whole multiple of the data's: a
	/// <see cref="TimeframeNotMultipleOfDataResult"/>.
	/// </summary>
	/// <param name="dataTimeframe">The length of the bars, as stated of the data, or, without one, as the data names it.</param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the one stated overrides, or <c>null</c> when it overrides none.
	/// </param>
	public static ReadBarsResult TimeframeNotMultipleOfData(TimeSpan dataTimeframe, TimeSpan? overriddenDataTimeframe,
		decimal? overriddenTickSize)
	{
		return new TimeframeNotMultipleOfDataResult(dataTimeframe, overriddenDataTimeframe, overriddenTickSize);
	}
}