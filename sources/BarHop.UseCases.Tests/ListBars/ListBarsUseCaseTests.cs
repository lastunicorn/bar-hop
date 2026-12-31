using System.Globalization;
using DustInTheWind.BarHop.Domain.Clocks;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.UseCases.Tests.ListBars;

/// <summary>
/// The tests of <see cref="ListBarsUseCase"/>, with a fake bar store.
/// </summary>
public sealed class ListBarsUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 7, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m);

	private const string Format = "fake";

	private const string OtherFormat = "other";

	private readonly FakeBarStore barStore = new();

	private readonly FakeBarStore otherBarStore = new();

	private readonly BarStoreCatalog barStoreCatalog;

	public ListBarsUseCaseTests()
	{
		barStoreCatalog = new BarStoreCatalog([new(Format, barStore), new(OtherFormat, otherBarStore)]);
	}

	[Fact]
	public void ListsTheBarsOfTheDataAtTheLocation()
	{
		barStore.Store("eurusd", [Bar1, Bar2]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarStoreForEveryBarOfTheLocationInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barStore.Requests);
	}

	[Fact]
	public void ListsTheBarsFromTheStartTimeToBeforeTheEndTime()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, Bar2.Time, Bar3.Time));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarStoreForTheTimeIntervalInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, Bar2.Time, Bar3.Time));

		Assert.Equal([new BarsRequest("eurusd", new TimeInterval(Bar2.Time, Bar3.Time))], barStore.Requests);
	}

	[Fact]
	public void ResamplesTheBarsToTheTimeframeInTheInput()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "5m", null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10035m, 1.09990m, 1.10030m, null, null, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void ListsTheResampledBarsStartingWithinTheTimeIntervalEachOneWhole()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		// The 00:00 bar starts before 00:01, so it is not listed, even though Bar2 is within the interval, while the
		// 00:05 bar is made of Bar3, even though Bar3 is after 00:06.
		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "5m",
			new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 6, 0)));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarStoreForTheTimeIntervalRoundedUpToTheStartsOfThePeriodsOfTheTimeframe()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "5m",
			new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 8, 0)));

		TimeInterval expectedInterval = new(new DateTime(2026, 1, 5, 0, 5, 0), new DateTime(2026, 1, 5, 0, 10, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWithTheNameAndTheKnownNamesWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, "BTCUSD", null, null, null, null));

		ListBarsResult.SymbolNotFoundResult symbolNotFound = Assert.IsType<ListBarsResult.SymbolNotFoundResult>(result);
		Assert.Equal("BTCUSD", symbolNotFound.UnknownSymbolName);
		Assert.Equal(
			["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"],
			symbolNotFound.KnownSymbolNames);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, "BTCUSD", null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ListsTheBarsOfTheDataInTheFormatInTheInputIgnoringCase()
	{
		otherBarStore.Store("eurusd", [Bar2]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "OTHER", null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksOnlyTheBarStoreOfTheFormatInTheInput()
	{
		otherBarStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", OtherFormat, null, null, null, null, null, null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], otherBarStore.Requests);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWithTheFormatAndTheKnownFormatsWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "metatrader", null, null, null, null, null, null, null));

		ListBarsResult.FormatNotFoundResult formatNotFound = Assert.IsType<ListBarsResult.FormatNotFoundResult>(result);
		Assert.Equal("metatrader", formatNotFound.UnknownFormat);
		Assert.Equal([Format, OtherFormat], formatNotFound.KnownFormats);
	}

	[Fact]
	public void DoesNotAskAnyBarStoreWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", "metatrader", null, null, null, null, null, null, null));

		Assert.Empty(barStore.Requests);
		Assert.Empty(otherBarStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWhenNoBarStoreHasTheFormatEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "metatrader", null, null, "BTCUSD", null, null, null, null));

		Assert.IsType<ListBarsResult.SymbolNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenTheTimeframeIsNotOneEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "metatrader", null, null, null, null, "7m", null, null));

		Assert.IsType<ListBarsResult.FormatNotFoundResult>(result);
	}

	[Theory]
	[InlineData("America/New_York")]
	[InlineData("america/new_york")]
	public void AsksTheBarStoreOnTheClockOfTheTimeZoneInTheInputIgnoringCase(string timeZone)
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, timeZone, null, null, null, null, null, null));

		DataConventions newYorkClock = new(TimeZoneInfo.FindSystemTimeZoneById("America/New_York"));
		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded, newYorkClock)], barStore.Requests);
	}

	[Theory]
	[InlineData("ny-close")]
	[InlineData("NY-CLOSE")]
	public void AsksTheBarStoreOnNewYorkCloseTimeForNyCloseIgnoringCase(string timeZone)
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, timeZone, null, null, null, null, null, null));

		BarsRequest request = Assert.Single(barStore.Requests);
		Assert.Same(KnownClocks.NewYorkClose, request.Conventions.Clock);
	}

	[Fact]
	public void AsksTheBarStoreOnAClockAtTheOffsetFromUtcInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, "UTC+2", null, null, null, null, null, null));

		BarsRequest request = Assert.Single(barStore.Requests);
		Assert.Equal("UTC+02:00", request.Conventions.Clock?.Id);
		Assert.Equal(TimeSpan.FromHours(2), request.Conventions.Clock?.BaseUtcOffset);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWithTheIdWhenNoTimeZoneHasTheIdInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, "Mars/Olympus", null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.TimeZoneNotFound("Mars/Olympus"), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoTimeZoneHasTheId()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, "Mars/Olympus", null, null, null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenNoTimeZoneHasTheIdEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "metatrader", "Mars/Olympus", null, null, null, null, null, null));

		Assert.IsType<ListBarsResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWhenTheTimeframeIsNotOneEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, "Mars/Olympus", null, null, null, "7m", null, null));

		Assert.IsType<ListBarsResult.TimeZoneNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataOnTheClockInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RefuseClocks("eurusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, "Europe/London", null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.UnsupportedClock), result);
	}

	[Fact]
	public void AsksTheBarStoreWithTheTickSizeInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, 0.01m, null, null, null));

		DataConventions conventions = DataConventions.None with { TickSize = 0.01m };
		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded, conventions)], barStore.Requests);
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-0.00001")]
	public void ReturnsInvalidTickSizeWhenTheTickSizeIsNotPositive(string tickSize)
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null,
			decimal.Parse(tickSize, CultureInfo.InvariantCulture), null, null, null));

		Assert.Equal(ListBarsResult.InvalidTickSize(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheTickSizeIsNotPositive()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, 0m, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWhenTheTickSizeIsNotPositiveEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, "Mars/Olympus", null, null, 0m, null, null, null));

		Assert.IsType<ListBarsResult.TimeZoneNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsInvalidTickSizeWhenTheTimeframeIsNotOneEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, 0m, "7m", null, null));

		Assert.Equal(ListBarsResult.InvalidTickSize(), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataWithoutAClock()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RequireClock("eurusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.ClockRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithoutATickSize()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RequireTickSize("eurusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithASymbolButWithoutATickSize()
	{
		barStore.Store("xauusd", [Bar1]);
		barStore.RequireTickSize("xauusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("xauusd", Format, null, null, "XAUUSD", null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsInvalidTimeframeWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "7m", null, null));

		Assert.Equal(ListBarsResult.InvalidTimeframe(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "5x", null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, Bar2.Time, Bar2.Time));

		Assert.Equal(ListBarsResult.InvalidTimeInterval(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheEndTimeIsBeforeTheStartTime()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, Bar3.Time, Bar2.Time));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("missing", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barStore.StoreUnknownFormat("notes");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("notes", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralInstruments()
	{
		barStore.StoreSeveralInstruments("forex");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("forex", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.SeveralInstruments), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralTimeframes()
	{
		barStore.StoreSeveralTimeframes("eurusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsNotReadReason.SeveralTimeframes), result);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWhenTheTimeframeIsNotAWholeMultipleOfTheTimeframeOfTheData()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(5));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "1m", null, null));

		Assert.Equal(ListBarsResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, null), result);
	}

	[Fact]
	public void ResamplesTheBarsToAWholeMultipleOfTheTimeframeOfTheData()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(1));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "5m", null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		DateTime[] expectedTimes = [new DateTime(2026, 1, 5, 0, 0, 0), new DateTime(2026, 1, 5, 0, 5, 0)];
		Assert.Equal(expectedTimes, success.Bars.Select(x => x.Time));
	}

	[Fact]
	public void ResamplesTheBarsOfDataNamingNoTimeframeToAnyTimeframe()
	{
		barStore.Store("eurusd", [Bar1, Bar3]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		// Bar1 and Bar3 are 7 minutes apart, yet nothing tells the data's bars are longer than one minute.
		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, null, null, null, "1m", null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal([Bar1.Time, Bar3.Time], success.Bars.Select(x => x.Time));
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWhenTheTimeframeIsNotAWholeMultipleOfTheTimeframeInTheInputOfDataNamingNone()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "5m", null, null, "1m", null, null));

		Assert.Equal(ListBarsResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, null), result);
	}

	[Fact]
	public void ResamplesTheBarsOfDataNamingNoTimeframeToAWholeMultipleOfTheTimeframeInTheInput()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "1m", null, null, "5m", null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		DateTime[] expectedTimes = [new DateTime(2026, 1, 5, 0, 0, 0), new DateTime(2026, 1, 5, 0, 5, 0)];
		Assert.Equal(expectedTimes, success.Bars.Select(x => x.Time));
	}

	[Fact]
	public void ListsTheBarsOfDataNamingTheTimeframeInTheInput()
	{
		barStore.Store("eurusd", [Bar1, Bar2], null, TimeSpan.FromMinutes(1));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "1m", null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal([Bar1.Time, Bar2.Time], success.Bars.Select(x => x.Time));
		Assert.Null(success.OverriddenDataTimeframe);
	}

	[Fact]
	public void GivesNoOverriddenTimeframeForDataNamingNone()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "1m", null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenDataTimeframe);
	}

	[Fact]
	public void ResamplesTheBarsAsBarsOfTheTimeframeInTheInputWhenTheDataNamesAnother()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(5));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "1m", null, null, "2m", null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		DateTime[] expectedTimes = [new DateTime(2026, 1, 5, 0, 0, 0), new DateTime(2026, 1, 5, 0, 6, 0)];
		Assert.Equal(expectedTimes, success.Bars.Select(x => x.Time));
		Assert.Equal(TimeSpan.FromMinutes(5), success.OverriddenDataTimeframe);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfTheTimeframeInTheInputWithTheOneTheDataNamesWhenItOverridesIt()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(1));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "5m", null, null, "1m", null, null));

		Assert.Equal(ListBarsResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(1), null), result);
	}

	[Fact]
	public void ReturnsInvalidDataTimeframeWhenTheTimeframeOfTheDataIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "7m", null, null, null, null, null));

		Assert.Equal(ListBarsResult.InvalidDataTimeframe(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheTimeframeOfTheDataIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListBarsInput("eurusd", Format, null, "1x", null, null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeframeWhenTheTimeframeOfTheDataIsNotOneEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "7m", null, null, "7m", null, null));

		Assert.Equal(ListBarsResult.InvalidTimeframe(), result);
	}

	[Fact]
	public void ReturnsInvalidDataTimeframeWhenTheEndTimeIsNotAfterTheStartTimeEither()
	{
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", Format, null, "7m", null, null, null, Bar2.Time, Bar2.Time));

		Assert.Equal(ListBarsResult.InvalidDataTimeframe(), result);
	}

	[Fact]
	public void GivesTheNameOfTheKnownSymbolOfTheInstrumentTheDataNamesIgnoringCase()
	{
		barStore.Store("data", [Bar1], "xauusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesTheNameTheDataGivesAnInstrumentThatIsNoKnownSymbol()
	{
		barStore.Store("data", [Bar1], "gbpjpy");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("gbpjpy", success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoInstrumentWhenTheDataNamesNone()
	{
		barStore.Store("data", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheInputNamesNoSymbol()
	{
		barStore.Store("data", [Bar1], "gbpusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheNameOfTheSymbolTheInputNamesIgnoringCaseWhenTheDataNamesNoInstrument()
	{
		barStore.Store("data", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, "xauusd", null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverTheKnownSymbolOfTheInstrumentTheDataNames()
	{
		barStore.Store("data", [Bar1], "usdjpy");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, "EURUSD", null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("USDJPY", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverAnInstrumentTheDataNamesThatIsNoKnownSymbol()
	{
		barStore.Store("data", [Bar1], "gbpjpy");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, "EURUSD", null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("gbpjpy", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheDataNamesTheSymbolTheInputNamesIgnoringCase()
	{
		barStore.Store("data", [Bar1], "eurusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, "EURUSD", null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.Null(success.OverriddenInstrument);
	}

	[Theory]
	[InlineData("0.00001", 5)]
	[InlineData("0.001", 3)]
	[InlineData("0.25", 2)]
	[InlineData("1", 0)]
	[InlineData("5", 0)]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReports(string tickSize, int expectedDecimals)
	{
		barStore.Store("data", [Bar1], null, null, decimal.Parse(tickSize, CultureInfo.InvariantCulture));
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal(expectedDecimals, success.PriceDecimals);
	}

	[Fact]
	public void IgnoresTheTrailingZerosOfTheTickSizeTheDataReports()
	{
		barStore.Store("data", [Bar1], null, null, 0.000010m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal(5, success.PriceDecimals);
	}

	[Fact]
	public void GivesNoPriceDecimalsWhenTheDataReportsNoTickSize()
	{
		barStore.Store("data", [Bar1], "xauusd");
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReportsWhateverTheSymbolTheInputNames()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, "XAUUSD", null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal(5, success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputOverTheOneTheDataReports()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, 0.0001m, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal(4, success.PriceDecimals);
		Assert.Equal(0.00001m, success.OverriddenTickSize);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputForDataReportingNone()
	{
		barStore.Store("data", [Bar1]);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, 0.01m, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Equal(2, success.PriceDecimals);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheDataReportsTheTickSizeInTheInput()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, 0.000010m, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheInputGivesNone()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, null, null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWithTheTickSizeTheDataReportsWhenTheOneInTheInputOverridesIt()
	{
		barStore.Store("data", [Bar1], "eurusd", TimeSpan.FromMinutes(5), 0.00001m);
		ListBarsUseCase useCase = new(barStoreCatalog);

		ListBarsResult result = useCase.Execute(new ListBarsInput("data", Format, null, null, null, 0.0001m, "1m", null, null));

		Assert.Equal(ListBarsResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, 0.00001m), result);
	}
}