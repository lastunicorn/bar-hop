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

	/// <summary>
	/// The fields of MetaTrader 5's exports, in the order MetaTrader writes them.
	/// </summary>
	private static readonly MetaTraderField[] AllFields =
	[
		MetaTraderField.Date,
		MetaTraderField.Time,
		MetaTraderField.Open,
		MetaTraderField.High,
		MetaTraderField.Low,
		MetaTraderField.Close,
		MetaTraderField.TickVolume,
		MetaTraderField.RealVolume,
		MetaTraderField.Spread
	];

	/// <summary>
	/// A record as MetaTrader 5's exports hold one: prices of five decimals, both volumes and the spread.
	/// </summary>
	private static readonly MetaTraderRecord MetaTrader5Record = new(new DateTime(2026, 7, 1, 0, 0, 0), 1.14209m, 1.14218m, 1.14166m, 1.14212m, 17, 0, 20);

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

	[Fact]
	public void WritesTheHeaderOfMetaTrader5sExportsNamingTheColumnsOfTheFieldsGiven()
	{
		string text = WriteExport(AllFields);

		Assert.Equal("<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>\t<SPREAD>\n", text);
	}

	private static string WriteExport(IReadOnlyList<MetaTraderField> fields, params MetaTraderRecord[] records)
	{
		StringWriter writer = new() { NewLine = "\n" };
		MetaTraderCsvWriter.WriteHeader(writer, fields);

		foreach (MetaTraderRecord record in records)
			MetaTraderCsvWriter.WriteRecord(writer, record, fields);

		return writer.ToString();
	}

	[Fact]
	public void WritesTheValuesOfTheFieldsGivenSeparatedByTabsWithTheSecondsOfTheTime()
	{
		string text = WriteExport(AllFields, MetaTrader5Record);

		Assert.Equal("<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>\t<SPREAD>\n"
			+ "2026.07.01\t00:00:00\t1.14209\t1.14218\t1.14166\t1.14212\t17\t0\t20\n", text);
	}

	[Fact]
	public void WritesOnlyTheColumnsOfTheFieldsGivenInTheirOrder()
	{
		MetaTraderField[] fields = [MetaTraderField.Date, MetaTraderField.Time, MetaTraderField.Close, MetaTraderField.Open, MetaTraderField.High, MetaTraderField.Low];

		string text = WriteExport(fields, MetaTrader5Record with { TickVolume = null, RealVolume = null, Spread = null });

		Assert.Equal("<DATE>\t<TIME>\t<CLOSE>\t<OPEN>\t<HIGH>\t<LOW>\n2026.07.01\t00:00:00\t1.14212\t1.14209\t1.14218\t1.14166\n", text);
	}

	[Fact]
	public void LeavesBlankTheVolumesAndTheSpreadThatAreNull()
	{
		string text = WriteExport(AllFields, MetaTrader5Record with { TickVolume = null, RealVolume = null, Spread = null });

		Assert.EndsWith("\n2026.07.01\t00:00:00\t1.14209\t1.14218\t1.14166\t1.14212\t\t\t\n", text);
	}

	[Fact]
	public void WritesAnExportTheReaderReadsBack()
	{
		MetaTraderRecord recordWithoutVolumes = new(new DateTime(2026, 7, 1, 0, 1, 30), 1.14197m, 1.14201m, 1.14147m, 1.1417m, null, null, 0);
		string text = WriteExport(AllFields, MetaTrader5Record, recordWithoutVolumes);

		List<MetaTraderRecord> records = MetaTraderCsvReader.ReadRecords(new StringReader(text), "export.csv").ToList();

		Assert.Equal([MetaTrader5Record, recordWithoutVolumes], records);
	}

	[Theory]
	[InlineData(MetaTraderField.TickVolume)]
	[InlineData(MetaTraderField.RealVolume)]
	[InlineData(MetaTraderField.Spread)]
	public void ThrowsArgumentExceptionForARecordWithAValueOfAFieldNotGiven(MetaTraderField field)
	{
		MetaTraderField[] fields = AllFields
			.Where(x => x != field)
			.ToArray();

		Assert.Throws<ArgumentException>(() => WriteExport(fields, MetaTrader5Record));
	}

	[Fact]
	public void ThrowsArgumentExceptionForFieldsWithoutAPrice()
	{
		MetaTraderField[] fields = [MetaTraderField.Date, MetaTraderField.Time, MetaTraderField.Open, MetaTraderField.High, MetaTraderField.Low];

		Assert.Throws<ArgumentException>(() => WriteExport(fields));
	}

	[Fact]
	public void ThrowsArgumentExceptionForFieldsHoldingAFieldTwice()
	{
		Assert.Throws<ArgumentException>(() => WriteExport([.. AllFields, MetaTraderField.Close]));
	}

	[Fact]
	public void ThrowsArgumentExceptionForARecordOfAnExportWithATimeWithFractionsOfASecond()
	{
		Assert.Throws<ArgumentException>(() => WriteExport(AllFields, MetaTrader5Record with { Time = new DateTime(2026, 7, 1, 0, 0, 0, 500) }));
	}
}