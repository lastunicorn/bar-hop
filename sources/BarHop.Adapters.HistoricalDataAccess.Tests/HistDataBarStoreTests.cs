using System.Globalization;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="HistDataBarStore"/>, with real downloads in a temporary directory,
/// plus what is particular to HistData: the names of its downloads, and its clock, from which the times of the bars are
/// taken to UTC.
/// </summary>
public sealed class HistDataBarStoreTests : BarStoreContract, IDisposable
{
	/// <summary>
	/// The timeframe of the bars saved, which the names of the files they are saved to give.
	/// </summary>
	private static readonly TimeSpan OneMinute = TimeSpan.FromMinutes(1);

	/// <summary>
	/// The name HistData gives the download of January 2026.
	/// </summary>
	private const string JanuaryDownloadName = "DAT_MT_EURUSD_M1_202601.csv";

	/// <summary>
	/// The name HistData gives the download of February 2026.
	/// </summary>
	private const string FebruaryDownloadName = "DAT_MT_EURUSD_M1_202602.csv";

	/// <summary>
	/// A line of the download of January 2026, at 10:00 on HistData's clock, which is UTC-5 in winter.
	/// </summary>
	private const string JanuaryLine = "2026.01.05,10:00,1.10000,1.10020,1.09990,1.10010,0";

	/// <summary>
	/// A line of the download of February 2026, at 10:00 on HistData's clock.
	/// </summary>
	private const string FebruaryLine = "2026.02.02,10:00,1.10010,1.10035,1.10005,1.10030,0";

	/// <summary>
	/// A line whose open is not a price.
	/// </summary>
	private const string MalformedLine = "2026.01.05,10:00,bad,1.1,1.1,1.1,0";

