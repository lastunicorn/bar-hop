using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The <c>sessions</c> command: displays the trading sessions starting on a day, with the instants they start and end
/// at, on the clock of a time zone.
/// </summary>
[NamedCommand("sessions", Description = "Displays the trading sessions starting on a day.")]
public sealed class ListSessionsCommand(ListSessionsUseCase listSessions) : IConsoleCommand<ListSessionsViewModel>
{
	/// <summary>
	/// The day the sessions start on.
	/// </summary>
	[NamedParameter("date", ShortName = 'd', Description = "The day the sessions start on, as yyyy-MM-dd, on the clock of each session.")]
	public DateOnly Date { get; set; }

	/// <summary>
	/// The names of the sessions to display, or none for every known session.
	/// </summary>
	[NamedParameter("sessions", ShortName = 's', IsMandatory = false,
		Description = "The names of the sessions, separated by commas, such as \"London,New York\". All of them by default.")]
	public List<string> SessionNames { get; set; } = [];

	/// <summary>
	/// The id of the time zone to display the instants on the clock of, or <c>null</c> for UTC.
	/// </summary>
	[NamedParameter("timezone", ShortName = 't', IsMandatory = false,
		Description = "The time zone to display the start and the end of the sessions in, case ignored: by its IANA id, such as Europe/Bucharest or America/New_York, or as a fixed offset from UTC, such as UTC+2 or UTC-05:30, which does not follow daylight saving time. UTC by default.")]
	public string? TimeZone { get; set; }

	/// <summary>
	/// Lists the sessions.
	/// </summary>
	public Task<ListSessionsViewModel> Execute()
	{
		ListSessionsInput input = new(Date, SessionNames, TimeZone);
		ListSessionsResult result = listSessions.Execute(input);

		return Task.FromResult(new ListSessionsViewModel(Date, result));
	}
}