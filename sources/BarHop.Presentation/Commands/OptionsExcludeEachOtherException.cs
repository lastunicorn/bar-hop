using DustInTheWind.ConsoleTools.Commando;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// A usage error: options given together, while each one excludes the others, which Commando has no way to declare, so
/// the command checks it. Commando writes it to stderr, with a hint at the command's help, and exits with code 2, as it
/// does for its own usage errors.
/// </summary>
/// <param name="commandName">The name of the command.</param>
/// <param name="optionNames">
/// The options given together, at least two, as the user types them, such as <c>--date</c> and <c>--today</c>.
/// </param>
internal sealed class OptionsExcludeEachOtherException(string commandName, params IReadOnlyList<string> optionNames)
	: CommandUsageException(commandName, $"Options {OptionNameList.Format(optionNames, "and")} cannot be given together.");