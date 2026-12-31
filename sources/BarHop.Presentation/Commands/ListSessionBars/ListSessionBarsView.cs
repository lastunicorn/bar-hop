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
/// when it does, with a warning on stderr when it is no known symbol, and the prices are written with the decimals of the
/// tick of the data, or, with a warning on stderr, as the data writes them, when it is not known. When the symbol given
/// overrides another instrument the data names, a warning on stderr names both, once, whatever the number of tables,
/// even when there are no sessions, and so does one when the tick size given of the data overrides another the data
/// reports.
/// </summary>
internal sealed class ListSessionBarsView : ViewBase<ListSessionBarsViewModel>
{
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
				WarnOfUnknownSymbol(success.Instrument, success.IsKnownSymbol);
				WarnOfOverriddenInstrument(success.Instrument, success.OverriddenInstrument);
				WarnOfOverriddenTickSize(success.OverriddenTickSize, viewModel.TickSize);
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

			case ListSessionBarsResult.InvalidTickSizeResult:
				WriteError(InvalidTickSizeMessage.Create(viewModel.TickSize));
				break;

			case ListSessionBarsResult.InvalidTimeIntervalResult:
				WriteError(InvalidTimeIntervalMessage.Create("The sessions displayed are those"));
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
			Console.WriteLine(NoSessionsMessage.Create());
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

		WarnOfUnknownTickSize(success.PriceDecimals);
	}

	/// <summary>
	/// A single table: the name of a single session in the title, or those of several in a column.
	/// </summary>
	private static void DisplayInOneTable(string? instrument, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars, PriceFormat priceFormat)
	{
		if (sessionNames.Count == 1)
			DisplayTable(new SessionBarsTitle(instrument, sessionNames[0]), false, sessionBars, priceFormat);
		else
			DisplayTable(new SessionBarsTitle(instrument, null), true, sessionBars, priceFormat);
	}

	private static void DisplayTable(SessionBarsTitle title, bool hasSessionColumn, IEnumerable<SessionBarRow> sessionBars,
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

			DisplayTable(new SessionBarsTitle(instrument, sessionName), false, sessionBarsOfSession, priceFormat);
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

			DateOnly date = sessionBarsOfDate.Key;

			if (sessionNames.Count == 1)
			{
				SessionBarsTitle title = new(instrument, sessionNames[0], date);
				DisplayTable(title, false, sessionBarsOfDate, priceFormat);
			}
			else
			{
				SessionBarsTitle title = new(instrument, null, date);
				DisplayTable(title, true, sessionBarsOfDate, priceFormat);
			}

			isFirstTable = false;
		}
	}

	private void WarnOfUnknownTickSize(int? priceDecimals)
	{
		if (priceDecimals is null)
			WriteWarning(UnknownTickSizeMessage.Create());
	}

	private void WarnOfUnknownSymbol(string? instrument, bool isKnownSymbol)
	{
		if (instrument is not null && !isKnownSymbol)
			WriteWarning(UnknownSymbolMessage.Create(instrument));
	}

	private void WarnOfOverriddenInstrument(string? instrument, string? overriddenInstrument)
	{
		if (instrument is not null && overriddenInstrument is not null)
			WriteWarning(OverriddenInstrumentMessage.Create(overriddenInstrument, instrument));
	}

	private void WarnOfOverriddenTickSize(decimal? overriddenTickSize, decimal? tickSize)
	{
		if (overriddenTickSize is not null && tickSize is not null)
			WriteWarning(OverriddenTickSizeMessage.Create(overriddenTickSize.Value, tickSize.Value));
	}
}