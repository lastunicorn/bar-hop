using System.Diagnostics;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.TradingBacktest.UseCases.ListSessions;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListSessions;

/// <summary>
/// Displays the trading sessions starting on a day as a table, one row per session, with the instants they start and
/// end at in UTC and the hours they are defined by, or the names that no known session has.
/// </summary>
internal sealed class ListSessionsView : IView<ListSessionsViewModel>
{
	private const string DateFormat = "yyyy-MM-dd";
	private const string TimeFormat = "yyyy-MM-dd HH:mm";
	private const string TimeOfDayFormat = "HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public void Display(ListSessionsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListSessionsResult.SuccessResult success:
				DisplaySessions(viewModel.Date, success.Sessions);
				break;

			case ListSessionsResult.SessionNotFoundResult sessionNotFound:
				DisplaySessionNotFound(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames);
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplaySessions(DateOnly date, IReadOnlyList<SessionRow> sessions)
	{
		DataGrid dataGrid = new($"Sessions starting on {date.ToString(DateFormat)}");
		dataGrid.Columns.Add(new Column("Session"));
		dataGrid.Columns.Add(new Column("Start (UTC)"));
		dataGrid.Columns.Add(new Column("End (UTC)"));
		dataGrid.Columns.Add(new Column("Local hours"));

		foreach (SessionRow session in sessions)
		{
			dataGrid.Rows.Add(
				session.Name,
				session.Start.ToString(TimeFormat),
				session.End.ToString(TimeFormat),
				FormatLocalHours(session));
		}

		dataGrid.Display();
	}

	/// <summary>
	/// "08:00-16:30 Europe/London", or each bound with its own zone when they differ.
	/// </summary>
	private static string FormatLocalHours(SessionRow session)
	{
		string localStartTime = session.LocalStartTime.ToString(TimeOfDayFormat);
		string localEndTime = session.LocalEndTime.ToString(TimeOfDayFormat);

		return session.StartTimeZone == session.EndTimeZone
			? $"{localStartTime}-{localEndTime} {session.StartTimeZone}"
			: $"{localStartTime} {session.StartTimeZone} - {localEndTime} {session.EndTimeZone}";
	}

	private static void DisplaySessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		string unknownSessions = unknownSessionNames.Count == 1
			? $"There is no session named '{unknownSessionNames[0]}'."
			: $"There are no sessions named {string.Join(", ", unknownSessionNames.Select(x => $"'{x}'"))}.";

		CustomConsole.WriteLineError($"{unknownSessions} The sessions are: {string.Join(", ", knownSessionNames)}.");
	}
}