namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user which of the session names asked for are the names of no known session.
/// </summary>
internal static class SessionNotFoundMessage
{
	/// <summary>
	/// Creates the message, which lists the known names.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static string Create(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		string unknownSessions = unknownSessionNames.Count == 1
			? $"There is no session named '{unknownSessionNames[0]}'."
			: $"There are no sessions named {string.Join(", ", unknownSessionNames.Select(x => $"'{x}'"))}.";

		return $"{unknownSessions} The sessions are: {string.Join(", ", knownSessionNames)}.";
	}
}