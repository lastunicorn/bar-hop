namespace DustInTheWind.BarHop.Formats.MetaTraderCsv.Tests;

/// <summary>
/// Checks how <see cref="MetaTraderCsvReader"/> reads the shapes of MetaTrader's exports, from text, without files.
/// </summary>
public sealed class MetaTraderCsvReaderTests
{
	/// <summary>
	/// The name the exports are read under, which the messages give.
	/// </summary>
	private const string SourceName = "export.csv";

	/// <summary>
	/// A line of an export of seven columns without a header, as HistData's downloads have.
	/// </summary>
	private const string SevenColumnLine = "2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0";

	/// <summary>
	/// The record of <see cref="SevenColumnLine"/>.
	/// </summary>
	private static readonly MetaTraderRecord SevenColumnRecord = new(new DateTime(2025, 1, 1, 17, 0, 0), 1.035030m, 1.035140m, 1.035030m, 1.035140m, 0, null, null);

	[Fact]
	public void ReadsTheDateTimePricesAndTickVolumeOfAHeaderlessExportOfSevenColumns()
	{
		List<MetaTraderRecord> records = Read($"{SevenColumnLine}\n2025.01.01,17:02,1.035140,1.035150,1.035100,1.035120,12\n");

		MetaTraderRecord[] expectedRecords =
		[
			SevenColumnRecord,
			new(new DateTime(2025, 1, 1, 17, 2, 0), 1.035140m, 1.035150m, 1.035100m, 1.035120m, 12, null, null)
		];
		Assert.Equal(expectedRecords, records);
	}

	private static List<MetaTraderRecord> Read(string text, MetaTraderField? eighthHeaderlessField = null)
	{
		return MetaTraderCsvReader.ReadRecords(new StringReader(text), SourceName, eighthHeaderlessField).ToList();
	}

	[Fact]
	public void ReadsAHeaderlessExportOfSixColumnsWithoutVolumes()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100");

