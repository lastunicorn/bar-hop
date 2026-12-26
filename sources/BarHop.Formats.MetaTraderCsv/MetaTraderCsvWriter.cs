using System.Globalization;

namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// Writes bars in the shape of the MetaTrader exports that HistData's MetaTrader downloads have: one bar per line,
/// without a header, its values separated by commas: its date, its time, its four prices and its tick volume, as in
/// <c>2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0</c>. <see cref="MetaTraderCsvReader"/> reads them back.
/// </summary>
/// <remarks>
/// The date is <c>yyyy.MM.dd</c>, and the time <c>HH:mm</c>, or <c>HH:mm:ss</c> for a time with seconds, as the record
/// gives it, on a clock the export does not record. The prices are written with the decimals they have, and a tick
/// volume that is <c>null</c> is left blank. The writer writes nothing itself: it writes to the caller's text.
/// </remarks>
public static class MetaTraderCsvWriter
{
	/// <summary>
	/// Writes a record as a line of an export.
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

		if (record.Time.Ticks % TimeSpan.TicksPerSecond != 0)
			throw new ArgumentException($"The time {record.Time:O} has fractions of a second, which the export does not write.", nameof(record));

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
}