namespace DustInTheWind.BarHop.Formats.MetaTraderCsv.Tests;

/// <summary>
/// Checks how <see cref="MetaTraderCsvReader.ReadFields"/> tells an export from another file, by its first line that is
/// not blank, and which fields it finds there, from text, without files.
/// </summary>
public sealed class MetaTraderCsvReaderFieldsTests
{
	/// <summary>
	/// The fields every export has.
	/// </summary>
	private static readonly MetaTraderField[] RequiredFields =
	[
		MetaTraderField.Date,
		MetaTraderField.Time,
		MetaTraderField.Open,
		MetaTraderField.High,
		MetaTraderField.Low,
		MetaTraderField.Close
	];

	[Fact]
	public void GivesTheFieldsOfAHeaderlessExportOfSixColumns()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100");

		Assert.Equal(RequiredFields, fields);
	}

	private static IReadOnlyList<MetaTraderField>? ReadFields(string text, MetaTraderField? eighthHeaderlessField = null)
	{
		return MetaTraderCsvReader.ReadFields(new StringReader(text), eighthHeaderlessField);
	}

	[Fact]
	public void GivesTheFieldsOfAHeaderlessExportOfSevenColumnsWithTheTickVolume()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("2020.01.02,00:00,1.12112,1.12112,1.12098,1.12098,10");

		Assert.Equal([.. RequiredFields, MetaTraderField.TickVolume], fields);
	}

	[Fact]
	public void GivesTheFieldsOfAHeaderlessExportOfNineColumnsWithTheVolumesAndTheSpread()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,250,7");

		Assert.Equal([.. RequiredFields, MetaTraderField.TickVolume, MetaTraderField.RealVolume, MetaTraderField.Spread], fields);
	}

	[Fact]
	public void GivesTheEighthFieldSaidOfAHeaderlessExportOfEightColumns()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,7", MetaTraderField.Spread);

		Assert.Equal([.. RequiredFields, MetaTraderField.TickVolume, MetaTraderField.Spread], fields);
	}

	[Fact]
	public void GivesNoFieldsForAHeaderlessExportOfEightColumnsWhoseEighthIsNotSaid()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100,10,7");

		Assert.Null(fields);
	}

	[Fact]
	public void GivesTheFieldsTheHeaderOfMetaTrader5sExportsNames()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>\t<SPREAD>\n");

		Assert.Equal([.. RequiredFields, MetaTraderField.TickVolume, MetaTraderField.RealVolume, MetaTraderField.Spread], fields);
	}

	[Fact]
	public void GivesTheFieldsAHeaderOfPlainNamesNamesInTheOrderTheyAreDeclaredIn()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("date,time,tick_volume,open,high,low,close,notes\n");

		Assert.Equal([.. RequiredFields, MetaTraderField.TickVolume], fields);
	}

	[Theory]
	[InlineData("timestamp,open,high,low,close")] // Dukascopy's exports.
	[InlineData("timestamp,open,high,low,close,volume")] // Dukascopy's exports, downloaded with volumes.
	[InlineData("<DATE>,<TIME>,<OPEN>,<HIGH>,<LOW>")] // A header naming no column for the close.
	[InlineData("2025.01.01,17:00,1.1,1.1,1.1")] // A line of fewer than six columns.
	[InlineData("2025-01-01,17:00,1.1,1.1,1.1,1.1,0")] // A date in another format.
	[InlineData("2025.01.01,17:00,bad,1.1,1.1,1.1,0")] // A price that is not a number.
	[InlineData("2025.01.01,17:00,1.1,1.1,1.1,1.1,many")] // A volume that is not a number.
	public void GivesNoFieldsForAFileWhoseFirstLineIsNeitherAHeaderNorTheLineOfABar(string firstLine)
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields($"{firstLine}\n1739318400000,1.03508,1.03509,1.03494,1.03496\n");

		Assert.Null(fields);
	}

	[Theory]
	[InlineData("")]
	[InlineData("\n   \n,,,\n")]
	public void GivesNoFieldsForAFileWithoutALineThatIsNotBlank(string text)
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields(text);

		Assert.Null(fields);
	}

	[Fact]
	public void SkipsTheBlankLinesBeforeTheFirstLine()
	{
		IReadOnlyList<MetaTraderField>? fields = ReadFields("\n  \n2020.01.02,00:00,1.12112,1.12115,1.12098,1.12100\n");

		Assert.Equal(RequiredFields, fields);
	}

	[Fact]
	public void ReadsOnlyTheFirstLineThatIsNotBlank()
	{
		StringReader reader = new("2020.01.02,00:00,1.1,1.1,1.1,1.1\n2020.01.02,00:01,bad,1.1,1.1,1.1\n");

		IReadOnlyList<MetaTraderField>? fields = MetaTraderCsvReader.ReadFields(reader);

		Assert.Equal(RequiredFields, fields);
		Assert.Equal("2020.01.02,00:01,bad,1.1,1.1,1.1", reader.ReadLine());
	}

	[Fact]
	public void ThrowsArgumentExceptionForAnEighthColumnOtherThanTheRealVolumeOrTheSpread()
	{
		Assert.Throws<ArgumentException>(() => ReadFields("2020.01.02,00:00,1.1,1.1,1.1,1.1", MetaTraderField.TickVolume));
	}
}