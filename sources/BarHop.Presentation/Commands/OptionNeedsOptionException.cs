using DustInTheWind.ConsoleTools.Commando;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// A usage error: an option given without another option that it needs, which Commando has no way to declare, so the
/// command checks it. Commando writes it to stderr, with a hint at the command's help, and exits with code 2, as it does
/// for its own usage errors.
/// </summary>
/// <param name="commandName">The name of the command.</param>
/// <param name="optionName">The option given, as the user types it, such as <c>--timezone</c>.</param>
/// <param name="neededOptionName">The option it needs, as the user types it, such as <c>--date</c>.</param>
internal sealed class OptionNeedsOptionException(string commandName, string optionName, string neededOptionName)
	: CommandUsageException(commandName, $"Option '{optionName}' needs option '{neededOptionName}'.");