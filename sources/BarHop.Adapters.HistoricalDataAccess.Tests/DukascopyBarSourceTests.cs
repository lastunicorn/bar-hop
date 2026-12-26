using System.Globalization;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="DukascopyBarSource"/>, with real exports in a temporary directory,
/// plus what is particular to Dukascopy: the spreads, which the export of the other side gives.
/// </summary>
public sealed class DukascopyBarSourceTests : BarSourceContract, IDisposable
{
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

	protected override IBarSource CreateBarSource()
	{
		return new DukascopyBarSource();
	}

	/// <summary>
	/// Keeps the bars in a bid export without an ask export, so that they have no spread. The export is named after the
	/// days of the bars, since the source skips an export whose period is outside the interval asked for.
	/// </summary>
	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		return WriteExport(NameBidExport(bars), bars);
	}

	/// <summary>
	/// The name dukascopy-node gives the bid export of the days of the bars, or <see cref="BidExportName"/> for none.
	/// </summary>
	private static string NameBidExport(IReadOnlyList<BarDto> bars)
	{
		if (bars.Count == 0)
			return BidExportName;

		DateOnly start = DateOnly.FromDateTime(bars.Min(x => x.Time));
		DateOnly end = DateOnly.FromDateTime(bars.Max(x => x.Time)).AddDays(1);

		return string.Create(CultureInfo.InvariantCulture, $"eurusd-m1-bid-{start:yyyy-MM-dd}-{end:yyyy-MM-dd}.csv");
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
	/// Gives the path of the bid export of the days of the bars, in a folder that does not exist yet, which the source
	/// creates.
	/// </summary>
	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		return Path.Combine(directory.FullName, "saved", NameBidExport(bars));
	}

	protected override string ChooseUnknownFormatSaveLocation()
	{
		return Path.Combine(directory.FullName, "eurusd.csv");
	}

	[Fact]
	public void GivesEachBarTheMeanOfTheAskMinusTheBidPricesAsItsSpread()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		WriteExport(AskExportName, [Ask1, Ask2]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }, Bid2 with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void GivesNoSpreadToABarWhoseTimeTheAskExportHasNoRowOf()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		WriteExport(AskExportName, [Ask2]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1, Bid2 with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void GivesNoSpreadsWithoutAnAskExport()
	{
		string location = WriteExport(BidExportName, [Bid1, Bid2]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1, Bid2], success.Bars);
	}

	[Fact]
	public void GivesTheAskPricesOfAnAskExportWithTheSpreadsOfItsBidExport()
	{
		WriteExport(BidExportName, [Bid1]);
		string location = WriteExport(AskExportName, [Ask1]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Ask1 with { Spread = 0.000025m }], success.Bars);
	}

	[Fact]
	public void PairsTheExportsOfOnePeriodWhateverTheirEnds()
	{
		string location = WriteExport("eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv", [Bid1]);
		WriteExport("eurusd-m1-ask-2026-01-01-2026-01-21T17-14.csv", [Ask1]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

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
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Fact]
	public void DoesNotPairABidExportWithAnAskExportOfAnotherFolder()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteExport(Path.Combine("ask", AskExportName), [Ask1]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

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
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(directory.FullName, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }, februaryBid with { Spread = 0.00002m }], success.Bars);
	}

	[Fact]
	public void SkipsTheExportsOfAFolderThatStartAtOrAfterTheEndOfTheInterval()
	{
		WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteFile("eurusd-m1-bid-2026-02-01-2026-03-01.csv", [Header, "2026-02-02 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(directory.FullName, new TimeInterval(null, new DateTime(2026, 2, 1, 0, 0, 0)));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1 with { Spread = 0.000025m }], success.Bars);
	}

	[Fact]
	public void SkipsTheExportsOfAFolderThatEndAtOrBeforeTheStartOfTheInterval()
	{
		BarDto februaryBid = Bid1 with { Time = new DateTime(2026, 2, 2, 0, 0, 0) };
		WriteFile(BidExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		WriteExport("eurusd-m1-bid-2026-02-01-2026-03-01.csv", [februaryBid]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(directory.FullName, new TimeInterval(new DateTime(2026, 2, 1, 0, 0, 0), null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([februaryBid], success.Bars);
	}

	[Fact]
	public void GivesNoBarsOfAnExportWhosePeriodIsOutsideTheIntervalWithoutReadingIt()
	{
		string location = WriteFile(BidExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, new TimeInterval(new DateTime(2026, 2, 1, 0, 0, 0), null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReadsAPartialDownloadWhateverItsDownloadTime()
	{
		BarDto barAfterTheDownloadTime = Bid1 with { Time = new DateTime(2026, 1, 21, 20, 0, 0) };
		string location = WriteExport("eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv", [barAfterTheDownloadTime]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, new TimeInterval(new DateTime(2026, 1, 21, 18, 0, 0), null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([barAfterTheDownloadTime], success.Bars);
	}

	[Fact]
	public void GivesNoVolumesEvenFromAnExportWithVolumes()
	{
		string location = WriteFile(BidExportName, [$"{Header},volume", $"{FormatRow(Bid1)},1234.56"]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bid1], success.Bars);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenAnExportHasSeveralExportsOfItsOtherSide()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteExport(AskExportName, [Ask1]);
		WriteExport("eurusd-m1-ask-2026-01-01-2026-01-21T17-14.csv", [Ask1]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenTheAskExportIsMalformed()
	{
		string location = WriteExport(BidExportName, [Bid1]);
		WriteFile(AskExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
		DukascopyBarSource barSource = new();

		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void SavesTheBarsAsDukascopyNodeWritesItsExports()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, [Bid1]);

		Assert.Equal($"{Header}\n{FormatRow(Bid1)}\n", File.ReadAllText(location));
	}

	[Fact]
	public void SavesTheSpreadsOfTheBarsOfABidExportAsTheAskExportBesideIt()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		BarDto[] bars = [Bid1 with { Spread = 0.000025m }, Bid2 with { Spread = 0.00002m }];
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, bars);
		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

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
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, bars);
		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(bars, success.Bars);
		Assert.Equal([Header, FormatRow(Bid2)], File.ReadAllLines(Path.Combine(directory.FullName, BidExportName)));
	}

	[Fact]
	public void SavesNoRowOfTheOtherSideForABarWithoutSpread()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		BarDto[] bars = [Bid1, Bid2 with { Spread = 0.00002m }];
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, bars);
		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(bars, success.Bars);
		Assert.Equal([Header, FormatRow(Ask2)], File.ReadAllLines(Path.Combine(directory.FullName, AskExportName)));
	}

	[Fact]
	public void SavesNoExportOfTheOtherSideForBarsWithoutSpreads()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, [Bid1, Bid2]);

		Assert.Equal([location], Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void SavesNoVolumes()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarSource barSource = new();

		barSource.SaveBars(location, [Bid1 with { TickVolume = 42, RealVolume = 1500 }]);
		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);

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
		DukascopyBarSource barSource = new();

		SaveBarsResult result = barSource.SaveBars(location, [Bid1]);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), result);
		Assert.Equal([existingExport], Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void ReturnsBarOutsidePeriodAndSavesNothingForABarOutsideThePeriodOfTheName()
	{
		BarDto februaryBid = Bid2 with { Time = new DateTime(2026, 2, 2, 0, 0, 0), Spread = 0.00002m };
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarSource barSource = new();

		SaveBarsResult result = barSource.SaveBars(location, [Bid1 with { Spread = 0.000025m }, februaryBid]);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
		Assert.Empty(Directory.GetFiles(directory.FullName));
	}

	[Fact]
	public void SavesTheBarsAfterTheStartOfAPartialDownloadWhateverItsDownloadTime()
	{
		BarDto barAfterTheDownloadTime = Bid1 with { Time = new DateTime(2026, 1, 21, 20, 0, 0) };
		string location = Path.Combine(directory.FullName, "eurusd-m1-bid-2026-01-01-2026-01-21T16-57.csv");
		DukascopyBarSource barSource = new();

		SaveBarsResult result = barSource.SaveBars(location, [barAfterTheDownloadTime]);

		Assert.Equal(SaveBarsResult.Success(1), result);
	}

	[Fact]
	public void LeavesNeitherExportWhenTheEnumerationOfTheBarsThrows()
	{
		string location = Path.Combine(directory.FullName, BidExportName);
		DukascopyBarSource barSource = new();

		Assert.Throws<InvalidDataException>(() => barSource.SaveBars(location, EnumerateBarsThenThrow(Bid1 with { Spread = 0.000025m })));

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