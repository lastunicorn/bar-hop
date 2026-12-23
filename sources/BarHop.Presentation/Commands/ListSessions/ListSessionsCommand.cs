using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The <c>sessions</c> command: displays the trading sessions starting on a day, with the instants they start and end
/// at.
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
	/// Lists the sessions.
	/// </summary>
	public Task<ListSessionsViewModel> Execute()
	{
		ListSessionsInput input = new(Date, SessionNames);
		ListSessionsResult result = listSessions.Execute(input);

		return Task.FromResult(new ListSessionsViewModel(Date, result));
	}
}