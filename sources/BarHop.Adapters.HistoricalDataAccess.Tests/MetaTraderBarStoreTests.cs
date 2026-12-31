using System.Globalization;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="MetaTraderBarStore"/>, with real exports in a temporary directory,
/// on the clock of a broker's server, plus what is particular to MetaTrader: the shapes of its exports, their names, the
/// clock the request must name, and the spreads, counted in points.
/// </summary>
public sealed class MetaTraderBarStoreTests : BarStoreContract, IDisposable
{
	/// <summary>
	/// The timeframe of the bars saved, which the names of the files they are saved to give.
	/// </summary>
	private static readonly TimeSpan OneMinute = TimeSpan.FromMinutes(1);

	/// <summary>
	/// The header of MetaTrader 5's exports, without the line feed MetaTrader ends it with.
	/// </summary>
	private const string MetaTrader5Header = "<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>\t<SPREAD>";

	/// <summary>
	/// A line of seven values without a header, with the tick volume, as Arty's exports have, at 12:00 on the clock of
	/// the server, 10:00 UTC in winter.
	/// </summary>
	private const string SevenColumnLine = "2026.01.05,12:00,1.10000,1.10020,1.09990,1.10010,10";

	/// <summary>
	/// A line whose open is not a price.
	/// </summary>
	private const string MalformedLine = "2026.01.05,12:01,bad,1.1,1.1,1.1,10";

	/// <summary>
	/// The bar of <see cref="SevenColumnLine"/>.
	/// </summary>
	private static readonly BarDto SevenColumnBar = new(new DateTime(2026, 1, 5, 10, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 10, null, null);

	/// <summary>
	/// The size of the tick of EURUSD at most brokers, its smallest price change, which MetaTrader calls a point.
	/// </summary>
	private const decimal EurUsdTickSize = 0.00001m;

	/// <summary>
	/// The clock of the broker's server the exports are on: Eastern European time, UTC+2 in winter, UTC+3 in summer.
	/// </summary>
	private static readonly TimeZoneInfo ServerTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");

	private static readonly TimeZoneInfo NewYorkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	/// <summary>
	/// The conventions of the exports: the clock of the server, without a tick size.
	/// </summary>
	private static readonly DataConventions ServerConventions = new(ServerTimeZone);

	/// <summary>
	/// The conventions of the exports with EURUSD's tick size, which those having a column for the spread are read
	/// with.
	/// </summary>
	private static readonly DataConventions EurUsdConventions = ServerConventions with { TickSize = EurUsdTickSize };

	private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("barhop-tests-");

	protected override string MissingLocation => Path.Combine(directory.FullName, "missing");

	protected override IBarStore CreateBarStore()
	{
		return new MetaTraderBarStore();
	}

	/// <summary>
	/// Keeps the bars in an export named as MetaTrader names one-minute exports of EURUSD, with a header naming the
	/// columns of the date, the time and the prices, so that an export without bars is one, and their times on the
	/// clock of the server.
	/// </summary>
	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		return WriteExport("EURUSD_M1.csv", bars);
	}

	/// <summary>
	/// Writes an export in the temporary directory, with a header naming the columns of the date, the time and the
	/// prices, then the bars, their times on the clock of the server, and returns its path.
	/// </summary>
	private string WriteExport(string relativePath, IEnumerable<BarDto> bars)
	{
		return WriteFile(relativePath, ["<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>", .. bars.Select(FormatLine)]);
	}

	/// <summary>
	/// Writes a bar as a line of the export, with its time on the clock of the server.
	/// </summary>
	private static string FormatLine(BarDto bar)
	{
		DateTime time = TimeZoneInfo.ConvertTimeFromUtc(bar.Time, ServerTimeZone);

		return string.Create(CultureInfo.InvariantCulture, $"{time:yyyy.MM.dd}\t{time:HH:mm:ss}\t{bar.Open}\t{bar.High}\t{bar.Low}\t{bar.Close}");
	}

