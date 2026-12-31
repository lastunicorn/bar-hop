using System.Globalization;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="DukascopyBarStore"/>, with real exports in a temporary directory,
/// plus what is particular to Dukascopy: the spreads, which the export of the other side gives.
/// </summary>
public sealed class DukascopyBarStoreTests : BarStoreContract, IDisposable
{
	/// <summary>
	/// The timeframe of the bars saved, which the names of the files they are saved to give.
	/// </summary>
	private static readonly TimeSpan OneMinute = TimeSpan.FromMinutes(1);

	/// <summary>
	/// The name dukascopy-node gives a bid export of one month.
	/// </summary>
	private const string BidExportName = "eurusd-m1-bid-2026-01-01-2026-02-01.csv";

	/// <summary>
	/// The name dukascopy-node gives the ask export of the same month.
	/// </summary>
	private const string AskExportName = "eurusd-m1-ask-2026-01-01-2026-02-01.csv";

	/// <summary>
	/// The header dukascopy-node writes, without volumes.
	/// </summary>
	private const string Header = "timestamp,open,high,low,close";

	/// <summary>
	/// The bid prices of a minute.
	/// </summary>
	private static readonly BarDto Bid1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	/// <summary>
	/// The ask prices of the minute of <see cref="Bid1"/>: above them by 0.00002, 0.00003, 0.00001 and 0.00004, a
	/// spread of 0.000025.
	/// </summary>
	private static readonly BarDto Ask1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10002m, 1.10023m, 1.09991m, 1.10014m, null, null, null);

	/// <summary>
	/// The bid prices of the next minute.
	/// </summary>
	private static readonly BarDto Bid2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	/// <summary>
	/// The ask prices of the minute of <see cref="Bid2"/>: each one above them by 0.00002, the spread.
	/// </summary>
	private static readonly BarDto Ask2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10012m, 1.10037m, 1.10007m, 1.10032m, null, null, null);

	private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("barhop-tests-");

	protected override string MissingLocation => Path.Combine(directory.FullName, "missing");

	protected override IBarStore CreateBarStore()
	{
		return new DukascopyBarStore();
	}

	/// <summary>
	/// Keeps the bars in a bid export without an ask export, so that they have no spread. The export is named after the
	/// days of the bars, since the store skips an export whose period is outside the interval asked for.
	/// </summary>
	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		return WriteExport(NameBidExport("eurusd", "m1", bars), bars);
	}

	/// <summary>
	/// The name dukascopy-node gives the bid export of an instrument in a timeframe of the days of the bars, or of
	/// January 2026 for none.
	/// </summary>
	private static string NameBidExport(string instrument, string timeframe, IReadOnlyList<BarDto> bars)
	{
		if (bars.Count == 0)
			return $"{instrument}-{timeframe}-bid-2026-01-01-2026-02-01.csv";

		DateOnly start = DateOnly.FromDateTime(bars.Min(x => x.Time));
		DateOnly end = DateOnly.FromDateTime(bars.Max(x => x.Time)).AddDays(1);

		return string.Create(CultureInfo.InvariantCulture, $"{instrument}-{timeframe}-bid-{start:yyyy-MM-dd}-{end:yyyy-MM-dd}.csv");
	}

	protected override string StoredInstrument => "eurusd";

	/// <summary>
	/// Keeps the bars in the bid exports of eurusd and of gbpusd, in one folder, each one named after the days of its
	/// bars.
	/// </summary>
	protected override string StoreSeveralInstruments(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteExport(Path.Combine("several", NameBidExport("eurusd", "m1", firstBars)), firstBars);
		WriteExport(Path.Combine("several", NameBidExport("gbpusd", "m1", secondBars)), secondBars);

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// One minute: <see cref="Store"/> names its export <c>m1</c>.
	/// </summary>
	protected override TimeSpan? StoredTimeframe => TimeSpan.FromMinutes(1);

	/// <summary>
	/// Dukascopy's tick of EURUSD, the instrument <see cref="Store"/> names its export after.
	/// </summary>
	protected override decimal? StoredTickSize => 0.00001m;

	/// <summary>
	/// Keeps the bars in the one-minute and the five-minute bid exports of eurusd, in one folder, each one named after the
	/// days of its bars.
	/// </summary>
	protected override string StoreSeveralTimeframes(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		WriteExport(Path.Combine("several", NameBidExport("eurusd", "m1", firstBars)), firstBars);
		WriteExport(Path.Combine("several", NameBidExport("eurusd", "m5", secondBars)), secondBars);

		return Path.Combine(directory.FullName, "several");
	}

	/// <summary>
	/// Writes an export holding the prices of the bars, those of one side, and returns its path.
	/// </summary>
	private string WriteExport(string relativePath, IEnumerable<BarDto> bars)
	{
		IEnumerable<string> rows = bars.Select(FormatRow);
		return WriteFile(relativePath, [Header, .. rows]);
	}

	private static string FormatRow(BarDto bar)
	{
		long milliseconds = new DateTimeOffset(bar.Time, TimeSpan.Zero).ToUnixTimeMilliseconds();

		return string.Create(CultureInfo.InvariantCulture, $"{milliseconds},{bar.Open},{bar.High},{bar.Low},{bar.Close}");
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

	protected override string StoreUnknownFormat()
	{
		return WriteFile("notes.txt", ["Not a Dukascopy export."]);
	}

	protected override string StoreMalformed()
	{
		return WriteFile(BidExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
	}

	/// <summary>
	/// Gives the path of the bid export of the days of the bars, in a folder that does not exist yet, which the store
	/// creates.
	/// </summary>
	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		return Path.Combine(directory.FullName, "saved", NameBidExport("eurusd", "m1", bars));
	}

	protected override string SavedInstrument => "eurusd";

	protected override string ChooseUnknownFormatSaveLocation()
	{
		return Path.Combine(directory.FullName, "eurusd.csv");
	}

	/// <summary>
	/// UTC, the exports' own clock, the only one the store reads and saves them on.
	/// </summary>
	protected override TimeZoneInfo SupportedClock => TimeZoneInfo.Utc;

	[Fact]
	public void GivesEachBarTheMeanOfTheAskMinusTheBidPricesAsItsSpread()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		WriteExport(AskExportName, [Ask1, Ask2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }, Bid2 with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void GivesNoSpreadToABarWhoseTimeTheAskExportHasNoRowOf()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		WriteExport(AskExportName, [Ask2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1, Bid2 with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void GivesNoSpreadsWithoutAnAskExport()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1, Bid2], success.Bars);
	}

	[Fact]
	public void GivesTheAskPricesOfAnAskExportWithTheSpreadsOfItsBidExport()
	{
		WriteExport(BidExportName, [Bid1]);
		string location = WriteExport(AskExportName, [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Ask1 with { Spread = 0.000025m }], success.Bars);
	}

	[Fact]
	public void PairsTheExportsOfOnePeriodWhateverTheirEnds()
	{
		string location = WriteExport("eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv", [Bid1]);
		WriteExport("eurusd-m1-ask-2026-01-01-2026-01-21T17-14.csv", [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }], success.Bars);
	}

	[Fact]
	public void DoesNotPairABidExportWithTheAskExportOfAnotherInstrumentTimeframeOrStart()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteExport("gbpusd-m1-ask-2026-01-01-2026-02-01.csv", [Ask1]);
		WriteExport("eurusd-m5-ask-2026-01-01-2026-02-01.csv", [Ask1]);
		WriteExport("eurusd-m1-ask-2026-01-02-2026-02-01.csv", [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Fact]
	public void DoesNotPairABidExportWithAnAskExportOfAnotherFolder()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteExport(Path.Combine("ask", AskExportName), [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Fact]
	public void GivesTheBarsOfEveryBidExportOfAFolderWithTheSpreadsOfTheirAskExports()
	{
		BarDto februaryBid = Bid2 with { Time = new DateTime(2026, 2, 2, 0, 0, 0) };
		BarDto februaryAsk = Ask2 with { Time = new DateTime(2026, 2, 2, 0, 0, 0) };
		WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteExport(Path.Combine("february", "eurusd-m1-bid-2026-02-01-2026-03-01.csv"), [februaryBid]);
		WriteExport(Path.Combine("february", "eurusd-m1-ask-2026-02-01-2026-03-01.csv"), [februaryAsk]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }, februaryBid with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void GivesTheInstrumentTheNamesOfTheBidExportsOfAFolderGive()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteExport(Path.Combine("february", "eurusd-m1-bid-2026-02-01-2026-03-01.csv"), [Bid2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal("eurusd", success.Instrument);
	}

	[Fact]
	public void IgnoresTheInstrumentOfAnAskExportOfAFolderWithoutItsBidExport()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport("gbpusd-m1-ask-2026-01-01-2026-02-01.csv", [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal("eurusd", success.Instrument);
		Assert.Equal([Bid1], success.Bars);
	}

	[Theory]
	[InlineData("eurusd", "0.00001")]
	[InlineData("usdjpy", "0.001")]
	[InlineData("xauusd", "0.001")]
	[InlineData("deuidxeur", "0.001")]
	public void GivesTheTickDukascopyQuotesTheInstrumentOfTheNameIn(string instrument, string expectedTickSize)
	{
		string location = WriteExport($"{instrument}-m1-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(decimal.Parse(expectedTickSize, CultureInfo.InvariantCulture), success.TickSize);
	}

	[Fact]
	public void GivesTheTickDukascopyQuotesTheInstrumentOfTheBidExportsOfAFolderIn()
	{
		WriteExport("xauusd-m1-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		WriteExport(Path.Combine("february", "xauusd-m1-bid-2026-02-01-2026-03-01.csv"), [Bid2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(0.001m, success.TickSize);
	}

	[Fact]
	public void GivesNoTickSizeForAnInstrumentWhoseTickItDoesNotKnow()
	{
		string location = WriteExport("btcusd-m1-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.TickSize);
	}

	[Fact]
	public void GivesTheTickSizeOfTheConventionsForAnInstrumentWhoseTickItDoesNotKnow()
	{
		string location = WriteExport("btcusd-m1-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None with { TickSize = 0.01m });

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(0.01m, success.TickSize);
	}

	[Theory]
	[InlineData("s1", 1)]
	[InlineData("m1", 60)]
	[InlineData("m15", 900)]
	[InlineData("h1", 3600)]
	[InlineData("h4", 14400)]
	[InlineData("d1", 86400)]
	public void GivesTheLengthOfTheBarsTheTimeframeOfTheNameGives(string timeframe, int expectedSeconds)
	{
		string location = WriteExport($"eurusd-{timeframe}-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromSeconds(expectedSeconds), success.Timeframe);
	}

	[Theory]
	[InlineData("mn1")]
	[InlineData("tick")]
	public void GivesNoTimeframeForATimeframeWithoutAFixedLength(string timeframe)
	{
		string location = WriteExport($"eurusd-{timeframe}-bid-2026-01-01-2026-02-01.csv", [Bid1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.Timeframe);
	}

	[Fact]
	public void GivesTheTimeframeTheNamesOfTheBidExportsOfAFolderGive()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteExport(Path.Combine("february", "eurusd-m1-bid-2026-02-01-2026-03-01.csv"), [Bid2]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromMinutes(1), success.Timeframe);
	}

	[Fact]
	public void IgnoresTheTimeframeOfAnAskExportOfAFolderWithoutItsBidExport()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport("eurusd-m5-ask-2026-01-01-2026-02-01.csv", [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromMinutes(1), success.Timeframe);
	}

	[Fact]
	public void SkipsTheExportsOfAFolderThatStartAtOrAfterTheEndOfTheInterval()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteFile("eurusd-m1-bid-2026-02-01-2026-03-01.csv", [Header, "2026-02-02 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, new TimeInterval(null, new DateTime(2026, 2, 1, 0, 0, 0)), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }], success.Bars);
	}

	[Fact]
	public void SkipsTheExportsOfAFolderThatEndAtOrBeforeTheStartOfTheInterval()
	{
		BarDto februaryBid = Bid1 with { Time = new DateTime(2026, 2, 2, 0, 0, 0) };
		WriteFile(BidExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		WriteExport("eurusd-m1-bid-2026-02-01-2026-03-01.csv", [februaryBid]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(directory.FullName, new TimeInterval(new DateTime(2026, 2, 1, 0, 0, 0), null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([februaryBid], success.Bars);
	}

	[Fact]
	public void GivesNoBarsOfAnExportWhosePeriodIsOutsideTheIntervalWithoutReadingIt()
	{
		string location = WriteFile(BidExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2026, 2, 1, 0, 0, 0), null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReadsAPartialDownloadWhateverItsDownloadTime()
	{
		BarDto barAfterTheDownloadTime = Bid1 with { Time = new DateTime(2026, 1, 21, 20, 0, 0) };
		string location = WriteExport("eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv", [barAfterTheDownloadTime]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2026, 1, 21, 18, 0, 0), null), DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([barAfterTheDownloadTime], success.Bars);
	}

	[Fact]
	public void GivesNoVolumesEvenFromAnExportWithVolumes()
	{
		string location = WriteFile(BidExportName, [$"{Header},volume", $"{FormatRow(Bid1)},1234.56"]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Fact]
	public void ReturnsUnsupportedClockForAClockOtherThanUtc()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		DukascopyBarStore barStore = new();
		DataConventions londonClock = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/London"));

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, londonClock);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnsupportedClock), result);
	}

	[Fact]
	public void GivesTheBarsOnAClockAtNoOffsetFromUtcAllYear()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		DukascopyBarStore barStore = new();
		DataConventions utcClock = new(TimeZoneInfo.CreateCustomTimeZone("UTC+00:00", TimeSpan.Zero, "UTC+00:00", "UTC+00:00"));

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, utcClock);

		Assert.Equal([Bid1], Assert.IsType<BarsResult.SuccessResult>(result).Bars);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenAnExportHasSeveralExportsOfItsOtherSide()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteExport("eurusd-m1-ask-2026-01-01-2026-01-21T17-14.csv", [Ask1]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenTheAskExportIsMalformed()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteFile(AskExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarStore barStore = new();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void SavesTheBarsAsDukascopyNodeWritesItsExports()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [Bid1], DataConventions.None);

		Assert.Equal($"{Header}\n{FormatRow(Bid1)}\n", File.ReadAllText(location));
	}

	[Fact]
	public void SavesTheSpreadsOfTheBarsOfABidExportAsTheAskExportBesideIt()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		BarDto[] bars = [Bid1 with { Spread = 0.000025m }, Bid2 with { Spread = 0.00002m }];
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, bars, DataConventions.None);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(bars, success.Bars);
		BarDto expectedAsk1 = new(Bid1.Time, 1.100025m, 1.100225m, 1.099925m, 1.100125m, null, null, null);
		Assert.Equal([Header, FormatRow(expectedAsk1), FormatRow(Ask2)], File.ReadAllLines(Path.Combine(directory.FullName, AskExportName)));
	}

	[Fact]
	public void SavesTheSpreadsOfTheBarsOfAnAskExportAsTheBidExportBesideIt()
	{
		string location = Path.Combine(directory.FullName, AskExportName);
		BarDto[] bars = [Ask2 with { Spread = 0.00002m }];
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, bars, DataConventions.None);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(bars, success.Bars);
		Assert.Equal([Header, FormatRow(Bid2)], File.ReadAllLines(Path.Combine(directory.FullName, BidExportName)));
	}

	[Fact]
	public void SavesNoRowOfTheOtherSideForABarWithoutSpread()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		BarDto[] bars = [Bid1, Bid2 with { Spread = 0.00002m }];
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, bars, DataConventions.None);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(bars, success.Bars);
		Assert.Equal([Header, FormatRow(Ask2)], File.ReadAllLines(Path.Combine(directory.FullName, AskExportName)));
	}

	[Fact]
	public void SavesNoExportOfTheOtherSideForBarsWithoutSpreads()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [Bid1, Bid2], DataConventions.None);

		Assert.Equal([location], Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void SavesNoVolumes()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		barStore.SaveBars(location, OneMinute, [Bid1 with { TickVolume = 42, RealVolume = 1500 }], DataConventions.None);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Theory]
	[InlineData(AskExportName)]
	[InlineData("eurusd-m1-ask-2026-01-01-2026-01-21T17-14.csv")]
	[InlineData("eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv")]
	public void ReturnsAlreadyExistsAndSavesNothingWhenTheFolderHoldsAnExportOfThePeriod(string existingExportName)
	{
		string existingExport = WriteExport(existingExportName, [Ask1]);
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [Bid1], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), result);
		Assert.Equal([existingExport], Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void ReturnsBarOutsidePeriodAndSavesNothingForABarOutsideThePeriodOfTheName()
	{
		BarDto februaryBid = Bid2 with { Time = new DateTime(2026, 2, 2, 0, 0, 0), Spread = 0.00002m };
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [Bid1 with { Spread = 0.000025m }, februaryBid], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
		Assert.Empty(Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void ReturnsUnsupportedClockAndSavesNothingForAClockOtherThanUtc()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();
		DataConventions londonClock = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/London"));

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [Bid1], londonClock);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnsupportedClock), result);
		Assert.Empty(Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void ReturnsTimeframeMismatchAndSavesNeitherExportForBarsOfAnotherTimeframeThanTheName()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, TimeSpan.FromMinutes(5), [Bid1 with { Spread = 0.000025m }], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch), result);
		Assert.Empty(Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void SavesTheBarsAfterTheStartOfAPartialDownloadWhateverItsDownloadTime()
	{
		BarDto barAfterTheDownloadTime = Bid1 with { Time = new DateTime(2026, 1, 21, 20, 0, 0) };
		string location = Path.Combine(directory.FullName, "eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv");
		DukascopyBarStore barStore = new();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [barAfterTheDownloadTime], DataConventions.None);

		Assert.Equal(SaveBarsResult.Success(1), result);
	}

	[Fact]
	public void LeavesNeitherExportWhenTheEnumerationOfTheBarsThrows()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarStore barStore = new();

		Assert.Throws<InvalidDataException>(() => barStore.SaveBars(location, OneMinute, EnumerateBarsThenThrow(Bid1 with { Spread = 0.000025m }), DataConventions.None));

		Assert.Empty(Directory.GetFiles(directory.FullName));
	}

	private static IEnumerable<BarDto> EnumerateBarsThenThrow(BarDto bar)
	{
		yield return bar;
		throw new InvalidDataException("The data is malformed.");
	}

	/// <summary>
	/// Deletes the temporary directory and the exports in it.
	/// </summary>
	public void Dispose()
	{
		directory.Delete(true);
	}
}