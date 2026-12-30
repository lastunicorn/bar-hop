using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListSessionBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// Displays the trading sessions of historical data as tables, one row per session and day, with its start and end in
/// UTC, the open, high, low and close of its bars, and their number, or, on stderr, why they could not be listed. The
/// sessions are in a single table, or in a table for each session or for each day, as the user asked. The name of a
/// single session is in the title, and the names of several are in a column. The titles name the instrument of the data,
/// when it does, and the prices are written with the decimals of its symbol, or, with a warning on stderr, as the data
/// writes them, when it is no known symbol. When the symbol given overrides another instrument the data names, a warning
/// on stderr names both, once, whatever the number of tables, even when there are no sessions.
/// </summary>
internal sealed class ListSessionBarsView : ViewBase<ListSessionBarsViewModel>
{
	private const string DateFormat = "yyyy-MM-dd";
	private const string TimeFormat = "yyyy-MM-dd HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public override void Display(ListSessionBarsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListSessionBarsResult.SuccessResult success:
				DisplaySessionBars(success, viewModel.GroupBy);
				WarnOfOverriddenInstrument(success.Instrument, success.OverriddenInstrument);
				break;

			case ListSessionBarsResult.SessionNotFoundResult sessionNotFound:
				WriteError(SessionNotFoundMessage.Create(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames));
				break;

			case ListSessionBarsResult.SymbolNotFoundResult symbolNotFound:
				WriteError(SymbolNotFoundMessage.Create([symbolNotFound.UnknownSymbolName], symbolNotFound.KnownSymbolNames));
				break;

			case ListSessionBarsResult.FormatNotFoundResult formatNotFound:
				WriteError(FormatNotFoundMessage.Create(formatNotFound.UnknownFormat, formatNotFound.KnownFormats));
				break;

			case ListSessionBarsResult.TimeZoneNotFoundResult timeZoneNotFound:
				WriteError(TimeZoneNotFoundMessage.Create(timeZoneNotFound.TimeZone));
				break;

			case ListSessionBarsResult.InvalidTimeIntervalResult:
				WriteError("The end time is not after the start time. The sessions displayed are those starting from the "
					+ "start time, included, to the end time, excluded.");
				break;

			case ListSessionBarsResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, viewModel.DataFormat, viewModel.DataTimeZone,
					barsNotRead.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private void DisplaySessionBars(ListSessionBarsResult.SuccessResult success, SessionBarGrouping? groupBy)
	{
		if (success.SessionBars.Count == 0)
		{
			Console.WriteLine("There are no sessions.");
			return;
		}

		PriceFormat priceFormat = new(success.PriceDecimals);

		switch (groupBy)
		{
			case null:
				DisplayInOneTable(success.Instrument, success.SessionNames, success.SessionBars, priceFormat);
				break;

			case SessionBarGrouping.Session:
				DisplayBySession(success.Instrument, success.SessionNames, success.SessionBars, priceFormat);
				break;

			case SessionBarGrouping.Date:
				DisplayByDate(success.Instrument, success.SessionNames, success.SessionBars, priceFormat);
				break;

			default:
				throw new UnreachableException();
		}

		WarnOfUnknownSymbol(success.Instrument, success.PriceDecimals);
	}

	/// <summary>
	/// A single table: the name of a single session in the title, or those of several in a column.
	/// </summary>
	private static void DisplayInOneTable(string? instrument, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars, PriceFormat priceFormat)
	{
		if (sessionNames.Count == 1)
			DisplayTable(InstrumentTitle.Create(instrument, $"{sessionNames[0]} session"), false, sessionBars, priceFormat);
		else
			DisplayTable(InstrumentTitle.Create(instrument, "sessions"), true, sessionBars, priceFormat);
	}

	private static void DisplayTable(string title, bool hasSessionColumn, IEnumerable<SessionBarRow> sessionBars,
		PriceFormat priceFormat)
	{
		DataGrid dataGrid = new(title);

		if (hasSessionColumn)
			dataGrid.Columns.Add(new Column("Session"));

		dataGrid.Columns.Add(new Column("Start (UTC)"));
		dataGrid.Columns.Add(new Column("End (UTC)"));
		dataGrid.Columns.Add(new Column("Open", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("High", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Low", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Close", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Bars", HorizontalAlignment.Right));

		foreach (SessionBarRow sessionBar in sessionBars)
		{
			List<string> cells = [];

			if (hasSessionColumn)
				cells.Add(sessionBar.SessionName);

			cells.Add(sessionBar.Start.ToString(TimeFormat));
			cells.Add(sessionBar.End.ToString(TimeFormat));
			cells.Add(priceFormat.Format(sessionBar.Open));
			cells.Add(priceFormat.Format(sessionBar.High));
			cells.Add(priceFormat.Format(sessionBar.Low));
			cells.Add(priceFormat.Format(sessionBar.Close));
			cells.Add(sessionBar.BarCount.ToString());

			dataGrid.Rows.Add(cells.ToArray());
		}

		dataGrid.Display();
	}

	/// <summary>
	/// A table for each session having bars, in the order of the known sessions, its name in the title, the tables
	/// separated by an empty line.
	/// </summary>
	private static void DisplayBySession(string? instrument, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars, PriceFormat priceFormat)
	{
		bool isFirstTable = true;

		foreach (string sessionName in sessionNames)
		{
			List<SessionBarRow> sessionBarsOfSession = sessionBars
				.Where(x => x.SessionName == sessionName)
				.ToList();

			if (sessionBarsOfSession.Count == 0)
				continue;

			if (!isFirstTable)
				Console.WriteLine();

			DisplayTable(InstrumentTitle.Create(instrument, $"{sessionName} session"), false, sessionBarsOfSession, priceFormat);
			isFirstTable = false;
		}
	}

	/// <summary>
	/// A table for each day sessions start on, in UTC, in the order of the days, its date in the title, with the name of a
	/// single session, or those of several in a column, the tables separated by an empty line.
	/// </summary>
	private static void DisplayByDate(string? instrument, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars, PriceFormat priceFormat)
	{
		IEnumerable<IGrouping<DateOnly, SessionBarRow>> sessionBarsByDate = sessionBars
			.GroupBy(x => DateOnly.FromDateTime(x.Start));

		bool isFirstTable = true;

		foreach (IGrouping<DateOnly, SessionBarRow> sessionBarsOfDate in sessionBarsByDate)
		{
			if (!isFirstTable)
				Console.WriteLine();

			string date = sessionBarsOfDate.Key.ToString(DateFormat);

			if (sessionNames.Count == 1)
			{
				string title = InstrumentTitle.Create(instrument, $"{sessionNames[0]} session starting on {date}");
				DisplayTable(title, false, sessionBarsOfDate, priceFormat);
			}
			else
			{
				string title = InstrumentTitle.Create(instrument, $"sessions starting on {date}");
				DisplayTable(title, true, sessionBarsOfDate, priceFormat);
			}

			isFirstTable = false;
		}
	}

	private void WarnOfUnknownSymbol(string? instrument, int? priceDecimals)
	{
		if (instrument is not null && priceDecimals is null)
			WriteWarning(UnknownSymbolMessage.Create(instrument));
	}

	private void WarnOfOverriddenInstrument(string? instrument, string? overriddenInstrument)
	{
		if (instrument is not null && overriddenInstrument is not null)
			WriteWarning(OverriddenInstrumentMessage.Create(overriddenInstrument, instrument));
	}
}