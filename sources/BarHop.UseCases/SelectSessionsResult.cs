using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="SessionSteps.SelectSessions"/> returns: one of the records nested in it, which each use case turns
/// into its own outcome.
/// </summary>
internal abstract record SelectSessionsResult
{
	private SelectSessionsResult()
	{
	}

	/// <summary>
	/// The sessions were selected.
	/// </summary>
	/// <param name="Sessions">The sessions, in the order of <see cref="KnownTradingSessions.All"/>.</param>
	public sealed record SuccessResult(IReadOnlyList<TradingSession> Sessions) : SelectSessionsResult;

	/// <summary>
	/// Creates the outcome of sessions that were selected: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="sessions">The sessions, in the order of <see cref="KnownTradingSessions.All"/>.</param>
	public static SelectSessionsResult Success(IReadOnlyList<TradingSession> sessions)
	{
		return new SuccessResult(sessions);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known session.
	/// </summary>
	/// <param name="UnknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="KnownSessionNames">The names of the known sessions.</param>
	public sealed record SessionNotFoundResult(IReadOnlyList<string> UnknownSessionNames, IReadOnlyList<string> KnownSessionNames)
		: SelectSessionsResult;

	/// <summary>
	/// Creates the outcome of names that no known session has: a <see cref="SessionNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static SelectSessionsResult SessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		return new SessionNotFoundResult(unknownSessionNames, knownSessionNames);
	}
}