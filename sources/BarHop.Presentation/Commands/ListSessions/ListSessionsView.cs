using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// Displays the trading sessions starting on a day as a table, one row per session, with the instants they start and
/// end at, on the clock of the time zone asked for, and the hours they are defined by, or, on stderr, the names that no
/// known session has or the id that no time zone has.
/// </summary>
internal sealed class ListSessionsView : ViewBase<ListSessionsViewModel>
{
	private const string DateFormat = "yyyy-MM-dd";
	private const string TimeFormat = "yyyy-MM-dd HH:mm";
	private const string TimeOfDayFormat = "HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public override void Display(ListSessionsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListSessionsResult.SuccessResult success:
				DisplaySessions(viewModel.Date, success.Sessions, success.TimeZone);
				break;

			case ListSessionsResult.SessionNotFoundResult sessionNotFound:
				DisplaySessionNotFound(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames);
				break;

			case ListSessionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				WriteError($"There is no time zone '{timeZoneNotFound.TimeZone}'. A time zone is given by its IANA id, "
					+ "such as Europe/London, America/New_York or UTC, or as an offset from UTC, from UTC-14:00 to "
					+ "UTC+14:00, such as UTC+2 or UTC-05:30.");
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplaySessions(DateOnly date, IReadOnlyList<SessionRow> sessions, string timeZone)
	{
		DataGrid dataGrid = new($"Sessions starting on {date.ToString(DateFormat)}");
		dataGrid.Columns.Add(new Column("Session"));
		dataGrid.Columns.Add(new Column($"Start ({timeZone})"));
		dataGrid.Columns.Add(new Column($"End ({timeZone})"));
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

	private void DisplaySessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		string unknownSessions = unknownSessionNames.Count == 1
			? $"There is no session named '{unknownSessionNames[0]}'."
			: $"There are no sessions named {string.Join(", ", unknownSessionNames.Select(x => $"'{x}'"))}.";

		WriteError($"{unknownSessions} The sessions are: {string.Join(", ", knownSessionNames)}.");
	}
}