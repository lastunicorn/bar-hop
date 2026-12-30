namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The message telling the user that a format asked for is the format of no bar store.
/// </summary>
internal static class FormatNotFoundMessage
{
	/// <summary>
	/// Creates the message, which lists the formats there are.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static string Create(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		string formats = knownFormats.Count switch
		{
			0 => "No formats are available.",
			1 => $"The only format is: {knownFormats[0]}.",
			_ => $"The formats are: {string.Join(", ", knownFormats)}."
		};

		return $"There is no format named '{unknownFormat}'. {formats}";
	}
}