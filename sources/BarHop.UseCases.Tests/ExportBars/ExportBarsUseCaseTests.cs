using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.UseCases.Tests.ExportBars;

/// <summary>
/// The tests of <see cref="ExportBarsUseCase"/>, with a fake bar store, which gives back the bars it saved.
/// </summary>
public sealed class ExportBarsUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 7, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m);

	private const string Format = "fake";

	private const string OtherFormat = "other";

	private readonly FakeBarStore barStore = new();

	private readonly FakeBarStore otherBarStore = new();

	private readonly BarStoreCatalog barStoreCatalog;

	public ExportBarsUseCaseTests()
	{
		barStoreCatalog = new BarStoreCatalog([new(Format, barStore), new(OtherFormat, otherBarStore)]);
	}

	[Fact]
	public void SavesTheBarsOfTheDataAtTheLocationAtTheOutputLocation()
	{
		barStore.Store("eurusd", [Bar1, Bar2]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal([Bar1, Bar2], ReadSavedBars("export"));
	}

	private IEnumerable<BarDto> ReadSavedBars(string location)
	{
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);
		return Assert.IsType<BarsResult.SuccessResult>(result).Bars;
	}

	[Fact]
	public void ReturnsTheNumberOfBarsSaved()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.Success(3), result);
	}

	[Fact]
	public void AsksTheBarStoreForEveryBarOfTheLocationInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barStore.Requests);
	}

	[Fact]
	public void SavesTheBarsFromTheStartTimeToBeforeTheEndTime()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, Bar2.Time, Bar3.Time, "export", null));

		Assert.Equal([Bar2], ReadSavedBars("export"));
	}

	[Fact]
	public void SavesTheBarsResampledToTheTimeframeInTheInput()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, "5m", null, null, "export", null));

		BarDto[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10035m, 1.09990m, 1.10030m, null, null, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m)
		];
		Assert.Equal(expectedBars, ReadSavedBars("export"));
	}

	[Fact]
	public void SavesTheBarsAsBarsOfTheTimeframeTheyAreResampledTo()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(1));
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, "5m", null, null, "export", null));

		Assert.Equal(TimeSpan.FromMinutes(5), ReadSavedTimeframe("export"));
	}

	private TimeSpan? ReadSavedTimeframe(string location)
	{
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);
		return Assert.IsType<BarsResult.SuccessResult>(result).Timeframe;
	}

	[Fact]
	public void SavesTheBarsAsBarsOfTheTimeframeTheDataNamesWhenNotResampled()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(1));
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal(TimeSpan.FromMinutes(1), ReadSavedTimeframe("export"));
	}

	[Fact]
	public void SavesTheBarsOfDataNamingNoTimeframeWithoutOneWhenNotResampled()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Null(ReadSavedTimeframe("export"));
	}

	[Fact]
	public void ReturnsBarsNotSavedAndSavesNothingWhenTheOutputLocationNamesAnotherTimeframeThanTheBars()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(1));
		barStore.NameTimeframe("export", TimeSpan.FromMinutes(1));
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, "5m", null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotSaved(BarsNotSavedReason.TimeframeMismatch), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void SavesTheBarsOfTheDataInTheFormatInTheInputIgnoringCaseInThatFormatWithoutAnOutputFormat()
	{
		otherBarStore.Store("eurusd", [Bar1, Bar2]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", "OTHER", null, null, null, "export", null));

		BarsResult savedBars = otherBarStore.GetBars("export", TimeInterval.Unbounded);
		Assert.Equal([Bar1, Bar2], Assert.IsType<BarsResult.SuccessResult>(savedBars).Bars);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void SavesTheBarsInTheOutputFormatInTheInputIgnoringCase()
	{
		barStore.Store("eurusd", [Bar1, Bar2]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", "OTHER"));

		Assert.Equal(ExportBarsResult.Success(2), result);
		BarsResult savedBars = otherBarStore.GetBars("export", TimeInterval.Unbounded);
		Assert.Equal([Bar1, Bar2], Assert.IsType<BarsResult.SuccessResult>(savedBars).Bars);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsFormatNotFoundWithTheFormatAndTheKnownFormatsWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", "metatrader", null, null, null, "export", null));

		ExportBarsResult.FormatNotFoundResult formatNotFound = Assert.IsType<ExportBarsResult.FormatNotFoundResult>(result);
		Assert.Equal("metatrader", formatNotFound.UnknownFormat);
		Assert.Equal([Format, OtherFormat], formatNotFound.KnownFormats);
	}

	[Fact]
	public void DoesNotAskAnyBarStoreWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", "metatrader", null, null, null, "export", null));

		Assert.Empty(barStore.Requests);
		Assert.Empty(otherBarStore.Requests);
	}

	[Fact]
	public void ReturnsOutputFormatNotFoundAndSavesNothingWhenNoBarStoreHasTheOutputFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", "metatrader"));

		ExportBarsResult.OutputFormatNotFoundResult outputFormatNotFound =
			Assert.IsType<ExportBarsResult.OutputFormatNotFoundResult>(result);
		Assert.Equal("metatrader", outputFormatNotFound.UnknownFormat);
		Assert.Equal([Format, OtherFormat], outputFormatNotFound.KnownFormats);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoBarStoreHasTheOutputFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", "metatrader"));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenNoBarStoreHasTheOutputFormatEither()
	{
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", "csv", null, null, null, "export", "metatrader"));

		Assert.IsType<ExportBarsResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsOutputFormatNotFoundWhenTheTimeframeIsNotOneEither()
	{
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, "7m", null, null, "export", "metatrader"));

		Assert.IsType<ExportBarsResult.OutputFormatNotFoundResult>(result);
	}

	[Fact]
	public void AsksTheBarStoreForTheTimeIntervalRoundedUpToTheStartsOfThePeriodsOfTheTimeframe()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, "5m", new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 8, 0), "export", null));

		TimeInterval expectedInterval = new(new DateTime(2026, 1, 5, 0, 5, 0), new DateTime(2026, 1, 5, 0, 10, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeframeAndSavesNothingWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, "7m", null, null, "export", null));

		Assert.Equal(ExportBarsResult.InvalidTimeframe(), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ExportBarsInput("eurusd", Format, "5x", null, null, "export", null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalAndSavesNothingWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barStore.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, Bar2.Time, Bar2.Time, "export", null));

		Assert.Equal(ExportBarsResult.InvalidTimeInterval(), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsBarsNotReadAndSavesNothingWhenThereIsNothingAtTheLocation()
	{
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("missing", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsNotReadReason.NotFound), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barStore.StoreUnknownFormat("notes");
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("notes", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsNotReadReason.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralInstruments()
	{
		barStore.StoreSeveralInstruments("forex");
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("forex", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsNotReadReason.SeveralInstruments), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralTimeframes()
	{
		barStore.StoreSeveralTimeframes("eurusd");
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsNotReadReason.SeveralTimeframes), result);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataAndSavesNothingWhenTheTimeframeIsNotAWholeMultipleOfTheTimeframeOfTheData()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(5));
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, "1m", null, null, "export", null));

		Assert.Equal(ExportBarsResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5)), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barStore.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsBarsNotSavedAndKeepsTheDataThereWhenThereIsDataAtTheOutputLocation()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.Store("export", [Bar3]);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotSaved(BarsNotSavedReason.AlreadyExists), result);
		Assert.Equal([Bar3], ReadSavedBars("export"));
	}

	[Theory]
	[InlineData(SaveBarsFailure.UnknownFormat, BarsNotSavedReason.UnknownFormat)]
	[InlineData(SaveBarsFailure.AlreadyExists, BarsNotSavedReason.AlreadyExists)]
	[InlineData(SaveBarsFailure.BarOutsidePeriod, BarsNotSavedReason.BarOutsidePeriod)]
	[InlineData(SaveBarsFailure.AmbiguousTime, BarsNotSavedReason.AmbiguousTime)]
	[InlineData(SaveBarsFailure.TimeframeMismatch, BarsNotSavedReason.TimeframeMismatch)]
	public void ReturnsBarsNotSavedWithWhyTheBarStoreDidNotSaveThem(SaveBarsFailure failure, BarsNotSavedReason reason)
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RefuseSaving("export", failure);
		ExportBarsUseCase useCase = new(barStoreCatalog);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", Format, null, null, null, "export", null));

		Assert.Equal(ExportBarsResult.BarsNotSaved(reason), result);
	}
}