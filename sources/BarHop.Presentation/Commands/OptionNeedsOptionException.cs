using DustInTheWind.ConsoleTools.Commando;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// A usage error: an option given without another option that it needs, or without any of the options it needs one of,
/// which Commando has no way to declare, so the command checks it. Commando writes it to stderr, with a hint at the
/// command's help, and exits with code 2, as it does for its own usage errors.
/// </summary>
/// <param name="commandName">The name of the command.</param>
/// <param name="optionName">The option given, as the user types it, such as <c>--timezone</c>.</param>
/// <param name="neededOptionNames">
/// The options it needs one of, as the user types them, such as <c>--date</c> and <c>--today</c>.
/// </param>
internal sealed class OptionNeedsOptionException(string commandName, string optionName, params IReadOnlyList<string> neededOptionNames)
	: CommandUsageException(commandName, $"Option '{optionName}' needs option {FormatOptionNames(neededOptionNames)}.")
{
	/// <summary>
	/// "'--date'", or "'--date' or '--today'".
	/// </summary>
	private static string FormatOptionNames(IReadOnlyList<string> optionNames)
	{
		return string.Join(" or ", optionNames.Select(x => $"'{x}'"));
	}
}