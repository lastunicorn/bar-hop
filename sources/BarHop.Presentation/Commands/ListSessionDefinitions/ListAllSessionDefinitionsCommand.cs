using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionDefinitions;

/// <summary>
/// The <c>sessions</c> command given no argument: displays every known trading session by the hours it is defined by, on
/// the clock of its own time zone. It has no parameters, so that it is the only <c>sessions</c> command that gets a value
/// for each of its parameters from an empty command line, which Commando then runs. With an optional <c>--sessions</c>
/// instead of <see cref="ListSessionDefinitionsCommand"/>, it would tie with the <c>sessions</c> command given a day, whose
/// options are all optional too.
/// </summary>
[NamedCommand("sessions", Description = "Displays the trading sessions by the hours they are defined by.")]
[CommandOrder(30)]
public sealed class ListAllSessionDefinitionsCommand(ListSessionDefinitionsUseCase listSessionDefinitions)
	: IConsoleCommand<ListSessionDefinitionsViewModel>
{
	/// <summary>
	/// Lists every known session by the hours it is defined by.
	/// </summary>
	public Task<ListSessionDefinitionsViewModel> Execute()
	{
		ListSessionDefinitionsInput input = new([]);
		ListSessionDefinitionsResult result = listSessionDefinitions.Execute(input);

		return Task.FromResult(new ListSessionDefinitionsViewModel(result));
	}
}