using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// The <c>sessions</c> command given historical data: displays the trading sessions the data covers, each one on each day,
/// with the open, high, low and close of its bars, all of them or those starting within a time interval, in a single table,
/// or in a table for each session or for each day, read in the format given, HistData's by default, and taken to be of
/// the symbol given, if any. Commando runs it rather than
/// the other <c>sessions</c> commands, which do not take <c>--data</c>, nor <c>--symbol</c>. Its options have no short names but <c>--sessions</c>'s and <c>--group-by</c>'s: <c>-d</c>
/// is <c>--date</c>'s in the <c>sessions</c> command given a day, and Commando, choosing the command before it converts
/// any value, would find both commands able to run <c>sessions -d 2026-01-15</c>.
/// </summary>
[NamedCommand("sessions", Description = "Displays the trading sessions of historical data, with their open, high, low and close.")]
[CommandOrder(33)]
public sealed class ListSessionBarsCommand(ListSessionBarsUseCase listSessionBars) : IConsoleCommand<ListSessionBarsViewModel>
{
	/// <summary>
	/// Where the historical data is.
	/// </summary>
	[NamedParameter("data",
		Description = "Where the historical data is: a file, or a folder of files, of one-minute bars, since a bar counts whole in the session it starts in.")]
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
	/// The name of the symbol the data is of, whatever the instrument the data names, or <c>null</c> to take the one the
	/// data names.
	/// </summary>
	[NamedParameter("symbol", IsMandatory = false, DefaultValueText = "the instrument the data names",
		Description = "The symbol the data is of, such as EURUSD, named in the titles. It overrides the instrument the data names, with a warning when they differ.")]
	public string? SymbolName { get; set; }

	/// <summary>
	/// The size of the tick the historical data is quoted in, which overrides the one the data reports, or <c>null</c>
	/// to take the one the data reports.
	/// </summary>
	[NamedParameter("tick-size", IsMandatory = false, DefaultValueText = "the one the format knows of the data",
		Description = "The tick size of the historical data, the smallest price change of the instrument at the broker or the vendor, such as 0.00001 for EURUSD, the prices being written with its decimals. It is MetaTrader's point, which metatrader exports count their spreads in: required for an export with a column for the spread. It overrides the one the format knows of the data, with a warning when they differ.")]
	public decimal? TickSize { get; set; }

	/// <summary>
	/// The names of the sessions to display, or none for every known session.
	/// </summary>
	[NamedParameter("sessions", ShortName = 's', IsMandatory = false, DefaultValueText = "all of them",
		Description = "The names of the sessions, separated by commas, such as \"London,New York\".")]
	public List<string> SessionNames { get; set; } = [];

	/// <summary>
	/// The first time a session displayed may start at, or <c>null</c> to display from the first one.
	/// </summary>
	[NamedParameter("start-time", IsMandatory = false,
		Description = "The first time a session displayed may start at, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", in UTC. From the first session by default.")]
	public DateTime? StartTime { get; set; }

	/// <summary>
	/// The time from which the sessions starting are no longer displayed, or <c>null</c> to display to the last one.
	/// </summary>
	[NamedParameter("end-time", IsMandatory = false,
		Description = "The time from which the sessions starting are no longer displayed, as yyyy-MM-dd or \"yyyy-MM-dd HH:mm\", in UTC. A session starting before it is displayed whole. To the last session by default.")]
	public DateTime? EndTime { get; set; }

	/// <summary>
	/// How the sessions are split into tables, or <c>null</c> for a single table. Its converter takes only the names of
	/// the values, which Commando's own conversion of an enum does not.
	/// </summary>
	[NamedParameter("group-by", ShortName = 'g', IsMandatory = false, DefaultValueText = "a single table",
		Converter = typeof(EnumNameConverter),
		Description = "Displays a table for each session, its name in the title, given session, or for each day, its date in the title, given date.")]
	public SessionBarGrouping? GroupBy { get; set; }

	/// <summary>
	/// Lists the sessions of the historical data. Commando takes a time given with an offset, such as
	/// <c>2026-01-15T10:00+02:00</c>, to UTC, and keeps a time without an offset as given, in UTC.
	/// </summary>
	public Task<ListSessionBarsViewModel> Execute()
	{
		ListSessionBarsInput input = new(DataLocation, DataFormat, DataTimeZone, SymbolName, TickSize, SessionNames,
			StartTime, EndTime);
		ListSessionBarsResult result = listSessionBars.Execute(input);

		return Task.FromResult(new ListSessionBarsViewModel(DataLocation, DataFormat, DataTimeZone, TickSize, GroupBy,
			result));
	}
}