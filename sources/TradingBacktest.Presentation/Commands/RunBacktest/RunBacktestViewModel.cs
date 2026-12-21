using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;

/// <summary>
/// What <see cref="RunBacktestView"/> displays.
/// </summary>
/// <param name="StrategyName">The name of the strategy asked for, as the user gave it.</param>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="Result">The outcome of the backtest.</param>
public sealed record RunBacktestViewModel(string StrategyName, string DataLocation, RunBacktestResult Result);