	/// <summary>
	/// Writes a file in the temporary directory, creating the folders of its path, and returns its path.
	/// </summary>
	private string WriteFile(string relativePath, IEnumerable<string> lines)
	{
		string path = Path.Combine(directory.FullName, relativePath);
		Directory.CreateDirectory(Path.GetDirectoryName(path)!);
		File.WriteAllLines(path, lines);

		return path;
	}

	protected override string StoredInstrument => "EURUSD";

	/// <summary>
	/// Keeps the bars in the exports of EURUSD and of GBPUSD, in one folder.
	/// </summary>
	protected override string StoreSeveralInstruments(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteExport(Path.Combine("several", "EURUSD_M1.csv"), firstBars);
		WriteExport(Path.Combine("several", "GBPUSD_M1.csv"), secondBars);

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// One minute: <see cref="Store"/> names its export <c>M1</c>.
	/// </summary>
	protected override TimeSpan? StoredTimeframe => TimeSpan.FromMinutes(1);

	/// <summary>
	/// None: an export does not record the tick of the broker, which the conventions give when they do.
	/// </summary>
	protected override decimal? StoredTickSize => null;

	/// <summary>
	/// Keeps the bars in the one-minute and the five-minute exports of EURUSD, in one folder.
	/// </summary>
	protected override string StoreSeveralTimeframes(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteExport(Path.Combine("several", "EURUSD_M1.csv"), firstBars);
		WriteExport(Path.Combine("several", "EURUSD_M5.csv"), secondBars);

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// Keeps a Dukascopy export, a CSV file of another format.
	/// </summary>
	protected override string StoreUnknownFormat()
	{
		return WriteFile("eurusd-m1-bid-2026-01-05-2026-01-06.csv", ["timestamp,open,high,low,close", "1767571200000,1.1,1.1,1.1,1.1"]);
	}

	/// <summary>
	/// Keeps an export whose second line is malformed, its first one making it an export.
	/// </summary>
	protected override string StoreMalformed()
	{
		return WriteFile("EURUSD_M1.csv", [SevenColumnLine, MalformedLine]);
	}

	/// <summary>
	/// Gives the path of an export named as MetaTrader names one-minute exports of EURUSD, in a folder that does not
	/// exist yet, which the store creates.
	/// </summary>
	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		return Path.Combine(directory.FullName, "saved", "EURUSD_M1.csv");
	}

	protected override string? SavedInstrument => "EURUSD";

	protected override string ChooseUnknownFormatSaveLocation()
	{
		return Path.Combine(directory.FullName, "EURUSD_M1.txt");
	}

	/// <summary>
	/// New York's clock, another clock than the server's, on which the exports of another broker may be written.
	/// </summary>
	protected override TimeZoneInfo SupportedClock => NewYorkTimeZone;

	/// <summary>
	/// The clock of the server, without which the store reads and saves no export.
	/// </summary>
	protected override DataConventions Conventions => ServerConventions;

	[Fact]
	public void ReadsTheTickVolumeOfAHeaderlessExportOfSevenColumns()
	{
		string location = WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([SevenColumnBar], success.Bars);
	}

	[Fact]
	public void ReadsAHeaderlessExportOfSixColumnsWithoutVolumes()
	{
		string location = WriteFile("EURUSD_2026_01.csv", ["2026.01.05,12:00,1.10000,1.10020,1.09990,1.10010"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([SevenColumnBar with { TickVolume = null }], success.Bars);
	}

	[Fact]
	public void ReadsTheVolumesAndTheSpreadOfAnExportOfMetaTrader5sShapeWithTheTickSize()
	{
		string location = WriteFile("EURUSD_M1_2026_07.csv", [MetaTrader5Header, "2026.07.01\t00:00:00\t1.14209\t1.14218\t1.14166\t1.14212\t17\t250\t20"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, EurUsdConventions);

		// Midnight in Bucharest, on summer time, is 21:00 UTC the day before, and 20 points of 0.00001 are 0.0002.
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto expectedBar = new(new DateTime(2026, 6, 30, 21, 0, 0), 1.14209m, 1.14218m, 1.14166m, 1.14212m, 17, 250, 0.0002m);
		Assert.Equal([expectedBar], success.Bars);
	}

	[Fact]
	public void ReadsTheSpreadsOfABrokerQuotingGoldInTicksOfACent()
	{
		string location = WriteFile("XAUUSD_M1_2026_07.csv", [MetaTrader5Header, "2026.07.01\t00:00:00\t2330.12\t2330.48\t2329.95\t2330.20\t17\t0\t25"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions with { TickSize = 0.01m });

		// 25 points of 0.01 are 0.25.
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto expectedBar = new(new DateTime(2026, 6, 30, 21, 0, 0), 2330.12m, 2330.48m, 2329.95m, 2330.20m, 17, 0, 0.25m);
		Assert.Equal([expectedBar], success.Bars);
		Assert.Equal(0.01m, success.TickSize);
	}

	[Fact]
	public void GivesTheTickSizeOfTheConventions()
	{
		string location = WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, EurUsdConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(EurUsdTickSize, success.TickSize);
	}

	[Fact]
	public void GivesTheTickSizeOfTheConventionsForAFolder()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("EURUSD_2026_02.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, EurUsdConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(EurUsdTickSize, success.TickSize);
	}

	[Fact]
	public void GivesNoTickSizeWithoutOneInTheConventions()
	{
		string location = WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.TickSize);
	}

	[Fact]
	public void ReadsTheEighthValueOfAHeaderlessExportOfEightColumnsAsTheSpread()
	{
		string location = WriteFile("EURUSD_2026_01.csv", ["2026.01.05;12:00;1.10000;1.10020;1.09990;1.10010;10;7"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, EurUsdConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([SevenColumnBar with { Spread = 0.00007m }], success.Bars);
	}

	[Fact]
	public void ReturnsClockRequiredWithoutAClock()
	{
		string location = WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal(BarsResult.NotRead(BarsFailure.ClockRequired), result);
	}

	[Fact]
	public void ReturnsTickSizeRequiredForAnExportWithAColumnForTheSpreadWithoutATickSize()
	{
		string location = WriteFile("EURUSD_M1_2026_07.csv", [MetaTrader5Header, "2026.07.01\t00:00:00\t1.14209\t1.14218\t1.14166\t1.14212\t17\t0\t20"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsTickSizeRequiredForAFolderHoldingAnExportWithAColumnForTheSpreadWithoutATickSize()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("EURUSD_2026_02.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10,250,7"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.TickSizeRequired), result);
	}

	[Theory]
	[InlineData("Europe/Bucharest", "2026.01.05", "12:00", "2026-01-05 10:00")] // Winter, at UTC+2.
	[InlineData("Europe/Bucharest", "2026.07.06", "12:00", "2026-07-06 09:00")] // Summer, at UTC+3.
	[InlineData("America/New_York", "2026.03.12", "10:00", "2026-03-12 14:00")]
	[InlineData("UTC", "2026.01.05", "12:00", "2026-01-05 12:00")]
	public void GivesTheTimesInUtcFromTheClockOfTheConventions(string timeZoneId, string date, string timeOfDay, string expectedTime)
	{
		string location = WriteFile("EURUSD_M1.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1"]);
		MetaTraderBarStore barStore = new();
		DataConventions conventions = new(TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto bar = Assert.Single(success.Bars);
		Assert.Equal(DateTime.ParseExact(expectedTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), bar.Time);
	}

	[Theory]
	[InlineData("2026.03.29", "03:30")] // Bucharest's clock goes from 03:00 to 04:00.
	[InlineData("2026.10.25", "03:30")] // Bucharest's clock goes back from 04:00 to 03:00.
	public void ThrowsInvalidDataExceptionForATimeTheClockSkipsOrReadsTwice(string date, string timeOfDay)
	{
		string location = WriteFile("EURUSD_M1.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Theory]
	[InlineData("EURUSD_M1_202001020000_202001312359.csv", "EURUSD", 1)] // MetaTrader's own name.
	[InlineData("EURUSD_M1_2026_07.csv", "EURUSD", 1)]
	[InlineData("EURUSD_M5.csv", "EURUSD", 5)]
	[InlineData("XAUUSD_H4_export.csv", "XAUUSD", 240)]
	[InlineData("EURUSD_D1.csv", "EURUSD", 1440)]
	[InlineData("EURUSD_W1.csv", "EURUSD", 10080)]
	public void GivesTheInstrumentAndTheTimeframeOfANameBeginningWithTheSymbolAndTheTimeframe(string fileName, string expectedInstrument,
		int expectedMinutes)
	{
		string location = WriteFile(fileName, [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal((expectedInstrument, TimeSpan.FromMinutes(expectedMinutes)), (success.Instrument, success.Timeframe));
	}

	[Theory]
	[InlineData("EURUSD_2020_01.csv")] // Arty's exports.
	[InlineData("eurusd.csv")]
	[InlineData("DAT_MT_EURUSD_M1_2020.csv")] // HistData's downloads.
	public void GivesNeitherAnInstrumentNorATimeframeForANameOfAnotherShape(string fileName)
	{
		string location = WriteFile(fileName, [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal((null, null), (success.Instrument, success.Timeframe));
	}

	[Fact]
	public void GivesNoTimeframeForAMonthlyTimeframeWhoseLengthVaries()
	{
		string location = WriteFile("EURUSD_MN1.csv", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(("EURUSD", null), (success.Instrument, success.Timeframe));
	}

	[Fact]
	public void ReturnsUnknownFormatForAFileWithoutTheExtensionOfAnExport()
	{
		string location = WriteFile("EURUSD_M1.txt", [SevenColumnLine]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsUnknownFormatForAnEmptyFile()
	{
		string location = WriteFile("EURUSD_M1.csv", []);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void GivesTheBarsOfEveryExportUnderAFolderByTheirNames()
	{
		WriteFile(Path.Combine("a", "EURUSD_2026_02.csv"), ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		WriteFile(Path.Combine("b", "EURUSD_2026_01.csv"), [SevenColumnLine]);
		WriteFile("EURUSD_2025_12.csv", ["2025.12.01,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		DateTime[] expectedTimes = [new(2025, 12, 1, 10, 0, 0), SevenColumnBar.Time, new(2026, 2, 2, 10, 0, 0)];
		Assert.Equal(expectedTimes, success.Bars.Select(x => x.Time));
	}

	[Fact]
	public void IgnoresTheFilesOfAFolderThatAreNotExports()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("eurusd-m1-bid-2026-01-05-2026-01-06.csv", ["timestamp,open,high,low,close", "1767571200000,1.1,1.1,1.1,1.1"]);
		WriteFile("EURUSD_M5.report.txt", ["CLEAN M5 DATA QUALITY REPORT"]);
		WriteFile("empty.csv", []);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([SevenColumnBar], success.Bars);
	}

	[Fact]
	public void ReturnsUnknownFormatForAFolderWithoutExports()
	{
		WriteFile("eurusd-m1-bid-2026-01-05-2026-01-06.csv", ["timestamp,open,high,low,close", "1767571200000,1.1,1.1,1.1,1.1"]);
		WriteFile("EURUSD_M5.report.txt", ["CLEAN M5 DATA QUALITY REPORT"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void GivesTheInstrumentAndTheTimeframeEveryExportOfAFolderNames()
	{
		WriteFile("EURUSD_M1_202601010000_202601312359.csv", [SevenColumnLine]);
		WriteFile("EURUSD_M1_202602010000_202602282359.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(("EURUSD", OneMinute), (success.Instrument, success.Timeframe));
	}

	[Fact]
	public void GivesTheInstrumentAndTheTimeframeTheExportsOfAFolderNamingThemNameBesideExportsNamingNeither()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("EURUSD_M5.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(("EURUSD", TimeSpan.FromMinutes(5)), (success.Instrument, success.Timeframe));
	}

	[Fact]
	public void GivesNeitherAnInstrumentNorATimeframeForAFolderWhoseExportsNameNeither()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("EURUSD_2026_02.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal((null, null), (success.Instrument, success.Timeframe));
	}

	[Fact]
	public void ReturnsSeveralTimeframesForAFolderWhoseExportsNameSeveralBesideExportsNamingNone()
	{
		WriteFile("EURUSD_2026_01.csv", [SevenColumnLine]);
		WriteFile("EURUSD_M1.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		WriteFile("EURUSD_M5.csv", ["2026.02.02,12:00,1.1,1.1,1.1,1.1,10"]);
		MetaTraderBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, ServerConventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.SeveralTimeframes), result);
	}

	[Fact]
	public void SavesTheBarsAsMetaTrader5WritesItsExportsOnTheClockOfTheServer()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		BarDto bar = SevenColumnBar with { TickVolume = 42, RealVolume = 1500, Spread = 0.0002m };
		MetaTraderBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [bar], EurUsdConventions);

		Assert.Equal($"{MetaTrader5Header}\r\n2026.01.05\t12:00:00\t1.10000\t1.10020\t1.09990\t1.10010\t42\t1500\t20\r\n", File.ReadAllText(location));
	}

	[Fact]
	public void SavesNoColumnForTheSpreadWithoutATickSize()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		MetaTraderBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [SevenColumnBar], ServerConventions);

		string[] expectedLines = ["<DATE>\t<TIME>\t<OPEN>\t<HIGH>\t<LOW>\t<CLOSE>\t<TICKVOL>\t<VOL>", "2026.01.05\t12:00:00\t1.10000\t1.10020\t1.09990\t1.10010\t10\t"];
		Assert.Equal(expectedLines, File.ReadAllLines(location));
	}

	[Theory]
	[InlineData("0.00002", 2)]
	[InlineData("0.000025", 3)] // Half a point is rounded away from zero.
	[InlineData("0.0001575", 16)]
	public void SavesTheSpreadsInWholePointsOfTheTickSize(string spread, long expectedPoints)
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		BarDto bar = SevenColumnBar with { Spread = decimal.Parse(spread, CultureInfo.InvariantCulture) };
		MetaTraderBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [bar], EurUsdConventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, EurUsdConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([expectedPoints * EurUsdTickSize], success.Bars.Select(x => x.Spread));
	}

	[Fact]
	public void GivesBackTheVolumesItSaved()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		BarDto bar = SevenColumnBar with { TickVolume = 42, RealVolume = 1500 };
		MetaTraderBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [bar], ServerConventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, ServerConventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([bar], success.Bars);
	}

	[Fact]
	public void ReturnsTickSizeRequiredAndSavesNothingForABarWithASpreadWithoutATickSize()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [SevenColumnBar, SevenColumnBar with { Spread = 0.0002m }], ServerConventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TickSizeRequired), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsClockRequiredAndSavesNothingWithoutAClock()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [SevenColumnBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.ClockRequired), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsAmbiguousTimeAndSavesNothingForAnInstantWhoseTimeTheClockReadsTwice()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		BarDto bar = SevenColumnBar with { Time = new DateTime(2026, 10, 25, 0, 30, 0) }; // 03:30 in Bucharest, read again an hour later.
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [bar], ServerConventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AmbiguousTime), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsUnknownFormatForAPathWithoutTheExtensionOfAnExport()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.txt");
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [SevenColumnBar], ServerConventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void SavesBarsOfAnyTimeframeAtANameNamingNone()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_2026_01.csv");
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, TimeSpan.FromMinutes(5), [SevenColumnBar], ServerConventions);

		Assert.Equal(SaveBarsResult.Success(1), result);
	}

	[Fact]
	public void ReturnsTimeframeMismatchAndSavesNothingForBarsOfAKnownTimeframeAtANameWithoutAFixedLength()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_MN1.csv");
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [SevenColumnBar], ServerConventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsAlreadyExistsForAFolderNamedAsTheExport()
	{
		string location = Path.Combine(directory.FullName, "EURUSD_M1.csv");
		Directory.CreateDirectory(location);
		MetaTraderBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [SevenColumnBar], ServerConventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), result);
	}

	/// <summary>
	/// Deletes the temporary directory and the exports in it.
	/// </summary>
	public void Dispose()
	{
		directory.Delete(true);
	}
}