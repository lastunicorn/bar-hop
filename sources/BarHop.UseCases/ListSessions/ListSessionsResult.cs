namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// The outcome of <see cref="ListSessionsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListSessionsResult
{
	private ListSessionsResult()
	{
	}

	/// <summary>
	/// The sessions were listed.
	/// </summary>
	/// <param name="Date">
	/// The day the sessions start on, on the clock of each session's start: the date asked for, or the day counted from
	/// today, the day it is on the clock of the time zone.
	/// </param>
	/// <param name="Sessions">The sessions, in the order they start, then in the order they end.</param>
	/// <param name="TimeZone">The id of the time zone whose clock the sessions' instants are on, such as UTC.</param>
	public sealed record SuccessResult(DateOnly Date, IReadOnlyList<SessionRow> Sessions, string TimeZone) : ListSessionsResult;

	/// <summary>
	/// Creates the outcome of sessions that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="date">
	/// The day the sessions start on, on the clock of each session's start: the date asked for, or the day counted from
	/// today, the day it is on the clock of the time zone.
	/// </param>
	/// <param name="sessions">The sessions, in the order they start, then in the order they end.</param>
	/// <param name="timeZone">The id of the time zone whose clock the sessions' instants are on, such as UTC.</param>
	public static ListSessionsResult Success(DateOnly date, IReadOnlyList<SessionRow> sessions, string timeZone)
	{
		return new SuccessResult(date, sessions, timeZone);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known session.
	/// </summary>
	/// <param name="UnknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="KnownSessionNames">The names of the known sessions.</param>
	public sealed record SessionNotFoundResult(IReadOnlyList<string> UnknownSessionNames, IReadOnlyList<string> KnownSessionNames)
		: ListSessionsResult;

	/// <summary>
	/// Creates the outcome of names that no known session has: a <see cref="SessionNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static ListSessionsResult SessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		return new SessionNotFoundResult(unknownSessionNames, knownSessionNames);
	}

	/// <summary>
	/// No time zone of the system's tz database has the id asked for, and it is not an offset from UTC either, or one
	/// beyond 14 hours.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : ListSessionsResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static ListSessionsResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}
}