namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The title of a table of the data of an instrument, which names it when the data does.
/// </summary>
/// <param name="instrument">The name of the instrument, or <c>null</c> if the data names none.</param>
/// <param name="subject">What the table holds, as it reads after the name of the instrument: "bars", "London session".</param>
internal sealed class InstrumentTitle(string? instrument, string subject)
{
	/// <summary>
	/// Writes the title: the name of the instrument, then what the table holds, such as "EURUSD bars", or what it holds
	/// alone, capitalized, such as "Bars", for data that names no instrument.
	/// </summary>
	public override string ToString()
	{
		if (instrument is not null)
			return $"{instrument} {subject}";

		return char.ToUpperInvariant(subject[0]) + subject[1..];
	}
}