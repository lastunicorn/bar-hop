namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// The input of <see cref="ListSessionsUseCase"/>.
/// </summary>
/// <param name="Day">
/// The day the sessions start on: a date, on the clock of each session's start, or a day counted from today, the day it
/// is on the clock of the time zone below.
/// </param>
/// <param name="SessionNames">
/// The names of the sessions to list, case ignored, or none for every known session.
/// </param>
/// <param name="TimeZone">
/// The id of the time zone whose clock the sessions' instants are given on, as the user gave it, case ignored: the id of
/// a zone of the system's tz database, such as <c>Europe/Bucharest</c>, or a fixed offset from UTC, without daylight
/// saving time, such as <c>UTC+2</c>, <c>UTC+02</c> or <c>UTC-05:30</c>, up to 14 hours east or west. <c>null</c> for
/// UTC.
/// </param>
public sealed record ListSessionsInput(StartDay Day, IReadOnlyList<string> SessionNames, string? TimeZone);