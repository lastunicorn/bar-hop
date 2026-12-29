using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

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
	/// <param name="Bars">
	/// The bars within the time interval asked for, in the order the data holds them, resampled when a timeframe was
	/// asked for, read as they are enumerated, so they are enumerated once.
	/// </param>
	public sealed record SuccessResult(string? Instrument, IEnumerable<Bar> Bars) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were read: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">The instrument the bars are of, as the data names it, or <c>null</c>.</param>
	/// <param name="bars">The bars, read as they are enumerated.</param>
	public static ReadBarsResult Success(string? instrument, IEnumerable<Bar> bars)
	{
		return new SuccessResult(instrument, bars);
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
	public sealed record BarsNotReadResult(BarsFailure Reason) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ReadBarsResult BarsNotRead(BarsFailure reason)
	{
		return new BarsNotReadResult(reason);
	}

	/// <summary>
	/// The timeframe asked for is not a whole multiple of the timeframe the data names, the length of its bars, so that
	/// they cannot be resampled to it.
	/// </summary>
	/// <param name="DataTimeframe">The length of the bars, as the data names it.</param>
	public sealed record TimeframeNotMultipleOfDataResult(TimeSpan DataTimeframe) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not a whole multiple of the data's: a
	/// <see cref="TimeframeNotMultipleOfDataResult"/>.
	/// </summary>
	/// <param name="dataTimeframe">The length of the bars, as the data names it.</param>
	public static ReadBarsResult TimeframeNotMultipleOfData(TimeSpan dataTimeframe)
	{
		return new TimeframeNotMultipleOfDataResult(dataTimeframe);
	}
}