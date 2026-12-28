using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Selecting the known trading sessions asked for by name, shared by the use cases that list them on a day and by the
/// hours they are defined by.
/// </summary>
internal static class SessionSteps
{
	/// <summary>
	/// Selects the known sessions having the names asked for, ignoring case, or every known session when none is asked for.
	/// </summary>
	/// <param name="sessionNames">The names of the sessions, or none for every known session.</param>
	/// <returns>
	/// The sessions, in the order of <see cref="KnownTradingSessions.All"/>, or the names no known session has, with the
	/// known names.
	/// </returns>
	public static SelectSessionsResult SelectSessions(IReadOnlyList<string> sessionNames)
	{
		if (sessionNames.Count == 0)
			return SelectSessionsResult.Success(KnownTradingSessions.All);

		TradingSessionSelection selection = KnownTradingSessions.Select(sessionNames);

		if (selection.UnknownNames.Count == 0)
			return SelectSessionsResult.Success(selection.Sessions);

		List<string> knownSessionNames = KnownTradingSessions.All
			.Select(x => x.Name)
			.ToList();

		return SelectSessionsResult.SessionNotFound(selection.UnknownNames, knownSessionNames);
	}
}