		Assert.Equal([new MetaTraderRecord(new DateTime(2020, 1, 2, 0, 0, 0), 1.12112m, 1.12115m, 1.12098m, 1.12100m, null, null, null)], records);
	}

	[Fact]
	public void ReadsAHeaderlessExportOfNineColumnsWithTheVolumesAndTheSpread()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,250,7");

		Assert.Equal([new MetaTraderRecord(new DateTime(2020, 1, 2, 0, 0, 0), 1.12112m, 1.12115m, 1.12098m, 1.12100m, 10, 250, 7)], records);
	}

	[Fact]
	public void IgnoresTheColumnsAfterTheNinthOfAHeaderlessExport()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,250,7,extra");

		Assert.Equal([new MetaTraderRecord(new DateTime(2020, 1, 2, 0, 0, 0), 1.12112m, 1.12115m, 1.12098m, 1.12100m, 10, 250, 7)], records);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForAHeaderlessExportOfEightColumnsWhoseEighthIsNotSaid()
	{
		Assert.Throws<InvalidDataException>(() => Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,7"));
	}

	[Fact]
	public void ReadsTheEighthColumnOfAHeaderlessExportAsTheRealVolumeWhenSaid()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,250", MetaTraderField.RealVolume);

		Assert.Equal([new MetaTraderRecord(new DateTime(2020, 1, 2, 0, 0, 0), 1.12112m, 1.12115m, 1.12098m, 1.12100m, 10, 250, null)], records);
	}

	[Fact]
	public void ReadsTheEighthColumnOfAHeaderlessExportAsTheSpreadWhenSaid()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,7", MetaTraderField.Spread);

		Assert.Equal([new MetaTraderRecord(new DateTime(2020, 1, 2, 0, 0, 0), 1.12112m, 1.12115m, 1.12098m, 1.12100m, 10, null, 7)], records);
	}

	[Fact]
	public void ThrowsArgumentExceptionForAnEighthColumnOtherThanTheRealVolumeOrTheSpread()
	{
		Assert.Throws<ArgumentException>(() => MetaTraderCsvReader.ReadRecords(new StringReader(SevenColumnLine), SourceName, MetaTraderField.TickVolume));
	}

	[Fact]
	public void ReadsTheColumnsOfAnExportWithAHeaderByTheirNames()
	{
		List<MetaTraderRecord> records = Read("<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>\t<SPREAD>\n"
			+ "2026.07.01\t00:00:00\t1.14209\t1.14218\t1.14166\t1.14212\t17\t0\t20\n");

		Assert.Equal([new MetaTraderRecord(new DateTime(2026, 7, 1, 0, 0, 0), 1.14209m, 1.14218m, 1.14166m, 1.14212m, 17, 0, 20)], records);
	}

	[Fact]
	public void ReadsAHeaderOfPlainNamesAndAliasesInAnyOrderAndCase()
	{
		List<MetaTraderRecord> records = Read("Date;Time;C;O;H;L;Spread;Tick Volume\n2026.07.01;00:00;1.14212;1.14209;1.14218;1.14166;20;17\n");

		Assert.Equal([new MetaTraderRecord(new DateTime(2026, 7, 1, 0, 0, 0), 1.14209m, 1.14218m, 1.14166m, 1.14212m, 17, null, 20)], records);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForAHeaderNamingNoColumnForAPrice()
	{
		Assert.Throws<InvalidDataException>(() => Read("<DATE>,<TIME>,<OPEN>,<HIGH>,<LOW>\n2026.07.01,00:00,1.1,1.2,1.0\n"));
	}

	[Theory]
	[InlineData(",")]
	[InlineData("\t")]
	[InlineData(";")]
	public void ReadsTheValuesSeparatedByACommaATabOrASemicolon(string delimiter)
	{
		List<MetaTraderRecord> records = Read(SevenColumnLine.Replace(",", delimiter));

		Assert.Equal([SevenColumnRecord], records);
	}

	[Fact]
	public void ReadsTimesWithOrWithoutSeconds()
	{
		List<MetaTraderRecord> records = Read("2025.01.01,17:00,1.1,1.1,1.1,1.1\n2025.01.01,17:01:30,1.1,1.1,1.1,1.1\n");

		Assert.Equal([new DateTime(2025, 1, 1, 17, 0, 0), new DateTime(2025, 1, 1, 17, 1, 30)], records.Select(x => x.Time));
	}

	[Fact]
	public void GivesNoVolumeOrSpreadThatALineLeavesBlankOrEndsBefore()
	{
		List<MetaTraderRecord> records = Read("2020.01.02,00:00,1.1,1.1,1.1,1.1,,250,\n2020.01.02,00:01,1.1,1.1,1.1,1.1,10\n2020.01.02,00:02,1.1,1.1,1.1,1.1,10,250,7\n");

		(long?, long?, long?)[] expectedCounts = [(null, 250, null), (10, null, null), (10, 250, 7)];
		Assert.Equal(expectedCounts, records.Select(x => (x.TickVolume, x.RealVolume, x.Spread)));
	}

	[Fact]
	public void TruncatesAVolumeWrittenWithDecimals()
	{
		List<MetaTraderRecord> records = Read("2025.01.01,17:00,1.1,1.1,1.1,1.1,10.0\n2025.01.01,17:01,1.1,1.1,1.1,1.1,10.7\n");

		Assert.Equal([10L, 10L], records.Select(x => x.TickVolume));
	}

	[Fact]
	public void SkipsTheBlankLines()
	{
		List<MetaTraderRecord> records = Read($"\n{SevenColumnLine}\n\n   \n,,,,,,\n{SevenColumnLine}\n");

		Assert.Equal([SevenColumnRecord, SevenColumnRecord], records);
	}

	[Theory]
	[InlineData("")]
	[InlineData("\n\n")]
	public void GivesNoRecordsForAnExportWithoutLines(string text)
	{
		List<MetaTraderRecord> records = Read(text);

		Assert.Empty(records);
	}

	[Fact]
	public void GivesTheRecordsInTheOrderOfTheLinesWithTheirDuplicates()
	{
		List<MetaTraderRecord> records = Read("2025.01.01,17:02,1.1,1.1,1.1,1.1\n2025.01.01,17:00,1.1,1.1,1.1,1.1\n2025.01.01,17:00,1.1,1.1,1.1,1.1\n");

		DateTime[] expectedTimes = [new(2025, 1, 1, 17, 2, 0), new(2025, 1, 1, 17, 0, 0), new(2025, 1, 1, 17, 0, 0)];
		Assert.Equal(expectedTimes, records.Select(x => x.Time));
	}

	[Fact]
	public void ThrowsInvalidDataExceptionNamingTheLineOfAPriceThatIsNotANumber()
	{
		InvalidDataException exception = Assert.Throws<InvalidDataException>(() => Read($"{SevenColumnLine}\n2025.01.01,17:01,bad,1.1,1.1,1.1,0\n"));

		Assert.StartsWith($"{SourceName}, line 2:", exception.Message);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForADateInAnotherFormat()
	{
		Assert.Throws<InvalidDataException>(() => Read("2025-01-01,17:00,1.1,1.1,1.1,1.1,0"));
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForALineEndingBeforeItsPrices()
	{
		Assert.Throws<InvalidDataException>(() => Read($"{SevenColumnLine}\n2025.01.01,17:01,1.1,1.1\n"));
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForAHeaderlessExportOfFewerThanSixColumns()
	{
		Assert.Throws<InvalidDataException>(() => Read("2025.01.01,17:00,1.1,1.1,1.1"));
	}

	[Fact]
	public void ThrowsInvalidDataExceptionForAVolumeThatIsNotANumber()
	{
		Assert.Throws<InvalidDataException>(() => Read("2025.01.01,17:00,1.1,1.1,1.1,1.1,many"));
	}

	[Fact]
	public void GivesTheRecordsBeforeAMalformedLine()
	{
		IEnumerable<MetaTraderRecord> records = MetaTraderCsvReader.ReadRecords(new StringReader($"{SevenColumnLine}\n2025.01.01,17:01,bad,1.1,1.1,1.1,0\n"), SourceName);

		using IEnumerator<MetaTraderRecord> enumerator = records.GetEnumerator();
		Assert.True(enumerator.MoveNext());
		Assert.Equal(SevenColumnRecord, enumerator.Current);
		Assert.Throws<InvalidDataException>(() => enumerator.MoveNext());
	}
}