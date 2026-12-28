using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionDefinitions;

/// <summary>
/// The <c>sessions</c> command given the names of sessions, and no day: displays those trading sessions by the hours they
/// are defined by, on the clock of their own time zones. Commando runs it rather than the <c>sessions</c> command given a
/// day, which has options it is not given.
/// </summary>
[NamedCommand("sessions", Description = "Displays the trading sessions named by the hours they are defined by.")]
[CommandOrder(31)]
public sealed class ListSessionDefinitionsCommand(ListSessionDefinitionsUseCase listSessionDefinitions)
	: IConsoleCommand<ListSessionDefinitionsViewModel>
{
	/// <summary>
	/// The names of the sessions to display.
	/// </summary>
	[NamedParameter("sessions", ShortName = 's',
		Description = "The names of the sessions, separated by commas, such as \"London,New York\".")]
	public List<string> SessionNames { get; set; } = [];

	/// <summary>
	/// Lists the sessions named by the hours they are defined by.
	/// </summary>
	public Task<ListSessionDefinitionsViewModel> Execute()
	{
		ListSessionDefinitionsInput input = new(SessionNames);
		ListSessionDefinitionsResult result = listSessionDefinitions.Execute(input);

		return Task.FromResult(new ListSessionDefinitionsViewModel(result));
	}
}