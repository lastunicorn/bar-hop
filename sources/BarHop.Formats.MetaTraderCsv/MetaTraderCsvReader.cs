using System.Globalization;

namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// Reads the bar exports of MetaTrader 4 and 5, and the files other providers give in their format, such as HistData's
/// MetaTrader downloads. An export holds one bar per line: its date, its time, its four prices, then up to three
/// optional fields, its tick volume, its real volume and its spread, in points. It comes in two shapes:
/// <code>
/// &lt;DATE&gt;	&lt;TIME&gt;	&lt;OPEN&gt;	&lt;HIGH&gt;	&lt;LOW&gt;	&lt;CLOSE&gt;	&lt;TICKVOL&gt;	&lt;VOL&gt;	&lt;SPREAD&gt;
/// 2026.07.01	00:00:00	1.14209	1.14218	1.14166	1.14212	17	0	20
///
/// 2020.01.02,00:00,1.12112,1.12112,1.12098,1.12098,10
/// </code>
/// The values are separated by commas, tabs or semicolons, whichever splits the first line that is not blank the
/// most. The date is <c>yyyy.MM.dd</c> and the time <c>HH:mm</c> or <c>HH:mm:ss</c>, on a clock the export does not
/// record. That first line is a header when its first value starts with <c>&lt;</c>, or is <c>date</c> or
/// <c>datetime</c>: its names give the columns, ignoring the case, the spaces and the angle brackets, with a few
/// aliases (<c>o</c>, <c>tickvolume</c>, <c>vol</c>), the first column of a name winning. Without a header, the columns
/// hold the fields in MetaTrader's order, as many as there are: 6 have no volume, 7 the tick volume, 9 the tick
/// volume, the real volume and the spread, and those after the ninth are ignored. Eight are ambiguous, MetaTrader
/// writing the tick volume and either the real volume or the spread, so the caller tells which.
/// </summary>
/// <remarks>
/// The records are what the lines hold, in their order: nothing is sorted, deduplicated, filled or converted. A volume
/// or a spread the export has no column for, or that a line leaves blank, is <c>null</c>, and one written with
/// decimals, as some exports do, is truncated to a whole number. Blank lines are skipped. The reader reads nothing
/// itself: it takes its text from the caller, and reads the lines as the records are enumerated.
/// </remarks>
public static class MetaTraderCsvReader
{
	/// <summary>
	/// The formats of the date and time of a bar, tried in this order.
	/// </summary>
	private static readonly string[] TimeFormats = ["yyyy.MM.dd HH:mm", "yyyy.MM.dd HH:mm:ss"];

	/// <summary>
	/// Reads the records of an export, as they are enumerated, so they are enumerated once.
	/// </summary>
	/// <param name="reader">The text of the export.</param>
	/// <param name="sourceName">The name of the export, such as its path, for the messages.</param>
	/// <param name="eighthHeaderlessField">
	/// The field of the eighth column of an export of eight columns without a header, which MetaTrader writes with the
	/// tick volume and either the real volume or the spread: <see cref="MetaTraderField.RealVolume"/>,
	/// <see cref="MetaTraderField.Spread"/>, or <c>null</c> when the caller cannot tell, which makes such an export
	/// malformed.
	/// </param>
	/// <exception cref="ArgumentException">
	/// <paramref name="eighthHeaderlessField"/> is neither the real volume nor the spread.
	/// </exception>
	/// <exception cref="InvalidDataException">
	/// While the records are enumerated: the export is malformed, with a line whose date, time or prices are missing or
	/// cannot be read, a volume or a spread that is not a number, a header that names no column for one of the date,
	/// the time and the prices, or columns too few, or ambiguous, without a header.
	/// </exception>
	public static IEnumerable<MetaTraderRecord> ReadRecords(TextReader reader, string sourceName, MetaTraderField? eighthHeaderlessField = null)
	{
		CheckEighthHeaderlessField(eighthHeaderlessField);

		return EnumerateRecords(reader, sourceName, eighthHeaderlessField);
	}

	private static void CheckEighthHeaderlessField(MetaTraderField? eighthHeaderlessField)
	{
		if (eighthHeaderlessField is not (null or MetaTraderField.RealVolume or MetaTraderField.Spread))
		{
			throw new ArgumentException("The eighth column of an export without a header holds either the real volume or the spread.",
				nameof(eighthHeaderlessField));
		}
	}

	private static IEnumerable<MetaTraderRecord> EnumerateRecords(TextReader reader, string sourceName, MetaTraderField? eighthHeaderlessField)
	{
		MetaTraderLayout? layout = null;
		int lineNumber = 0;

		while (reader.ReadLine() is { } line)
		{
			lineNumber++;

			if (MetaTraderLayout.IsBlank(line))
				continue;

			if (layout is null)
			{
				layout = MetaTraderLayout.Detect(line, eighthHeaderlessField, sourceName, lineNumber);

				if (layout.HasHeader)
					continue;
			}

			string[] values = layout.SplitLine(line);
			yield return ParseRecord(sourceName, lineNumber, layout, values);
		}
	}

