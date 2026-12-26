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
	/// <param name="Bars">
	/// The bars within the time interval asked for, in the order the data holds them, resampled when a timeframe was
	/// asked for, read as they are enumerated, so they are enumerated once.
	/// </param>
	public sealed record SuccessResult(IEnumerable<Bar> Bars) : ReadBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were read: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="bars">The bars, read as they are enumerated.</param>
	public static ReadBarsResult Success(IEnumerable<Bar> bars)
	{
		return new SuccessResult(bars);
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
}