using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;

/// <summary>
/// What <see cref="RunBacktestView"/> displays.
/// </summary>
/// <param name="Positions">The positions opened by the backtest, in the order they were opened.</param>
public sealed record RunBacktestViewModel(IReadOnlyList<PositionRow> Positions);