namespace DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

/// <summary>
/// The outcome of <see cref="ListSessionDefinitionsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListSessionDefinitionsResult
{
	private ListSessionDefinitionsResult()
	{
	}

	/// <summary>
	/// The sessions were listed.
	/// </summary>
	/// <param name="Sessions">The sessions, the Asian ones, the European ones, then the American ones.</param>
	public sealed record SuccessResult(IReadOnlyList<SessionDefinitionRow> Sessions) : ListSessionDefinitionsResult;

	/// <summary>
	/// Creates the outcome of sessions that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="sessions">The sessions, the Asian ones, the European ones, then the American ones.</param>
	public static ListSessionDefinitionsResult Success(IReadOnlyList<SessionDefinitionRow> sessions)
	{
		return new SuccessResult(sessions);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known session.
	/// </summary>
	/// <param name="UnknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="KnownSessionNames">The names of the known sessions.</param>
	public sealed record SessionNotFoundResult(IReadOnlyList<string> UnknownSessionNames, IReadOnlyList<string> KnownSessionNames)
		: ListSessionDefinitionsResult;

	/// <summary>
	/// Creates the outcome of names that no known session has: a <see cref="SessionNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static ListSessionDefinitionsResult SessionNotFound(IReadOnlyList<string> unknownSessionNames,
		IReadOnlyList<string> knownSessionNames)
	{
		return new SessionNotFoundResult(unknownSessionNames, knownSessionNames);
	}
}