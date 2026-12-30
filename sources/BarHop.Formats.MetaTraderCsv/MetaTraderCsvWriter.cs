using System.Globalization;

namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// Writes bars in two shapes of MetaTrader's exports, which <see cref="MetaTraderCsvReader"/> reads back. One is the
/// shape HistData's MetaTrader downloads have: one bar per line, without a header, its values separated by commas: its
/// date, its time, its four prices and its tick volume, as in
/// <c>2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0</c>. The other is MetaTrader 5's own, which names the
/// columns of the fields it holds in a header, and separates the values by tabs:
/// <code>
/// &lt;DATE&gt;	&lt;TIME&gt;	&lt;OPEN&gt;	&lt;HIGH&gt;	&lt;LOW&gt;	&lt;CLOSE&gt;	&lt;TICKVOL&gt;	&lt;VOL&gt;	&lt;SPREAD&gt;
/// 2026.07.01	00:00:00	1.14209	1.14218	1.14166	1.14212	17	0	20
/// </code>
/// </summary>
/// <remarks>
/// The date is <c>yyyy.MM.dd</c>, on a clock the export does not record. The prices are written with the decimals they
/// have, and a volume or a spread that is <c>null</c> is left blank. The writer writes nothing itself: it writes to the
/// caller's text, whose lines end as its <see cref="TextWriter.NewLine"/> does.
/// </remarks>
public static class MetaTraderCsvWriter
{
	/// <summary>
	/// Writes a record as a line of the shape of HistData's downloads, its time as <c>HH:mm</c>, or <c>HH:mm:ss</c> for a
	/// time with seconds.
	/// </summary>
	/// <param name="writer">The text of the export.</param>
	/// <param name="record">The record, without a real volume and without a spread, which the shape has no column for.</param>
	/// <exception cref="ArgumentException">
	/// The record has a real volume or a spread, or a time with fractions of a second, which the format does not write.
	/// </exception>
	public static void WriteRecord(TextWriter writer, MetaTraderRecord record)
	{
		if (record.RealVolume is not null || record.Spread is not null)
			throw new ArgumentException("The export has no column for the real volume and the spread.", nameof(record));

		CheckWholeSeconds(record);

		string timeFormat = record.Time.Second == 0 ? "HH:mm" : "HH:mm:ss";

		string line = string.Join(',',
			record.Time.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture),
			record.Time.ToString(timeFormat, CultureInfo.InvariantCulture),
			record.Open.ToString(CultureInfo.InvariantCulture),
			record.High.ToString(CultureInfo.InvariantCulture),
			record.Low.ToString(CultureInfo.InvariantCulture),
			record.Close.ToString(CultureInfo.InvariantCulture),
			record.TickVolume?.ToString(CultureInfo.InvariantCulture) ?? string.Empty);

		writer.WriteLine(line);
	}

	private static void CheckWholeSeconds(MetaTraderRecord record)
	{
		if (record.Time.Ticks % TimeSpan.TicksPerSecond != 0)
			throw new ArgumentException($"The time {record.Time:O} has fractions of a second, which the export does not write.", nameof(record));
	}

	/// <summary>
	/// Writes the header of an export of MetaTrader 5's shape, naming the columns of the fields given, in their order, as
	/// MetaTrader does: <c>&lt;DATE&gt;</c>, <c>&lt;TICKVOL&gt;</c>, <c>&lt;VOL&gt;</c>, <c>&lt;SPREAD&gt;</c>.
	/// </summary>
	/// <param name="writer">The text of the export.</param>
	/// <param name="fields">
	/// The fields of the columns, the date, the time and the four prices among them, each one once, such as those
	/// MetaTrader writes, in the order they are declared in.
	/// </param>
	/// <exception cref="ArgumentException">
	/// The fields lack the date, the time or one of the prices, or hold a field twice.
	/// </exception>
	public static void WriteHeader(TextWriter writer, IReadOnlyList<MetaTraderField> fields)
	{
		CheckFields(fields);

		string line = string.Join('\t', fields.Select(x => x.GetHeaderName()));
		writer.WriteLine(line);
	}

	private static void CheckFields(IReadOnlyList<MetaTraderField> fields)
	{
		string[] missingFields = MetaTraderLayout.RequiredFields
			.Where(x => !fields.Contains(x))
			.Select(x => x.GetName())
			.ToArray();

		if (missingFields.Length > 0)
			throw new ArgumentException($"The export has no column for the {string.Join(", ", missingFields)}.", nameof(fields));

		if (fields.Distinct().Count() != fields.Count)
			throw new ArgumentException("The export has a field in two columns.", nameof(fields));
	}

	/// <summary>
	/// Writes a record as a line of an export of MetaTrader 5's shape, the values of the fields given in their order, its
	/// time as <c>HH:mm:ss</c>, as MetaTrader writes it.
	/// </summary>
	/// <param name="writer">The text of the export.</param>
	/// <param name="record">
	/// The record, without a volume or a spread that the fields do not have a column for.
	/// </param>
	/// <param name="fields">The fields of the columns, as <see cref="WriteHeader"/> names them.</param>
	/// <exception cref="ArgumentException">
	/// The fields lack the date, the time or one of the prices, or hold a field twice, or the record has a volume or a
	/// spread they do not hold, or a time with fractions of a second, which the format does not write.
	/// </exception>
	public static void WriteRecord(TextWriter writer, MetaTraderRecord record, IReadOnlyList<MetaTraderField> fields)
	{
		CheckFields(fields);
		CheckOptionalFields(record, fields);
		CheckWholeSeconds(record);

		string line = string.Join('\t', fields.Select(x => FormatValue(record, x)));
		writer.WriteLine(line);
	}

	private static void CheckOptionalFields(MetaTraderRecord record, IReadOnlyList<MetaTraderField> fields)
	{
		if (record.TickVolume is not null && !fields.Contains(MetaTraderField.TickVolume))
			throw new ArgumentException("The export has no column for the tick volume.", nameof(record));

		if (record.RealVolume is not null && !fields.Contains(MetaTraderField.RealVolume))
			throw new ArgumentException("The export has no column for the real volume.", nameof(record));

		if (record.Spread is not null && !fields.Contains(MetaTraderField.Spread))
			throw new ArgumentException("The export has no column for the spread.", nameof(record));
	}

	private static string FormatValue(MetaTraderRecord record, MetaTraderField field)
	{
		return field switch
		{
			MetaTraderField.Date => record.Time.ToString("yyyy.MM.dd", CultureInfo.InvariantCulture),
			MetaTraderField.Time => record.Time.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
			MetaTraderField.Open => record.Open.ToString(CultureInfo.InvariantCulture),
			MetaTraderField.High => record.High.ToString(CultureInfo.InvariantCulture),
			MetaTraderField.Low => record.Low.ToString(CultureInfo.InvariantCulture),
			MetaTraderField.Close => record.Close.ToString(CultureInfo.InvariantCulture),
			MetaTraderField.TickVolume => record.TickVolume?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
			MetaTraderField.RealVolume => record.RealVolume?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
			MetaTraderField.Spread => record.Spread?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
			_ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
		};
	}
}