namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// Writes the names of options as a list, for the messages of the usage errors the commands find.
/// </summary>
internal static class OptionNameList
{
	/// <summary>
	/// Writes the names quoted, the last two joined by the conjunction: "'--date'", "'--date' or '--today'", or
	/// "'--date', '--today' or '--tomorrow'".
	/// </summary>
	/// <param name="optionNames">The names of the options, at least one, as the user types them.</param>
	/// <param name="conjunction">The word joining the last two names, such as <c>or</c> or <c>and</c>.</param>
	public static string Format(IReadOnlyList<string> optionNames, string conjunction)
	{
		string[] quotedNames = optionNames
			.Select(x => $"'{x}'")
			.ToArray();

		if (quotedNames.Length == 1)
			return quotedNames[0];

		return $"{string.Join(", ", quotedNames[..^1])} {conjunction} {quotedNames[^1]}";
	}
}