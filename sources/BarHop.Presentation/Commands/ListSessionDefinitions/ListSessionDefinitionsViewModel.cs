using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionDefinitions;

/// <summary>
/// What <see cref="ListSessionDefinitionsView"/> displays.
/// </summary>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListSessionDefinitionsViewModel(ListSessionDefinitionsResult Result) : IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when a name is the name of no known session, and 0 when the sessions are listed.
	/// </summary>
	public int ExitCode => Result is ListSessionDefinitionsResult.SuccessResult ? 0 : 1;
}