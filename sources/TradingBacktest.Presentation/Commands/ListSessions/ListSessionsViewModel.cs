using DustInTheWind.TradingBacktest.UseCases.ListSessions;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListSessions;

/// <summary>
/// What <see cref="ListSessionsView"/> displays.
/// </summary>
/// <param name="Date">The day the sessions start on, as the user gave it.</param>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListSessionsViewModel(DateOnly Date, ListSessionsResult Result);