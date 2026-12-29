using DustInTheWind.Switchboard;

namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// The input of <see cref="RunBacktestUseCase"/>. The backtest runs on the bars whose time, the start of their period,
/// is from the start time, included, to the end time, excluded, on the clock of the bars' times.
/// </summary>
/// <param name="StrategyName">
/// The name of the strategy to backtest: the one its <see cref="PluginAttribute"/> gives, or its class's name without
/// one. Case is ignored.
/// </param>
/// <param name="DataLocation">
/// Where the historical data to run the backtest on is: for now, the path of a file, or of a folder of files.
/// </param>
/// <param name="StartTime">The first time a bar the backtest runs on may start at, or <c>null</c> to run from the first bar.</param>
/// <param name="EndTime">
/// The time from which the bars are no longer run on, or <c>null</c> to run to the last bar.
/// </param>
public sealed record RunBacktestInput(string StrategyName, string DataLocation, DateTime? StartTime, DateTime? EndTime);