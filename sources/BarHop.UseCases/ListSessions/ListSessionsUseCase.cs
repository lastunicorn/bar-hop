using System.Diagnostics.CodeAnalysis;
using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// Lists the known trading sessions starting on a day, with the instants they start and end at that day, on the clock
/// of a time zone.
/// </summary>
public sealed class ListSessionsUseCase
{
	/// <summary>
	/// Lists the sessions named in the input, or every known session when it names none, as they run on the day given in
	/// the input, their instants on the clock of the time zone it names, or in UTC when it names none.
	/// </summary>
	public ListSessionsResult Execute(ListSessionsInput input)
	{
		if (!SelectSessions(input, out IReadOnlyList<TradingSession>? sessions, out ListSessionsResult? result))
			return result;

		if (!TryFindTimeZone(input.TimeZone, out TimeZoneInfo? timeZone))
			return ListSessionsResult.TimeZoneNotFound(input.TimeZone);

		List<SessionRow> rows = sessions
			.Select(x => x.GetPeriodStartingOn(input.Date))
			.OrderBy(x => x.Start)
			.ThenBy(x => x.End)
			.Select(x => ToSessionRow(x, timeZone))
			.ToList();

		return ListSessionsResult.Success(rows, timeZone.Id);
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

	private static bool TryFindTimeZone([NotNullWhen(false)] string? id, [NotNullWhen(true)] out TimeZoneInfo? timeZone)
	{
		if (id is null)
		{
			timeZone = TimeZoneInfo.Utc;
			return true;
		}

		if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out timeZone))
			return true;

		// On Linux, a zone not read yet is found only by the exact case of its id, since it is read from a file named after
		// it, while a zone read already is found ignoring case. Among the system's zones, each one is found ignoring case.
		timeZone = TimeZoneInfo.GetSystemTimeZones()
			.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));

		return timeZone is not null;
	}

	private static SessionRow ToSessionRow(TradingSessionPeriod period, TimeZoneInfo timeZone)
	{
		TradingSession session = period.Session;
		DateTime start = TimeZoneInfo.ConvertTimeFromUtc(period.Start, timeZone);
		DateTime end = TimeZoneInfo.ConvertTimeFromUtc(period.End, timeZone);

		return new SessionRow(session.Name, start, end, session.Start.Time, session.Start.TimeZone.Id, session.End.Time,
			session.End.TimeZone.Id);
	}
}