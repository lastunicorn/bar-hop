using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListSessionBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// Displays the trading sessions of historical data as a table, one row per session and day, with its start and end in
/// UTC, the open, high, low and close of its bars, and their number, or, on stderr, why they could not be listed. The
/// name of a single session is in the title, and the names of several are in a column.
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
				DisplaySessionBars(success.SessionNames, success.SessionBars);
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

	private static void DisplaySessionBars(IReadOnlyList<string> sessionNames, IReadOnlyList<SessionBarRow> sessionBars)
	{
		if (sessionBars.Count == 0)
		{
			Console.WriteLine("There are no sessions.");
			return;
		}

		bool isSingleSession = sessionNames.Count == 1;
		string title = isSingleSession
			? $"{sessionNames[0]} session"
			: "Sessions";

		DataGrid dataGrid = new(title);

		if (!isSingleSession)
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

			if (!isSingleSession)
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
}