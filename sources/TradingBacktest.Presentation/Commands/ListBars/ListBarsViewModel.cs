using DustInTheWind.TradingBacktest.UseCases.ListBars;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListBars;

/// <summary>
/// What <see cref="ListBarsView"/> displays.
/// </summary>
/// <param name="Bars">The bars, in chronological order.</param>
public sealed record ListBarsViewModel(IReadOnlyList<BarRow> Bars);