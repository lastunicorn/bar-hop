namespace DustInTheWind.TradingBacktest.Domain.Sessions;

/// <summary>
/// The known trading sessions selected by their names, and the names asked for that no known session has.
/// </summary>
/// <param name="Sessions">The sessions having one of the names, each one once, in the order of <see cref="KnownTradingSessions.All"/>.</param>
/// <param name="UnknownNames">The names no known session has, each one once, in the order they were asked for.</param>
public sealed record TradingSessionSelection(IReadOnlyList<TradingSession> Sessions, IReadOnlyList<string> UnknownNames);