using DustInTheWind.Switchboard;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// The input of <see cref="RunBacktestUseCase"/>.
/// </summary>
/// <param name="StrategyName">
/// The name of the strategy to backtest: the one its <see cref="PluginAttribute"/> gives, or its class's name without
/// one. Case is ignored.
/// </param>
/// <param name="DataLocation">
/// Where the historical data to run the backtest on is: for now, the path of a file, or of a folder of files.
/// </param>
public sealed record RunBacktestInput(string StrategyName, string DataLocation);