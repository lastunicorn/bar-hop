namespace DustInTheWind.BarHop.Formats.MetaTraderCsv.Tests;

/// <summary>
/// Checks the lines <see cref="MetaTraderCsvWriter"/> writes, to text, without files, and that
/// <see cref="MetaTraderCsvReader"/> reads them back.
/// </summary>
public sealed class MetaTraderCsvWriterTests
{
	/// <summary>
	/// A record as HistData's downloads hold one: a time on a whole minute, prices of six decimals, a tick volume of 0.
	/// </summary>
	private static readonly MetaTraderRecord HistDataRecord = new(new DateTime(2025, 1, 1, 17, 0, 0), 1.035030m, 1.035140m, 1.035030m, 1.035140m, 0, null, null);

	[Fact]
	public void WritesTheDateTimePricesAndTickVolumeAsALineOfSevenColumns()
	{
		string text = Write(HistDataRecord);

		Assert.Equal("2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0\n", text);
	}

	private static string Write(params MetaTraderRecord[] records)
	{
		StringWriter writer = new() { NewLine = "\n" };

		foreach (MetaTraderRecord record in records)
			MetaTraderCsvWriter.WriteRecord(writer, record);

		return writer.ToString();
	}

	[Fact]
	public void WritesTheSecondsOfATimeThatHasSome()
	{
		string text = Write(HistDataRecord with { Time = new DateTime(2025, 1, 1, 17, 0, 30) });

		Assert.Equal("2025.01.01,17:00:30,1.035030,1.035140,1.035030,1.035140,0\n", text);
	}

	[Fact]
	public void LeavesBlankATickVolumeThatIsNull()
	{
		string text = Write(HistDataRecord with { TickVolume = null });

		Assert.Equal("2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,\n", text);
	}

	[Fact]
	public void WritesLinesTheReaderReadsBack()
	{
		MetaTraderRecord nextRecord = new(new DateTime(2025, 1, 1, 17, 1, 15), 1.03514m, 1.0352m, 1.0351m, 1.03515m, 12, null, null);
		string text = Write(HistDataRecord, nextRecord);

		List<MetaTraderRecord> records = MetaTraderCsvReader.ReadRecords(new StringReader(text), "export.csv").ToList();

		Assert.Equal([HistDataRecord, nextRecord], records);
	}

	[Fact]
	public void ThrowsArgumentExceptionForARecordWithARealVolume()
	{
		Assert.Throws<ArgumentException>(() => Write(HistDataRecord with { RealVolume = 250 }));
	}

	[Fact]
	public void ThrowsArgumentExceptionForARecordWithASpread()
	{
		Assert.Throws<ArgumentException>(() => Write(HistDataRecord with { Spread = 7 }));
	}

	[Fact]
	public void ThrowsArgumentExceptionForATimeWithFractionsOfASecond()
	{
		Assert.Throws<ArgumentException>(() => Write(HistDataRecord with { Time = new DateTime(2025, 1, 1, 17, 0, 0, 500) }));
	}
}