	private static MetaTraderRecord ParseRecord(string sourceName, int lineNumber, MetaTraderLayout layout, string[] values)
	{
		string[] missingFields = MetaTraderLayout.RequiredFields
			.Where(x => layout.GetValue(values, x).Length == 0)
			.Select(x => x.GetName())
			.ToArray();

		if (missingFields.Length > 0)
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: no {string.Join(", ", missingFields)}.");

		DateTime time = ParseTime(sourceName, lineNumber, layout.GetValue(values, MetaTraderField.Date), layout.GetValue(values, MetaTraderField.Time));
		decimal open = ParsePrice(sourceName, lineNumber, MetaTraderField.Open, layout.GetValue(values, MetaTraderField.Open));
		decimal high = ParsePrice(sourceName, lineNumber, MetaTraderField.High, layout.GetValue(values, MetaTraderField.High));
		decimal low = ParsePrice(sourceName, lineNumber, MetaTraderField.Low, layout.GetValue(values, MetaTraderField.Low));
		decimal close = ParsePrice(sourceName, lineNumber, MetaTraderField.Close, layout.GetValue(values, MetaTraderField.Close));
		long? tickVolume = ParseCount(sourceName, lineNumber, MetaTraderField.TickVolume, layout.GetValue(values, MetaTraderField.TickVolume));
		long? realVolume = ParseCount(sourceName, lineNumber, MetaTraderField.RealVolume, layout.GetValue(values, MetaTraderField.RealVolume));
		long? spread = ParseCount(sourceName, lineNumber, MetaTraderField.Spread, layout.GetValue(values, MetaTraderField.Spread));

		return new MetaTraderRecord(time, open, high, low, close, tickVolume, realVolume, spread);
	}

	private static DateTime ParseTime(string sourceName, int lineNumber, string date, string timeOfDay)
	{
		string value = $"{date} {timeOfDay}";

		if (!DateTime.TryParseExact(value, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime time))
		{
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: the date and time '{value}' are not "
				+ $"{string.Join(" or ", TimeFormats)}.");
		}

		return time;
	}

	private static decimal ParsePrice(string sourceName, int lineNumber, MetaTraderField field, string value)
	{
		if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal price))
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: the {field.GetName()} '{value}' is not a number.");

		return price;
	}

	/// <summary>
	/// Reads a volume or a spread, truncated to a whole number.
	/// </summary>
	/// <returns>The number, or <c>null</c> for a blank value.</returns>
	private static long? ParseCount(string sourceName, int lineNumber, MetaTraderField field, string value)
	{
		if (value.Length == 0)
			return null;

		if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal number))
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: the {field.GetName()} '{value}' is not a number.");

		decimal wholeNumber = decimal.Truncate(number);

		if (wholeNumber is < long.MinValue or > long.MaxValue)
			throw new InvalidDataException($"{sourceName}, line {lineNumber}: the {field.GetName()} '{value}' is too large.");

		return (long)wholeNumber;
	}

	/// <summary>
	/// Reads the fields an export has, as its first line that is not blank shows them, so that the caller tells an
	/// export from another file, and knows what its records hold, before reading them: that line is a header naming
	/// the columns of the date, the time and the prices, or the line of a bar, which <see cref="ReadRecords"/> reads.
	/// Only that line is read.
	/// </summary>
	/// <param name="reader">The text of the file.</param>
	/// <param name="eighthHeaderlessField">
	/// The field of the eighth column of an export of eight columns without a header, as for
	/// <see cref="ReadRecords"/>, or <c>null</c> when the caller cannot tell, which makes such a file no export.
	/// </param>
	/// <returns>
	/// The fields of the columns of the export, in the order they are declared in, or <c>null</c> when the text is no
	/// export: it has no line that is not blank, or the first one is neither such a header nor the line of a bar, as is
	/// the header of a CSV file of another format.
	/// </returns>
	/// <exception cref="ArgumentException">
	/// <paramref name="eighthHeaderlessField"/> is neither the real volume nor the spread.
	/// </exception>
	public static IReadOnlyList<MetaTraderField>? ReadFields(TextReader reader, MetaTraderField? eighthHeaderlessField = null)
	{
		CheckEighthHeaderlessField(eighthHeaderlessField);

		int lineNumber = 0;

		while (reader.ReadLine() is { } line)
		{
			lineNumber++;

			if (!MetaTraderLayout.IsBlank(line))
				return ReadLayoutFields(line, lineNumber, eighthHeaderlessField);
		}

		return null;
	}

	/// <summary>
	/// Reads the fields of the columns of an export from its first line that is not blank, making the checks
	/// <see cref="ReadRecords"/> makes of that line, so that a file whose fields are read is read as an export.
	/// </summary>
	/// <returns>The fields, or <c>null</c> when the line is neither a header nor the line of a bar.</returns>
	private static IReadOnlyList<MetaTraderField>? ReadLayoutFields(string line, int lineNumber, MetaTraderField? eighthHeaderlessField)
	{
		try
		{
			MetaTraderLayout layout = MetaTraderLayout.Detect(line, eighthHeaderlessField, string.Empty, lineNumber);

			if (!layout.HasHeader)
				ParseRecord(string.Empty, lineNumber, layout, layout.SplitLine(line));

			return layout.Columns.Keys
				.Order()
				.ToList();
		}
		catch (InvalidDataException)
		{
			return null;
		}
	}
}