using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// What <see cref="RunBacktestView"/> displays.
/// </summary>
/// <param name="StrategyName">The name of the strategy asked for, as the user gave it.</param>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="DataFormat">The name of the format the historical data is in, as the user gave it.</param>
/// <param name="DataTimeZone">
/// The id of the time zone the historical data writes its times on, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="DataTimeframe">
/// The length of the bars of the historical data, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="PointSize">
/// The size of the points the historical data counts its spreads in, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="Timeframe">The timeframe the bars were to be resampled to, as the user gave it, or <c>null</c>.</param>
/// <param name="Result">The outcome of the backtest.</param>
public sealed record RunBacktestViewModel(string StrategyName, string DataLocation, string DataFormat,
	string? DataTimeZone, string? DataTimeframe, decimal? PointSize, string? Timeframe, RunBacktestResult Result)
	: IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when no strategy has the name given, no known symbol has the name given, no bar
	/// store has the format given, no time zone has the id given, the point size is not positive, the timeframe or the
	/// data's is not one, the end time is not after the start time, the bars of the historical data could not be read,
	/// the data names another timeframe than the one given of it, or the timeframe is not a whole multiple of the
	/// data's, and 0 when the backtest ran, even with a warning.
	/// </summary>
	public int ExitCode => Result is RunBacktestResult.SuccessResult ? 0 : 1;
}