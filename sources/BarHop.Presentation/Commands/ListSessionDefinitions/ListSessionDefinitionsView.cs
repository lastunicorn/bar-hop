using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionDefinitions;

/// <summary>
/// Displays the trading sessions by the hours they are defined by as a table, one row per session, with the time of day
/// it starts and ends at and the time zone whose clock they are on, or, on stderr, the names that no known session has.
/// </summary>
internal sealed class ListSessionDefinitionsView : ViewBase<ListSessionDefinitionsViewModel>
{
	private const string TimeOfDayFormat = "HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public override void Display(ListSessionDefinitionsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListSessionDefinitionsResult.SuccessResult success:
				DisplaySessions(success.Sessions);
				break;

			case ListSessionDefinitionsResult.SessionNotFoundResult sessionNotFound:
				WriteError(SessionNotFoundMessage.Create(sessionNotFound.UnknownSessionNames, sessionNotFound.KnownSessionNames));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplaySessions(IReadOnlyList<SessionDefinitionRow> sessions)
	{
		DataGrid dataGrid = new("Trading sessions (definitions)");
		dataGrid.Columns.Add(new Column("Session"));
		dataGrid.Columns.Add(new Column("Start"));
		dataGrid.Columns.Add(new Column("End"));
		dataGrid.Columns.Add(new Column("Time zone"));

		foreach (SessionDefinitionRow session in sessions)
		{
			dataGrid.Rows.Add(
				session.Name,
				session.StartTime.ToString(TimeOfDayFormat),
				session.EndTime.ToString(TimeOfDayFormat),
				FormatTimeZone(session));
		}

		dataGrid.Display();
	}

	/// <summary>
	/// "Europe/London", or the start's zone, then the end's, when they differ.
	/// </summary>
	private static string FormatTimeZone(SessionDefinitionRow session)
	{
		return session.StartTimeZone == session.EndTimeZone
			? session.StartTimeZone
			: $"{session.StartTimeZone} - {session.EndTimeZone}";
	}
}