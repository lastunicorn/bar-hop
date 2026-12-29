namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The title of a table of the data of an instrument, which names it when the data does.
/// </summary>
internal static class InstrumentTitle
{
	/// <summary>
	/// Creates the title: the name of the instrument, then what the table holds, such as "EURUSD bars", or what it holds
	/// alone, capitalized, such as "Bars", for data that names no instrument.
	/// </summary>
	/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
	/// <param name="subject">What the table holds, as it reads after the name of the instrument: "bars", "London session".</param>
	public static string Create(string? instrument, string subject)
	{
		if (instrument is not null)
			return $"{instrument} {subject}";

		return char.ToUpperInvariant(subject[0]) + subject[1..];
	}
}