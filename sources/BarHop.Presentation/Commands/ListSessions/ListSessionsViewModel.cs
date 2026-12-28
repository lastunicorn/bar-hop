using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// What <see cref="ListSessionsView"/> displays.
/// </summary>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListSessionsViewModel(ListSessionsResult Result) : IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when a name is the name of no known session or no time zone has the id, and 0 when
	/// the sessions are listed.
	/// </summary>
	public int ExitCode => Result is ListSessionsResult.SuccessResult ? 0 : 1;
}