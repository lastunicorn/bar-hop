using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.BarHop.Domain.Sessions;
using DustInTheWind.BarHop.Ports.ClockAccess;

namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// Lists the known trading sessions starting on a day, a date or a day counted from today, with the instants they start
/// and end at that day, on the clock of a time zone.
/// </summary>
/// <param name="clock">The clock today is read from, when the input counts the day from it.</param>
public sealed class ListSessionsUseCase(IClock clock)
{
	/// <summary>
	/// Lists the sessions named in the input, or every known session when it names none, as they run on the day given in
	/// the input, their instants on the clock of the time zone it names, or in UTC when it names none. A day counted from
	/// today is counted from the day it is on the clock of that zone.
	/// </summary>
	public ListSessionsResult Execute(ListSessionsInput input)
	{
		switch (SessionSteps.SelectSessions(input.SessionNames))
		{
			case SelectSessionsResult.SuccessResult success:
				return ListSessions(success.Sessions, input.Day, input.TimeZone);

			case SelectSessionsResult.SessionNotFoundResult sessionNotFound:
				return ListSessionsResult.SessionNotFound(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames);

			default:
				throw new UnreachableException();
		}
	}

	private ListSessionsResult ListSessions(IReadOnlyList<TradingSession> sessions, StartDay startDay, string? timeZoneId)
	{
		if (!TryFindTimeZone(timeZoneId, out TimeZoneInfo? timeZone))
			return ListSessionsResult.TimeZoneNotFound(timeZoneId);

		DateOnly day = GetDate(startDay, timeZone);

		List<SessionRow> rows = sessions
			.Select(x => x.GetPeriodStartingOn(day))
			.OrderBy(x => x.Start)
			.ThenBy(x => x.End)
			.Select(x => ToSessionRow(x, timeZone))
			.ToList();

		return ListSessionsResult.Success(day, rows, timeZone.Id);
	}

	private static bool TryFindTimeZone([NotNullWhen(false)] string? id, [NotNullWhen(true)] out TimeZoneInfo? timeZone)
	{
		if (id is null)
		{
			timeZone = TimeZoneInfo.Utc;
			return true;
		}

		switch (TimeZoneSteps.FindTimeZone(id))
		{
			case FindTimeZoneResult.SuccessResult success:
				timeZone = success.TimeZone;
				return true;

			case FindTimeZoneResult.TimeZoneNotFoundResult:
				timeZone = null;
				return false;

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// The date of a day, the day counted from today being counted on the clock of a time zone.
	/// </summary>
	private DateOnly GetDate(StartDay startDay, TimeZoneInfo timeZone)
	{
		switch (startDay)
		{
			case StartDay.OnDateStartDay onDate:
				return onDate.Date;

			case StartDay.FromTodayStartDay fromToday:
				return ReadToday(timeZone).AddDays(fromToday.Days);

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// The day it is now on the clock of a time zone.
	/// </summary>
	private DateOnly ReadToday(TimeZoneInfo timeZone)
	{
		DateTime now = TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, timeZone);

		return DateOnly.FromDateTime(now);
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