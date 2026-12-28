using DustInTheWind.ConsoleTools.Commando;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// A usage error: two options given together, while each one excludes the other, which Commando has no way to declare,
/// so the command checks it. Commando writes it to stderr, with a hint at the command's help, and exits with code 2, as
/// it does for its own usage errors.
/// </summary>
/// <param name="commandName">The name of the command.</param>
/// <param name="optionName">One of the options, as the user types it, such as <c>--date</c>.</param>
/// <param name="otherOptionName">The other one, as the user types it, such as <c>--today</c>.</param>
internal sealed class OptionsExcludeEachOtherException(string commandName, string optionName, string otherOptionName)
	: CommandUsageException(commandName, $"Options '{optionName}' and '{otherOptionName}' cannot be given together.");