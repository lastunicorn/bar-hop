namespace DustInTheWind.TradingBacktest.UseCases.ListSessions;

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
	/// <param name="Sessions">The sessions, in the order they start, then in the order they end.</param>
	public sealed record SuccessResult(IReadOnlyList<SessionRow> Sessions) : ListSessionsResult;

	/// <summary>
	/// Creates the outcome of sessions that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="sessions">The sessions, in the order they start, then in the order they end.</param>
	public static ListSessionsResult Success(IReadOnlyList<SessionRow> sessions)
	{
		return new SuccessResult(sessions);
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
}