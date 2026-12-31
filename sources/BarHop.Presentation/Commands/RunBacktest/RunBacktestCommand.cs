using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The <c>backtest</c> command: runs a backtest of a strategy on historical data, as the data holds its bars or
/// resampled to a timeframe, all of them or those starting within a time interval, and displays the positions it
/// opened, read in the format given, HistData's by default, and taken to be of the symbol given, if any, a bar reaching
/// both the stop loss and the take profit of a position settling it as <c>--ambiguity</c> asks. The options of the
/// symbol and of the interval have no short names, <c>-s</c> being <c>--strategy</c>'s, while <c>--timeframe</c> has
/// the <c>-t</c> of the <c>bars</c> command.
/// </summary>
[NamedCommand("backtest", Description = "Runs a backtest on historical data.")]
[CommandOrder(10)]
public sealed class RunBacktestCommand(RunBacktestUseCase runBacktest) : IConsoleCommand<RunBacktestViewModel>
{
	/// <summary>
	/// The name of the strategy to backtest.
	/// </summary>
	[NamedParameter("strategy", ShortName = 's', Description = "The name of the strategy to backtest.")]
	public string StrategyName { get; set; } = string.Empty;

	/// <summary>
	/// Where the historical data to run the backtest on is.
	/// </summary>
	[NamedParameter("data", ShortName = 'd', Description = "Where the historical data is: a file, or a folder of files.")]
	public string DataLocation { get; set; } = string.Empty;

	/// <summary>
	/// The name of the format the historical data is in.
	/// </summary>
	[NamedParameter("data-format", ShortName = 'f', IsMandatory = false, DefaultValueText = DefaultDataFormat.Name,
		Description = "The format the historical data is in, such as histdata, dukascopy or metatrader: the name of a bar store.")]
	public string DataFormat { get; set; } = DefaultDataFormat.Name;

	/// <summary>
	/// The id of the time zone the historical data writes its times on, or <c>null</c> for the format's own clock.
	/// </summary>
	[NamedParameter("data-timezone", IsMandatory = false, DefaultValueText = "the format's own clock",
		Description = "The clock the historical data writes its times on, case ignored: an IANA time zone, such as America/New_York, an offset from UTC, such as UTC+2, or ny-close, the New York close time many MetaTrader servers run on: New York's plus 7 hours, midnight at 17:00 in New York. Required for metatrader, whose exports are on the clock of the broker's server.")]
	public string? DataTimeZone { get; set; }

	/// <summary>
	/// The length of the bars of the historical data, which overrides the one the data names, or <c>null</c> to take
	/// the one the data names.
	/// </summary>
	[NamedParameter("data-timeframe", IsMandatory = false, DefaultValueText = "the one the data names",
		Description = "The timeframe of the historical data, the length of its bars, such as 1m, so that --timeframe is checked to be a whole multiple of it: for data that does not name it, as some MetaTrader exports do not, or in place of the one the data names, with a warning when they differ.")]
	public string? DataTimeframe { get; set; }

	/// <summary>
	/// The name of the symbol the data is of, whatever the instrument the data names, or <c>null</c> to take the one the
	/// data names.
	/// </summary>
	[NamedParameter("symbol", IsMandatory = false, DefaultValueText = "the instrument the data names",
		Description = "The symbol the data is of, such as EURUSD, named in the title. It overrides the instrument the data names, with a warning when they differ.")]
	public string? SymbolName { get; set; }

	/// <summary>
	/// The size of the tick the historical data is quoted in, which overrides the one the data reports, or <c>null</c>
	/// to take the one the data reports.
	/// </summary>
	[NamedParameter("tick-size", IsMandatory = false, DefaultValueText = "the one the format knows of the data",
		Description = "The tick size of the historical data, the smallest price change of the instrument at the broker or the vendor, such as 0.00001 for EURUSD, the prices being written with its decimals. It is MetaTrader's point, which metatrader exports count their spreads in: required for an export with a column for the spread. It overrides the one the format knows of the data, with a warning when they differ.")]
	public decimal? TickSize { get; set; }

	/// <summary>
	/// The timeframe to resample the bars to before running on them, or <c>null</c> to run on them as the data holds them.
	/// </summary>
	[NamedParameter("timeframe", ShortName = 't', IsMandatory = false,
		Description = "The timeframe to resample the bars to before running on them, such as 5m, 15m, 1h, 4h or 1d. It must be a whole multiple of the timeframe the data names, or of --data-timeframe, as 15m of M5 data. Given with a time interval, the backtest runs on the resampled bars starting within it, each one whole. The bars as the data holds them by default.")]
	public string? Timeframe { get; set; }

	/// <summary>
	/// The first time a bar the backtest runs on may start at, or <c>null</c> to run from the first bar.
	/// </summary>
	[NamedParameter("start-time", IsMandatory = false,
		Description = "The first time a bar the backtest runs on may start at, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. From the first bar by default.")]
	public DateTime? StartTime { get; set; }

	/// <summary>
	/// The time from which the bars are no longer run on, or <c>null</c> to run to the last bar.
	/// </summary>
	[NamedParameter("end-time", IsMandatory = false,
		Description = "The time from which the bars are no longer run on, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", on the clock of the bars. The positions still open are closed at the close of the last bar starting before it. To the last bar by default.")]
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// What the backtest does with a position when one bar reaches both its stop loss and its take profit. Its converter
	/// takes the kebab case of the names, <c>assume-sl</c> for <see cref="AmbiguityOption.AssumeSl"/>, as the Python
	/// version writes them, which its value name lists, since the help would list the names otherwise.
	/// </summary>
	[NamedParameter("ambiguity", IsMandatory = false, ValueName = "exclude|assume-sl|assume-tp", DefaultValueText = "exclude",
		Converter = typeof(EnumNameConverter),
		Description = "What to do with a position when one bar reaches both its stop loss and its take profit, whose open, high, low and close do not tell which one it reached first: exclude closes it as ambiguous, at no price, so that it has no profit, assume-sl closes it at its stop loss, and assume-tp at its take profit.")]
	public AmbiguityOption Ambiguity { get; set; } = AmbiguityOption.Exclude;

	/// <summary>
	/// Runs the backtest. Commando takes a time given with an offset, such as <c>2026-01-05T10:00Z</c>, to UTC, the clock
	/// of the bars' times, and keeps a time without an offset as given.
	/// </summary>
	public Task<RunBacktestViewModel> Execute()
	{
		RunBacktestInput input = new(StrategyName, DataLocation, DataFormat, DataTimeZone, DataTimeframe, SymbolName,
			TickSize, Timeframe, StartTime, EndTime, ToAmbiguityHandling(Ambiguity));
		RunBacktestResult result = runBacktest.Execute(input);

		return Task.FromResult(new RunBacktestViewModel(StrategyName, DataLocation, DataFormat, DataTimeZone,
			DataTimeframe, TickSize, Timeframe, result));
	}

	private static AmbiguityHandling ToAmbiguityHandling(AmbiguityOption ambiguity)
	{
		return ambiguity switch
		{
			AmbiguityOption.Exclude => AmbiguityHandling.Exclude,
			AmbiguityOption.AssumeSl => AmbiguityHandling.AssumeStopLoss,
			AmbiguityOption.AssumeTp => AmbiguityHandling.AssumeTakeProfit,
			_ => throw new UnreachableException()
		};
	}
}