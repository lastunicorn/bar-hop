using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// The outcome of <see cref="ListSessionBarsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListSessionBarsResult
{
	private ListSessionBarsResult()
	{
	}

	/// <summary>
	/// The session bars were listed.
	/// </summary>
	/// <param name="Instrument">
	/// The instrument the bars are of: the name of its known symbol, such as EURUSD, or, when no known symbol has it,
	/// the name the data gives it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="PriceDecimals">
	/// The number of decimals the prices of the instrument are written with, those of its known symbol, or <c>null</c> if
	/// it is no known symbol, or the data names none.
	/// </param>
	/// <param name="SessionNames">
	/// The names of the sessions selected, in the order of the known sessions, whether or not they have bars.
	/// </param>
	/// <param name="SessionBars">
	/// The sessions starting within the time interval asked for that have bars, in the order they start, then end.
	/// </param>
	public sealed record SuccessResult(string? Instrument, int? PriceDecimals, IReadOnlyList<string> SessionNames,
		IReadOnlyList<SessionBarRow> SessionBars) : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of session bars that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">
	/// The instrument the bars are of: the name of its known symbol, such as EURUSD, or, when no known symbol has it,
	/// the name the data gives it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="priceDecimals">
	/// The number of decimals the prices of the instrument are written with, those of its known symbol, or <c>null</c> if
	/// it is no known symbol, or the data names none.
	/// </param>
	/// <param name="sessionNames">
	/// The names of the sessions selected, in the order of the known sessions, whether or not they have bars.
	/// </param>
	/// <param name="sessionBars">
	/// The sessions starting within the time interval asked for that have bars, in the order they start, then end.
	/// </param>
	public static ListSessionBarsResult Success(string? instrument, int? priceDecimals, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars)
	{
		return new SuccessResult(instrument, priceDecimals, sessionNames, sessionBars);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known session.
	/// </summary>
	/// <param name="UnknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="KnownSessionNames">The names of the known sessions.</param>
	public sealed record SessionNotFoundResult(IReadOnlyList<string> UnknownSessionNames, IReadOnlyList<string> KnownSessionNames)
		: ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of names that no known session has: a <see cref="SessionNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static ListSessionBarsResult SessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		return new SessionNotFoundResult(unknownSessionNames, knownSessionNames);
	}

	/// <summary>
	/// The end time asked for is not after the start time, so that no time is within the interval they bound.
	/// </summary>
	public sealed record InvalidTimeIntervalResult : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of an end time that is not after the start time: an <see cref="InvalidTimeIntervalResult"/>.
	/// </summary>
	public static ListSessionBarsResult InvalidTimeInterval()
	{
		return new InvalidTimeIntervalResult();
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsFailure Reason) : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ListSessionBarsResult BarsNotRead(BarsFailure reason)
	{
		return new BarsNotReadResult(reason);
	}
}