	/// <summary>
	/// The bar of <see cref="JanuaryLine"/>, at 15:00 UTC.
	/// </summary>
	private static readonly BarDto JanuaryBar = new(new DateTime(2026, 1, 5, 15, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	/// <summary>
	/// The bar of <see cref="FebruaryLine"/>, at 15:00 UTC.
	/// </summary>
	private static readonly BarDto FebruaryBar = new(new DateTime(2026, 2, 2, 15, 0, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	/// <summary>
	/// The start of February 2026 on HistData's clock, in UTC: midnight there is 05:00 UTC in winter.
	/// </summary>
	private static readonly DateTime FebruaryStart = new(2026, 2, 1, 5, 0, 0);

	private static readonly TimeZoneInfo NewYorkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	private static readonly TimeZoneInfo LondonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("barhop-tests-");

	protected override string MissingLocation => Path.Combine(directory.FullName, "missing");

	protected override IBarStore CreateBarStore()
	{
		return new HistDataBarStore();
	}

	/// <summary>
	/// Keeps the bars in the download of their year, with their times on HistData's clock. The download is named after
	/// the year of the bars, since the store skips a download whose period is outside the interval asked for.
	/// </summary>
	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		return WriteFile(NameDownload("EURUSD", "M1", bars), bars.Select(FormatLine));
	}

	/// <summary>
	/// The name HistData gives the download of an instrument in a timeframe of the year of the bars, on its clock, or of
	/// 2026 for none.
	/// </summary>
	private static string NameDownload(string instrument, string timeframe, IReadOnlyList<BarDto> bars)
	{
		int year = bars.Count == 0
			? 2026
			: ToHistDataClock(bars[0].Time).Year;

		return string.Create(CultureInfo.InvariantCulture, $"DAT_MT_{instrument}_{timeframe}_{year}.csv");
	}

	/// <summary>
	/// Takes a time from UTC to HistData's clock: New York's until 2019, and London's minus 5 hours from then on.
	/// </summary>
	private static DateTime ToHistDataClock(DateTime utcTime)
	{
		DateTime newYorkTime = TimeZoneInfo.ConvertTimeFromUtc(utcTime, NewYorkTimeZone);

		return newYorkTime < new DateTime(2019, 1, 1, 0, 0, 0)
			? newYorkTime
			: TimeZoneInfo.ConvertTimeFromUtc(utcTime, LondonTimeZone) - TimeSpan.FromHours(5);
	}

	/// <summary>
	/// Writes a bar as a line of a download, with its time on HistData's clock, and the volume HistData leaves at 0.
	/// </summary>
	private static string FormatLine(BarDto bar)
	{
		DateTime time = ToHistDataClock(bar.Time);

		return string.Create(CultureInfo.InvariantCulture, $"{time:yyyy.MM.dd},{time:HH:mm},{bar.Open},{bar.High},{bar.Low},{bar.Close},0");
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
	/// Keeps the bars in the downloads of EURUSD and of GBPUSD, in one folder, each one named after the year of its bars.
	/// </summary>
	protected override string StoreSeveralInstruments(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteFile(Path.Combine("several", NameDownload("EURUSD", "M1", firstBars)), firstBars.Select(FormatLine));
		WriteFile(Path.Combine("several", NameDownload("GBPUSD", "M1", secondBars)), secondBars.Select(FormatLine));

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// One minute: <see cref="Store"/> names its download <c>M1</c>.
	/// </summary>
	protected override TimeSpan? StoredTimeframe => TimeSpan.FromMinutes(1);

	/// <summary>
	/// HistData's tick of EURUSD, the instrument <see cref="Store"/> names its download after.
	/// </summary>
	protected override decimal? StoredTickSize => 0.00001m;

	/// <summary>
	/// Keeps the bars in the one-minute and the five-minute downloads of EURUSD, in one folder, each one named after the
	/// year of its bars.
	/// </summary>
	protected override string StoreSeveralTimeframes(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteFile(Path.Combine("several", NameDownload("EURUSD", "M1", firstBars)), firstBars.Select(FormatLine));
		WriteFile(Path.Combine("several", NameDownload("EURUSD", "M5", secondBars)), secondBars.Select(FormatLine));

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// Keeps the report of the gaps HistData gives beside a download, which is not one.
	/// </summary>
	protected override string StoreUnknownFormat()
	{
		return WriteFile("DAT_MT_EURUSD_M1_202601.txt", ["HistData.com (c) 2012", "File: DAT_MT_EURUSD_M1_202601.csv Status Report"]);
	}

	protected override string StoreMalformed()
	{
		return WriteFile(JanuaryDownloadName, [MalformedLine]);
	}

	/// <summary>
	/// Gives the path of the download of the year of the bars, in a folder that does not exist yet, which the store
	/// creates.
	/// </summary>
	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		return Path.Combine(directory.FullName, "saved", NameDownload("EURUSD", "M1", bars));
	}

	protected override string SavedInstrument => "EURUSD";

	protected override string ChooseUnknownFormatSaveLocation()
	{
		return Path.Combine(directory.FullName, "eurusd.csv");
	}

	/// <summary>
	/// New York's clock, which HistData's matches until 2019 only, and on which a broker's exports in HistData's format
	/// may be written.
	/// </summary>
	protected override TimeZoneInfo SupportedClock => NewYorkTimeZone;

	[Theory]
	[InlineData("2018.01.15", "10:00", "2018-01-15 15:00")] // Winter.
	[InlineData("2018.03.12", "10:00", "2018-03-12 14:00")] // New York on summer time, London not yet: New York's clock.
	[InlineData("2019.03.18", "10:00", "2019-03-18 15:00")] // The same weeks from 2019: London's clock, minus 5 hours.
	[InlineData("2019.07.15", "10:00", "2019-07-15 14:00")] // Summer.
	[InlineData("2026.10.26", "10:00", "2026-10-26 15:00")] // London back on winter time, New York not yet.
	public void GivesTheTimesInUtcFromNewYorksClockBefore2019AndLondonsMinusFiveHoursFromThen(string date, string timeOfDay, string expectedTime)
	{
		string location = WriteFile($"DAT_MT_EURUSD_M1_{date[..4]}.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto bar = Assert.Single(success.Bars);
		Assert.Equal(DateTime.ParseExact(expectedTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), bar.Time);
	}

	[Theory]
	[InlineData("2018.03.11", "02:30")] // New York's clock goes from 02:00 to 03:00.
	[InlineData("2019.03.30", "20:30")] // London's goes from 01:00 to 02:00, 20:00 to 21:00 on HistData's.
	public void ThrowsInvalidDataExceptionForATimeTheClockSkips(string date, string timeOfDay)
	{
		string location = WriteFile($"DAT_MT_EURUSD_M1_{date[..4]}.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Theory]
	[InlineData("2018.11.04", "01:30")] // New York's clock goes back from 02:00 to 01:00.
	[InlineData("2019.10.26", "20:30")] // London's goes back from 02:00 to 01:00, 21:00 to 20:00 on HistData's.
	public void ThrowsInvalidDataExceptionForATimeTheClockReadsTwice(string date, string timeOfDay)
	{
		string location = WriteFile($"DAT_MT_EURUSD_M1_{date[..4]}.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Theory]
	[InlineData("America/New_York", "2026.03.12", "10:00", "2026-03-12 14:00")] // New York on summer time, London not yet.
	[InlineData("Europe/Bucharest", "2026.01.05", "10:00", "2026-01-05 08:00")]
	[InlineData("UTC", "2026.01.05", "10:00", "2026-01-05 10:00")]
	public void GivesTheTimesInUtcFromTheClockOfTheConventionsInPlaceOfHistDatas(string timeZoneId, string date, string timeOfDay,
		string expectedTime)
	{
		string location = WriteFile($"DAT_MT_EURUSD_M1_{date[..4]}.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();
		DataConventions conventions = new(TimeZoneInfo.FindSystemTimeZoneById(timeZoneId));

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto bar = Assert.Single(success.Bars);
		Assert.Equal(DateTime.ParseExact(expectedTime, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), bar.Time);
	}

	[Theory]
	[InlineData("2026.03.08", "02:30")] // New York's clock goes from 02:00 to 03:00.
	[InlineData("2026.11.01", "01:30")] // New York's clock goes back from 02:00 to 01:00.
	public void ThrowsInvalidDataExceptionForATimeTheClockOfTheConventionsSkipsOrReadsTwice(string date, string timeOfDay)
	{
		string location = WriteFile($"DAT_MT_EURUSD_M1_{date[..4]}.csv", [$"{date},{timeOfDay},1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, new DataConventions(NewYorkTimeZone));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void ReadsADownloadWhosePeriodStartsAtAMidnightTheClockOfTheConventionsSkips()
	{
		// Paraguay's clock went from 00:00 to 01:00 on 2023-10-01, so that October started at 01:00 there, 04:00 UTC.
		string location = WriteFile("DAT_MT_EURUSD_M1_202310.csv", ["2023.10.01,01:00,1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();
		DataConventions conventions = new(TimeZoneInfo.FindSystemTimeZoneById("America/Asuncion"));

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2023, 10, 1, 4, 0, 0), null), conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto firstBarOfOctober = new(new DateTime(2023, 10, 1, 4, 0, 0), 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
		Assert.Equal([firstBarOfOctober], success.Bars);
	}

	[Fact]
	public void GivesNoVolumesWhateverTheLastColumnHolds()
	{
		string location = WriteFile(JanuaryDownloadName, ["2026.01.05,10:00,1.10000,1.10020,1.09990,1.10010,25"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([JanuaryBar], success.Bars);
	}

	[Theory]
	[InlineData("DAT_ASCII_EURUSD_M1_2026.csv")] // HistData's own format, not MetaTrader's.
	[InlineData("DAT_MT_EURUSD_M1_202613.csv")]
	[InlineData("EURUSD_M1_2026.csv")]
	public void ReturnsUnknownFormatForAFileNotNamedAsADownload(string fileName)
	{
		string location = WriteFile(fileName, [JanuaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void GivesTheBarsOfEveryYearlyAndMonthlyDownloadUnderAFolderByTheirStart()
	{
		WriteFile(Path.Combine("a", FebruaryDownloadName), [FebruaryLine]);
		WriteFile(Path.Combine("b", JanuaryDownloadName), [JanuaryLine]);
		WriteFile(Path.Combine("c", "DAT_MT_EURUSD_M1_2025.csv"), ["2025.06.02,10:00,1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto juneBar = new(new DateTime(2025, 6, 2, 14, 0, 0), 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
		Assert.Equal([juneBar, JanuaryBar, FebruaryBar], success.Bars);
	}

	[Fact]
	public void GivesTheInstrumentTheNamesOfTheDownloadsOfAFolderGive()
	{
		WriteFile(Path.Combine("a", JanuaryDownloadName), [JanuaryLine]);
		WriteFile(Path.Combine("b", FebruaryDownloadName), [FebruaryLine]);
		WriteFile("DAT_MT_GBPUSD_M1_202601.txt", ["HistData.com (c) 2012"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
	}

	[Fact]
	public void GivesTheTickOfEurUsdRatherThanTheOneTheSixDecimalsOfItsPricesSuggest()
	{
		string location = WriteFile(JanuaryDownloadName, ["2026.01.02,08:00,1.104270,1.104290,1.104250,1.104290,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(0.00001m, success.TickSize);
	}

	[Fact]
	public void GivesTheTickOfTheInstrumentOfTheDownloadsOfAFolder()
	{
		WriteFile(Path.Combine("a", JanuaryDownloadName), [JanuaryLine]);
		WriteFile(Path.Combine("b", FebruaryDownloadName), [FebruaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(0.00001m, success.TickSize);
	}

	[Fact]
	public void GivesNoTickSizeForAnInstrumentWhoseTickItDoesNotKnow()
	{
		string location = WriteFile("DAT_MT_GBPJPY_M1_202601.csv", [JanuaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.TickSize);
	}

	[Fact]
	public void GivesTheTickSizeOfTheConventionsForAnInstrumentWhoseTickItDoesNotKnow()
	{
		string location = WriteFile("DAT_MT_GBPJPY_M1_202601.csv", [JanuaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None with { TickSize = 0.001m });

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(0.001m, success.TickSize);
	}

	[Theory]
	[InlineData("M1", 1)]
	[InlineData("M15", 15)]
	[InlineData("H1", 60)]
	[InlineData("H4", 240)]
	[InlineData("D1", 1440)]
	[InlineData("W1", 10080)]
	public void GivesTheLengthOfTheBarsTheTimeframeOfTheNameGives(string timeframe, int expectedMinutes)
	{
		string location = WriteFile($"DAT_MT_EURUSD_{timeframe}_2026.csv", [JanuaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), success.Timeframe);
	}

	[Fact]
	public void GivesNoTimeframeForAMonthlyTimeframeWhoseLengthVaries()
	{
		string location = WriteFile("DAT_MT_EURUSD_MN1_2026.csv", [JanuaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.Timeframe);
	}

	[Fact]
	public void GivesTheTimeframeTheNamesOfTheDownloadsOfAFolderGive()
	{
		WriteFile(Path.Combine("a", JanuaryDownloadName), [JanuaryLine]);
		WriteFile(Path.Combine("b", FebruaryDownloadName), [FebruaryLine]);
		WriteFile("DAT_MT_EURUSD_M5_202601.txt", ["HistData.com (c) 2012"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromMinutes(1), success.Timeframe);
	}

	[Fact]
	public void IgnoresTheFilesOfAFolderThatAreNotDownloads()
	{
		WriteFile(JanuaryDownloadName, [JanuaryLine]);
		WriteFile("DAT_MT_EURUSD_M1_202601.txt", ["HistData.com (c) 2012"]);
		WriteFile("notes.csv", ["Not a download."]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([JanuaryBar], success.Bars);
	}

	[Fact]
	public void ReturnsUnknownFormatForAFolderWithoutDownloads()
	{
		WriteFile("DAT_MT_EURUSD_M1_202601.txt", ["HistData.com (c) 2012"]);
		WriteFile("notes.csv", ["Not a download."]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void SkipsTheDownloadsOfAFolderThatStartAtOrAfterTheEndOfTheInterval()
	{
		WriteFile(JanuaryDownloadName, [JanuaryLine]);
		WriteFile(FebruaryDownloadName, [MalformedLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, new TimeInterval(null, FebruaryStart), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([JanuaryBar], success.Bars);
	}

	[Fact]
	public void SkipsTheDownloadsOfAFolderThatEndAtOrBeforeTheStartOfTheInterval()
	{
		WriteFile(JanuaryDownloadName, [MalformedLine]);
		WriteFile(FebruaryDownloadName, [FebruaryLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, new TimeInterval(FebruaryStart, null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([FebruaryBar], success.Bars);
	}

	[Fact]
	public void ReadsADownloadToTheEndOfItsPeriodOnHistDatasClock()
	{
		string location = WriteFile(JanuaryDownloadName, ["2026.01.31,23:30,1.1,1.1,1.1,1.1,0"]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2026, 2, 1, 0, 0, 0), null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		BarDto lastBarOfJanuary = new(new DateTime(2026, 2, 1, 4, 30, 0), 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
		Assert.Equal([lastBarOfJanuary], success.Bars);
	}

	[Fact]
	public void GivesNoBarsOfADownloadWhosePeriodIsOutsideTheIntervalWithoutReadingIt()
	{
		string location = WriteFile(JanuaryDownloadName, [MalformedLine]);
		HistDataBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, new TimeInterval(FebruaryStart, null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesNoBarsOfADownloadWhosePeriodOnTheClockOfTheConventionsIsOutsideTheIntervalWithoutReadingIt()
	{
		// January ends at 22:00 UTC on Bucharest's clock, at UTC+2, while it ends at 05:00 UTC the next day on HistData's.
		string location = WriteFile(JanuaryDownloadName, [MalformedLine]);
		HistDataBarStore barStore = new();
		DataConventions conventions = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest"));

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2026, 1, 31, 22, 0, 0), null), conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void SavesTheBarsAsHistDataWritesItsDownloads()
	{
		string location = Path.Combine(directory.FullName, JanuaryDownloadName);
		HistDataBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [JanuaryBar], DataConventions.None);

		Assert.Equal($"{JanuaryLine}\n", File.ReadAllText(location));
	}

	[Theory]
	[InlineData("2018.01.15", "10:00", "2018-01-15 15:00")] // Winter.
	[InlineData("2018.03.12", "10:00", "2018-03-12 14:00")] // New York on summer time, London not yet: New York's clock.
	[InlineData("2019.03.18", "10:00", "2019-03-18 15:00")] // The same weeks from 2019: London's clock, minus 5 hours.
	[InlineData("2019.07.15", "10:00", "2019-07-15 14:00")] // Summer.
	[InlineData("2026.10.26", "10:00", "2026-10-26 15:00")] // London back on winter time, New York not yet.
	public void SavesTheTimesOnNewYorksClockBefore2019AndLondonsMinusFiveHoursFromThen(string expectedDate, string expectedTimeOfDay, string time)
	{
		string location = Path.Combine(directory.FullName, $"DAT_MT_EURUSD_M1_{expectedDate[..4]}.csv");
		BarDto bar = new(DateTime.ParseExact(time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture), 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
		HistDataBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [bar], DataConventions.None);

		Assert.Equal([$"{expectedDate},{expectedTimeOfDay},1.1,1.1,1.1,1.1,0"], File.ReadAllLines(location));
	}

	[Fact]
	public void SavesTheTimesOnTheClockOfTheConventionsInPlaceOfHistDatas()
	{
		string location = Path.Combine(directory.FullName, "DAT_MT_EURUSD_M1_2026.csv");
		BarDto bar = new(new DateTime(2026, 3, 12, 14, 0, 0), 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
		HistDataBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [bar], new DataConventions(NewYorkTimeZone));

		// HistData's clock, an hour behind New York's in that week, would write 09:00.
		Assert.Equal(["2026.03.12,10:00,1.1,1.1,1.1,1.1,0"], File.ReadAllLines(location));
	}

	[Fact]
	public void SavesNeitherTheVolumesNorTheSpread()
	{
		string location = Path.Combine(directory.FullName, JanuaryDownloadName);
		HistDataBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [JanuaryBar with { TickVolume = 42, RealVolume = 1500, Spread = 0.00002m }], DataConventions.None);

		Assert.Equal($"{JanuaryLine}\n", File.ReadAllText(location));
	}

	[Theory]
	[InlineData("DAT_ASCII_EURUSD_M1_2026.csv")]
	[InlineData("DAT_MT_EURUSD_M1_202613.csv")]
	[InlineData("DAT_MT_EURUSD_M1_202601.txt")]
	public void ReturnsUnknownFormatForAPathNotNamedAsADownload(string fileName)
	{
		string location = Path.Combine(directory.FullName, fileName);
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [JanuaryBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsAlreadyExistsForAFolderNamedAsTheDownload()
	{
		string location = Path.Combine(directory.FullName, JanuaryDownloadName);
		Directory.CreateDirectory(location);
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [JanuaryBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), result);
	}

	[Fact]
	public void ReturnsBarOutsidePeriodAndSavesNothingForABarOutsideThePeriodOfTheName()
	{
		string location = Path.Combine(directory.FullName, JanuaryDownloadName);
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [JanuaryBar, FebruaryBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsTimeframeMismatchAndSavesNothingForBarsOfAKnownTimeframeAtANameWithoutAFixedLength()
	{
		string location = Path.Combine(directory.FullName, "DAT_MT_EURUSD_MN1_2026.csv");
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [JanuaryBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void SavesBarsOfAnUnknownTimeframeAtANameWithoutAFixedLength()
	{
		string location = Path.Combine(directory.FullName, "DAT_MT_EURUSD_MN1_2026.csv");
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, null, [JanuaryBar], DataConventions.None);

		Assert.Equal(SaveBarsResult.Success(1), result);
	}

	[Fact]
	public void ReturnsBarOutsidePeriodForABarWithinThePeriodInUtcButBeforeItOnHistDatasClock()
	{
		string location = Path.Combine(directory.FullName, JanuaryDownloadName);
		BarDto firstBarOfJanuaryInUtc = JanuaryBar with { Time = new DateTime(2026, 1, 1, 3, 0, 0) }; // 2025-12-31 22:00 there.
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [firstBarOfJanuaryInUtc], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
	}

	[Theory]
	[InlineData("2018-11-04 05:30")] // 01:30 in New York, which its clock reads again an hour later.
	[InlineData("2026-10-25 00:00")] // 01:00 in London, which its clock reads again an hour later: a daily bar.
	public void ReturnsAmbiguousTimeAndSavesNothingForAnInstantWhoseTimeTheClockReadsTwice(string time)
	{
		BarDto bar = JanuaryBar with { Time = DateTime.ParseExact(time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) };
		string location = Path.Combine(directory.FullName, $"DAT_MT_EURUSD_M1_{time[..4]}.csv");
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [bar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AmbiguousTime), result);
		Assert.False(File.Exists(location));
	}

	[Fact]
	public void ReturnsAmbiguousTimeAndSavesNothingForAnInstantWhoseTimeTheClockOfTheConventionsReadsTwice()
	{
		BarDto bar = JanuaryBar with { Time = new DateTime(2026, 11, 1, 5, 30, 0) }; // 01:30 in New York, read again later.
		string location = Path.Combine(directory.FullName, "DAT_MT_EURUSD_M1_2026.csv");
		HistDataBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [bar], new DataConventions(NewYorkTimeZone));

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AmbiguousTime), result);
		Assert.False(File.Exists(location));
	}

	/// <summary>
	/// Deletes the temporary directory and the downloads in it.
	/// </summary>
	public void Dispose()
	{
		directory.Delete(true);
	}
}