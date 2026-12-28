using DustInTheWind.ConsoleTools.Commando;

namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// A usage error: none of the options a command needs one of is given, which Commando has no way to declare, so the
/// command checks it. A flag given <c>false</c>, or a value left empty, counts as not given. Commando writes it to
/// stderr, with a hint at the command's help, and exits with code 2, as it does for its own usage errors.
/// </summary>
/// <param name="commandName">The name of the command.</param>
/// <param name="optionNames">
/// The options the command needs one of, as the user types them, such as <c>--date</c> and <c>--today</c>.
/// </param>
internal sealed class OptionMissingException(string commandName, params IReadOnlyList<string> optionNames)
	: CommandUsageException(commandName, $"Option {OptionNameList.Format(optionNames, "or")} is needed.");