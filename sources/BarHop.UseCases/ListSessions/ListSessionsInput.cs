namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// The input of <see cref="ListSessionsUseCase"/>.
/// </summary>
/// <param name="Date">The day the sessions start on, on the clock of each session's start.</param>
/// <param name="SessionNames">
/// The names of the sessions to list, case ignored, or none for every known session.
/// </param>
/// <param name="TimeZone">
/// The id of the time zone whose clock the sessions' instants are given on, as the user gave it, such as
/// <c>Europe/Bucharest</c>, case ignored, or <c>null</c> for UTC.
/// </param>
public sealed record ListSessionsInput(DateOnly Date, IReadOnlyList<string> SessionNames, string? TimeZone);