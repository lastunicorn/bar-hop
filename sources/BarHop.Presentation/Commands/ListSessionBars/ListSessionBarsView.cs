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
/// single session is in the title, and the names of several are in a column.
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
				DisplaySessionBars(success.SessionNames, success.SessionBars, viewModel.GroupBy);
				break;

			case ListSessionBarsResult.SessionNotFoundResult sessionNotFound:
				WriteError(SessionNotFoundMessage.Create(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames));
				break;

			case ListSessionBarsResult.InvalidTimeIntervalResult:
				WriteError("The end time is not after the start time. The sessions displayed are those starting from the "
					+ "start time, included, to the end time, excluded.");
				break;

			case ListSessionBarsResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, barsNotRead.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplaySessionBars(IReadOnlyList<string> sessionNames, IReadOnlyList<SessionBarRow> sessionBars,
		SessionBarGrouping? groupBy)
	{
		if (sessionBars.Count == 0)
		{
			Console.WriteLine("There are no sessions.");
			return;
		}

		switch (groupBy)
		{
			case null:
				DisplayInOneTable(sessionNames, sessionBars);
				break;

			case SessionBarGrouping.Session:
				DisplayBySession(sessionNames, sessionBars);
				break;

			case SessionBarGrouping.Date:
				DisplayByDate(sessionNames, sessionBars);
				break;

			default:
				throw new UnreachableException();
		}
	}

	/// <summary>
	/// A single table: the name of a single session in the title, or those of several in a column.
	/// </summary>
	private static void DisplayInOneTable(IReadOnlyList<string> sessionNames, IReadOnlyList<SessionBarRow> sessionBars)
	{
		if (sessionNames.Count == 1)
			DisplayTable($"{sessionNames[0]} session", false, sessionBars);
		else
			DisplayTable("Sessions", true, sessionBars);
	}

	private static void DisplayTable(string title, bool hasSessionColumn, IEnumerable<SessionBarRow> sessionBars)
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
			cells.Add(sessionBar.Open.ToString());
			cells.Add(sessionBar.High.ToString());
			cells.Add(sessionBar.Low.ToString());
			cells.Add(sessionBar.Close.ToString());
			cells.Add(sessionBar.BarCount.ToString());

			dataGrid.Rows.Add(cells.ToArray());
		}

		dataGrid.Display();
	}

	/// <summary>
	/// A table for each session having bars, in the order of the known sessions, its name in the title, the tables
	/// separated by an empty line.
	/// </summary>
	private static void DisplayBySession(IReadOnlyList<string> sessionNames, IReadOnlyList<SessionBarRow> sessionBars)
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

			DisplayTable($"{sessionName} session", false, sessionBarsOfSession);
			isFirstTable = false;
		}
	}

	/// <summary>
	/// A table for each day sessions start on, in UTC, in the order of the days, its date in the title, with the name of a
	/// single session, or those of several in a column, the tables separated by an empty line.
	/// </summary>
	private static void DisplayByDate(IReadOnlyList<string> sessionNames, IReadOnlyList<SessionBarRow> sessionBars)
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
				DisplayTable($"{sessionNames[0]} session starting on {date}", false, sessionBarsOfDate);
			else
				DisplayTable($"Sessions starting on {date}", true, sessionBarsOfDate);

			isFirstTable = false;
		}
	}
}