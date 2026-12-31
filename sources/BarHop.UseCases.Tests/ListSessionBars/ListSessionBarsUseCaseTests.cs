using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ListSessionBars;

namespace DustInTheWind.BarHop.UseCases.Tests.ListSessionBars;

/// <summary>
/// The tests of <see cref="ListSessionBarsUseCase"/>, on the known sessions of the domain, with a fake bar store holding
/// bars of January 2026, when London's clock is on UTC: London runs from 08:00 to 16:30 UTC, and Europe to 17:00 UTC.
/// </summary>
public sealed class ListSessionBarsUseCaseTests
{
	private const string Format = "fake";

	private const string OtherFormat = "other";

	private readonly FakeBarStore barStore = new();

	private readonly FakeBarStore otherBarStore = new();

	private readonly BarStoreCatalog barStoreCatalog;

	public ListSessionBarsUseCaseTests()
	{
		barStoreCatalog = new BarStoreCatalog([new(Format, barStore), new(OtherFormat, otherBarStore)]);
	}

	[Fact]
	public void ListsTheBarsOfTheSessionsNamedInTheInput()
	{
		barStore.Store("eurusd",
		[
			CreateBar(Utc(2026, 1, 15, 8, 0), 1.1000m, 1.1010m, 1.0995m, 1.1005m),
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1005m, 1.1030m, 1.1000m, 1.1020m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1020m, 1.1025m, 1.0980m, 1.0990m)
		]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London"], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		SessionBarRow expectedSessionBar = new("London", Utc(2026, 1, 15, 8, 0), Utc(2026, 1, 15, 16, 30), 1.1000m, 1.1030m,
			1.0980m, 1.0990m, 3);
		Assert.Equal([expectedSessionBar], success.SessionBars);
	}

	[Fact]
	public void ListsEveryKnownSessionInTheOrderTheyStartThenEndWhenTheInputNamesNone()
	{
		barStore.Store("eurusd",
		[
			CreateBar(Utc(2026, 1, 15, 0, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 8, 30), 1.1001m, 1.1001m, 1.1001m, 1.1001m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1002m, 1.1002m, 1.1002m, 1.1002m),
			CreateBar(Utc(2026, 1, 15, 21, 30), 1.1003m, 1.1003m, 1.1003m, 1.1003m)
		]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "America", "New York"], success.SessionBars.Select(x => x.SessionName));
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], success.SessionNames);
	}

	[Fact]
	public void GivesTheNamesOfTheSessionsSelectedInTheOrderOfTheKnownSessionsWhetherOrNotTheyHaveBars()
	{
		barStore.Store("eurusd", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null,
			["new york", "London", "london"], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(["London", "New York"], success.SessionNames);
		Assert.Equal(["London"], success.SessionBars.Select(x => x.SessionName));
	}

	[Fact]
	public void ListsNoSessionWhenNoSessionHoldsABar()
	{
		barStore.Store("eurusd", [CreateBar(Utc(2026, 1, 15, 20, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London"], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Empty(success.SessionBars);
		Assert.Equal(["London"], success.SessionNames);
	}

	[Fact]
	public void AsksTheBarStoreForEveryBarOfTheLocationInTheInputWhenItGivesNoTimeInterval()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London"], null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barStore.Requests);
	}

	[Fact]
	public void ListsTheSessionsStartingFromTheStartTimeToBeforeTheEndTime()
	{
		barStore.Store("eurusd",
		[
			CreateBar(Utc(2026, 1, 14, 12, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m),
			CreateBar(Utc(2026, 1, 16, 12, 0), 1.1002m, 1.1002m, 1.1002m, 1.1002m)
		]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null,
			["London"], Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 16, 0, 0)));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal([Utc(2026, 1, 15, 8, 0)], success.SessionBars.Select(x => x.Start));
	}

	[Fact]
	public void ListsASessionStartingBeforeTheEndTimeWholeWithItsBarsAfterIt()
	{
		barStore.Store("eurusd",
		[
			CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1010m, 1.0990m, 1.1005m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1005m, 1.1020m, 1.1000m, 1.1015m)
		]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null,
			["London"], null, Utc(2026, 1, 15, 12, 0)));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		SessionBarRow expectedSessionBar = new("London", Utc(2026, 1, 15, 8, 0), Utc(2026, 1, 15, 16, 30), 1.1000m, 1.1020m,
			1.0990m, 1.1015m, 2);
		Assert.Equal([expectedSessionBar], success.SessionBars);
	}

	[Fact]
	public void LeavesOutASessionStartingBeforeTheStartTimeThoughSomeOfItsBarsAreAfterIt()
	{
		barStore.Store("eurusd",
		[
			CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m),
			CreateBar(Utc(2026, 1, 16, 9, 0), 1.1002m, 1.1002m, 1.1002m, 1.1002m)
		]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null,
			["London"], Utc(2026, 1, 15, 12, 0), null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal([Utc(2026, 1, 16, 8, 0)], success.SessionBars.Select(x => x.Start));
	}

	[Fact]
	public void AsksTheBarStoreFromTheStartTimeToTheLatestEndOfTheLastPeriodsStartingBeforeTheEndTime()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London", "Europe"],
			Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 15, 12, 0)));

		TimeInterval expectedInterval = new(Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 15, 17, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void AsksTheBarStoreToTheEndTimeWhenTheLastPeriodsStartingBeforeItEndBeforeIt()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London"], null, Utc(2026, 1, 15, 20, 0)));

		TimeInterval expectedInterval = new(null, Utc(2026, 1, 15, 20, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void AsksTheBarStoreFromTheStartTimeWithoutEndWhenTheInputGivesNoEndTime()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["London"], Utc(2026, 1, 15, 0, 0), null));

		TimeInterval expectedInterval = new(Utc(2026, 1, 15, 0, 0), null);
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void ReturnsSessionNotFoundWithTheUnknownAndTheKnownNamesWhenANameIsTheNameOfNoKnownSession()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null,
			["Sydney", "London", "Frankfurt"], null, null));

		ListSessionBarsResult.SessionNotFoundResult sessionNotFound = Assert.IsType<ListSessionBarsResult.SessionNotFoundResult>(result);
		Assert.Equal(["Sydney", "Frankfurt"], sessionNotFound.UnknownSessionNames);
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], sessionNotFound.KnownSessionNames);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenANameIsTheNameOfNoKnownSession()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, ["Sydney"], null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWithTheNameAndTheKnownNamesWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, "BTCUSD", null, [], null, null));

		ListSessionBarsResult.SymbolNotFoundResult symbolNotFound = Assert.IsType<ListSessionBarsResult.SymbolNotFoundResult>(result);
		Assert.Equal("BTCUSD", symbolNotFound.UnknownSymbolName);
		Assert.Equal(
			["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"],
			symbolNotFound.KnownSymbolNames);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, "BTCUSD", null, [], null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ListsTheSessionsInTheDataInTheFormatInTheInputIgnoringCase()
	{
		otherBarStore.Store("eurusd", [CreateBar(Utc(2026, 1, 15, 8, 0), 1.1000m, 1.1010m, 1.0995m, 1.1005m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", "OTHER", null, null, null, ["London"], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		SessionBarRow expectedSessionBar = new("London", Utc(2026, 1, 15, 8, 0), Utc(2026, 1, 15, 16, 30), 1.1000m, 1.1010m,
			1.0995m, 1.1005m, 1);
		Assert.Equal([expectedSessionBar], success.SessionBars);
	}

	[Fact]
	public void AsksOnlyTheBarStoreOfTheFormatInTheInput()
	{
		otherBarStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", OtherFormat, null, null, null, [], null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], otherBarStore.Requests);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWithTheFormatAndTheKnownFormatsWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", "metatrader", null, null, null, [], null, null));

		ListSessionBarsResult.FormatNotFoundResult formatNotFound =
			Assert.IsType<ListSessionBarsResult.FormatNotFoundResult>(result);
		Assert.Equal("metatrader", formatNotFound.UnknownFormat);
		Assert.Equal([Format, OtherFormat], formatNotFound.KnownFormats);
	}

	[Fact]
	public void DoesNotAskAnyBarStoreWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", "metatrader", null, null, null, [], null, null));

		Assert.Empty(barStore.Requests);
		Assert.Empty(otherBarStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWhenNoBarStoreHasTheFormatEither()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", "metatrader", null, "BTCUSD", null, [], null, null));

		Assert.IsType<ListSessionBarsResult.SymbolNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenTheEndTimeIsNotAfterTheStartTimeEither()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsInput input = new("eurusd", "metatrader", null, null, null, [], Utc(2026, 1, 16, 0, 0), Utc(2026, 1, 15, 0, 0));
		ListSessionBarsResult result = useCase.Execute(input);

		Assert.IsType<ListSessionBarsResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void AsksTheBarStoreOnTheClockOfTheTimeZoneInTheInput()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, "America/New_York", null, null, [], null, null));

		DataConventions newYorkClock = new(TimeZoneInfo.FindSystemTimeZoneById("America/New_York"));
		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded, newYorkClock)], barStore.Requests);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWithTheIdWhenNoTimeZoneHasTheIdInTheInput()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsInput input = new("eurusd", Format, "Mars/Olympus", null, null, [], null, null);
		ListSessionBarsResult result = useCase.Execute(input);

		Assert.Equal(ListSessionBarsResult.TimeZoneNotFound("Mars/Olympus"), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoTimeZoneHasTheId()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, "Mars/Olympus", null, null, [], null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenNoTimeZoneHasTheIdEither()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsInput input = new("eurusd", "metatrader", "Mars/Olympus", null, null, [], null, null);
		ListSessionBarsResult result = useCase.Execute(input);

		Assert.IsType<ListSessionBarsResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWhenTheEndTimeIsNotAfterTheStartTimeEither()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsInput input = new("eurusd", Format, "Mars/Olympus", null, null, [], Utc(2026, 1, 16, 0, 0), Utc(2026, 1, 15, 0, 0));
		ListSessionBarsResult result = useCase.Execute(input);

		Assert.IsType<ListSessionBarsResult.TimeZoneNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataOnTheClockInTheInput()
	{
		barStore.Store("eurusd", []);
		barStore.RefuseClocks("eurusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsInput input = new("eurusd", Format, "Europe/London", null, null, [], null, null);
		ListSessionBarsResult result = useCase.Execute(input);

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.UnsupportedClock), result);
	}

	[Fact]
	public void AsksTheBarStoreWithTheTickSizeInTheInput()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, 0.0001m, [], null, null));

		BarsRequest request = Assert.Single(barStore.Requests);
		Assert.Equal(0.0001m, request.Conventions.TickSize);
	}

	[Fact]
	public void ReturnsInvalidTickSizeWhenTheTickSizeIsNotPositive()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, 0m, [], null, null));

		Assert.Equal(ListSessionBarsResult.InvalidTickSize(), result);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTickSizeWhenTheEndTimeIsNotAfterTheStartTimeEither()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, 0m, [],
			Utc(2026, 1, 16, 0, 0), Utc(2026, 1, 15, 0, 0)));

		Assert.Equal(ListSessionBarsResult.InvalidTickSize(), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataWithoutAClock()
	{
		barStore.Store("eurusd", []);
		barStore.RequireClock("eurusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.ClockRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithoutATickSize()
	{
		barStore.Store("eurusd", []);
		barStore.RequireTickSize("eurusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithASymbolButWithoutATickSize()
	{
		barStore.Store("xauusd", []);
		barStore.RequireTickSize("xauusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("xauusd", Format, null, "XAUUSD", null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [],
			Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 15, 0, 0)));

		Assert.Equal(ListSessionBarsResult.InvalidTimeInterval(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheEndTimeIsBeforeTheStartTime()
	{
		barStore.Store("eurusd", []);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [], Utc(2026, 1, 16, 0, 0), Utc(2026, 1, 15, 0, 0)));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("missing", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barStore.StoreUnknownFormat("notes");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("notes", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralInstruments()
	{
		barStore.StoreSeveralInstruments("forex");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("forex", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.SeveralInstruments), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralTimeframes()
	{
		barStore.StoreSeveralTimeframes("eurusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("eurusd", Format, null, null, null, [], null, null));

		Assert.Equal(ListSessionBarsResult.BarsNotRead(BarsNotReadReason.SeveralTimeframes), result);
	}

	[Fact]
	public void GivesTheNameOfTheKnownSymbolOfTheInstrumentTheDataNamesIgnoringCase()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "xauusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesTheNameTheDataGivesAnInstrumentThatIsNoKnownSymbol()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "gbpjpy");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("gbpjpy", success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoInstrumentWhenTheDataNamesNone()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Null(success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheInputNamesNoSymbol()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "gbpusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheNameOfTheSymbolTheInputNamesIgnoringCaseWhenTheDataNamesNoInstrument()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, "xauusd", null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverTheKnownSymbolOfTheInstrumentTheDataNames()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "usdjpy");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, "EURUSD", null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("USDJPY", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverAnInstrumentTheDataNamesThatIsNoKnownSymbol()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "gbpjpy");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, "EURUSD", null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("gbpjpy", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheDataNamesTheSymbolTheInputNamesIgnoringCase()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "eurusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, "EURUSD", null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.Null(success.OverriddenInstrument);
	}

	private static BarDto CreateBar(DateTime time, decimal open, decimal high, decimal low, decimal close)
	{
		return new BarDto(time, open, high, low, close, null, null, null);
	}

	private static DateTime Utc(int year, int month, int day, int hour, int minute)
	{
		return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReports()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "xauusd", null, 0.001m);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(3, success.PriceDecimals);
	}

	[Fact]
	public void GivesNoPriceDecimalsWhenTheDataReportsNoTickSize()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "xauusd");
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Null(success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReportsWhateverTheSymbolTheInputNames()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "eurusd", null, 0.00001m);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, "XAUUSD", null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(5, success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputOverTheOneTheDataReports()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "eurusd", null, 0.00001m);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, 0.0001m, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(4, success.PriceDecimals);
		Assert.Equal(0.00001m, success.OverriddenTickSize);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputForDataReportingNone()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)]);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, 0.01m, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Equal(2, success.PriceDecimals);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheDataReportsTheTickSizeInTheInput()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "eurusd", null, 0.00001m);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, 0.000010m, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheInputGivesNone()
	{
		barStore.Store("data", [CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m)], "eurusd", null, 0.00001m);
		ListSessionBarsUseCase useCase = new(barStoreCatalog);

		ListSessionBarsResult result = useCase.Execute(new ListSessionBarsInput("data", Format, null, null, null, [], null, null));

		ListSessionBarsResult.SuccessResult success = Assert.IsType<ListSessionBarsResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}
}