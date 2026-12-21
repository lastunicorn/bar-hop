using System.Diagnostics.CodeAnalysis;
using DustInTheWind.TradingBacktest.Domain.Sessions;

namespace DustInTheWind.TradingBacktest.UseCases.ListSessions;

/// <summary>
/// Lists the known trading sessions starting on a day, with the instants they start and end at that day.
/// </summary>
public sealed class ListSessionsUseCase
{
	/// <summary>
	/// Lists the sessions named in the input, or every known session when it names none, as they run on the day given in
	/// the input.
	/// </summary>
	public ListSessionsResult Execute(ListSessionsInput input)
	{
		if (!SelectSessions(input, out IReadOnlyList<TradingSession>? sessions, out ListSessionsResult? result))
			return result;

		List<SessionRow> rows = sessions
			.Select(x => x.GetPeriodStartingOn(input.Date))
			.OrderBy(x => x.Start)
			.ThenBy(x => x.End)
			.Select(ToSessionRow)
			.ToList();

		return ListSessionsResult.Success(rows);
	}

	private static bool SelectSessions(ListSessionsInput input, [NotNullWhen(true)] out IReadOnlyList<TradingSession>? sessions,
		[NotNullWhen(false)] out ListSessionsResult? result)
	{
		if (input.SessionNames.Count == 0)
		{
			sessions = KnownTradingSessions.All;
			result = null;
			return true;
		}

		TradingSessionSelection selection = KnownTradingSessions.Select(input.SessionNames);

		if (selection.UnknownNames.Count > 0)
		{
			List<string> knownSessionNames = KnownTradingSessions.All
				.Select(x => x.Name)
				.ToList();

			sessions = null;
			result = ListSessionsResult.SessionNotFound(selection.UnknownNames, knownSessionNames);
			return false;
		}

		sessions = selection.Sessions;
		result = null;
		return true;
	}

	private static SessionRow ToSessionRow(TradingSessionPeriod period)
	{
		TradingSession session = period.Session;

		return new SessionRow(session.Name, period.Start, period.End, session.Start.Time, session.Start.TimeZone.Id,
			session.End.Time, session.End.TimeZone.Id);
	}
}