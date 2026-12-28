using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using DustInTheWind.BarHop.Domain.Sessions;
using DustInTheWind.BarHop.Ports.ClockAccess;

namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// Lists the known trading sessions starting on a day, a date or a day counted from today, with the instants they start
/// and end at that day, on the clock of a time zone.
/// </summary>
/// <param name="clock">The clock today is read from, when the input counts the day from it.</param>
public sealed partial class ListSessionsUseCase(IClock clock)
{
	/// <summary>
	/// The greatest offset from UTC a time zone may have, east or west, as <see cref="TimeZoneInfo"/> allows it.
	/// </summary>
	private static readonly TimeSpan MaxUtcOffset = TimeSpan.FromHours(14);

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

		// The offsets are read before the system's zones are looked for, so that every form of an offset gives the same
		// zone: a few forms, such as UTC-02, are also the ids of Windows zones, which the system finds, while others, such
		// as UTC-2, are not.
		if (TryCreateUtcOffsetTimeZone(id, out timeZone))
			return true;

		if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out timeZone))
			return true;

		// On Linux, a zone not read yet is found only by the exact case of its id, since it is read from a file named after
		// it, while a zone read already is found ignoring case. Among the system's zones, each one is found ignoring case.
		timeZone = TimeZoneInfo.GetSystemTimeZones()
			.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));

		return timeZone is not null;
	}

	/// <summary>
	/// Creates a time zone at a fixed offset from UTC, without daylight saving time, from an id such as <c>UTC+2</c>,
	/// <c>UTC+02</c> or <c>UTC-05:30</c>, case ignored, up to <see cref="MaxUtcOffset"/>. The zone's id is written as
	/// <c>UTC+02:00</c>, whatever the form it was given in.
	/// </summary>
	private static bool TryCreateUtcOffsetTimeZone(string id, [NotNullWhen(true)] out TimeZoneInfo? timeZone)
	{
		Match match = UtcOffsetPattern().Match(id);

		if (!match.Success)
		{
			timeZone = null;
			return false;
		}

		int hours = int.Parse(match.Groups["hours"].Value, CultureInfo.InvariantCulture);
		int minutes = match.Groups["minutes"].Success
			? int.Parse(match.Groups["minutes"].Value, CultureInfo.InvariantCulture)
			: 0;
		TimeSpan offset = new(hours, minutes, 0);

		if (offset > MaxUtcOffset)
		{
			timeZone = null;
			return false;
		}

		if (match.Groups["sign"].Value == "-")
			offset = offset.Negate();

		// UTC-0 is written UTC+00:00, as the zone at no offset is.
		char sign = offset < TimeSpan.Zero ? '-' : '+';
		string name = $"UTC{sign}{offset.Duration():hh\\:mm}";

		timeZone = TimeZoneInfo.CreateCustomTimeZone(name, offset, name, name);
		return true;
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

	[GeneratedRegex(@"^UTC(?<sign>[+-])(?<hours>[0-9]{1,2})(?::(?<minutes>[0-5][0-9]))?\z", RegexOptions.IgnoreCase)]
	private static partial Regex UtcOffsetPattern();
}