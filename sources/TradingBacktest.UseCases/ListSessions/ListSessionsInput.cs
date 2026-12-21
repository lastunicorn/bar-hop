namespace DustInTheWind.TradingBacktest.UseCases.ListSessions;

/// <summary>
/// The input of <see cref="ListSessionsUseCase"/>.
/// </summary>
/// <param name="Date">The day the sessions start on, on the clock of each session's start.</param>
/// <param name="SessionNames">
/// The names of the sessions to list, case ignored, or none for every known session.
/// </param>
public sealed record ListSessionsInput(DateOnly Date, IReadOnlyList<string> SessionNames);