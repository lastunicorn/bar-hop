using DustInTheWind.TradingBacktest.UseCases.ListBars;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListBars;

/// <summary>
/// What <see cref="ListBarsView"/> displays.
/// </summary>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListBarsViewModel(string DataLocation, ListBarsResult Result);