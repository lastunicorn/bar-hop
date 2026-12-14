using DustInTheWind.TradingBacktest.Domain.Strategies;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// The input of <see cref="RunBacktestUseCase"/>.
/// </summary>
/// <param name="StrategyName">
/// The name of the strategy to backtest, as its <see cref="StrategyAttribute"/> gives it; case is ignored.
/// </param>
public sealed record RunBacktestInput(string StrategyName);