using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Domain.Strategies;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.UseCases.Tests.RunBacktest;

/// <summary>
/// The tests of <see cref="RunBacktestUseCase"/>, with a fake bar store and a factory of the test strategies.
/// </summary>
public sealed class RunBacktestUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 2, 0), 1.10030m, 1.10040m, 1.10015m, 1.10020m, null, null, null);

	private static readonly BarDto Bar4 = new(new DateTime(2026, 1, 5, 0, 3, 0), 1.10020m, 1.10050m, 1.10020m, 1.10045m, null, null, null);

	private static readonly BarDto Bar5 = new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10045m, 1.10060m, 1.10040m, 1.10055m, null, null, null);

	private static readonly BarDto Bar6 = new(new DateTime(2026, 1, 5, 0, 7, 0), 1.10055m, 1.10070m, 1.10050m, 1.10065m, null, null, null);

	/// <summary>
	/// A bar after <see cref="Bar1"/> that reaches neither level of <see cref="LongWithLevelsAfterFirstBarStrategy"/>.
	/// </summary>
	private static readonly BarDto QuietBar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10020m, 1.10005m, 1.10015m, null, null, null);

	/// <summary>
	/// A bar after <see cref="Bar1"/> that reaches both levels of <see cref="LongWithLevelsAfterFirstBarStrategy"/>.
	/// </summary>
	private static readonly BarDto WideBar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10050m, 1.09980m, 1.10020m, null, null, null);

	/// <summary>
	/// A bar after <see cref="Bar1"/> that opens below the stop loss of <see cref="LongWithLevelsAfterFirstBarStrategy"/>.
	/// </summary>
	private static readonly BarDto GapBar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.09995m, 1.10000m, 1.09990m, 1.09995m, null, null, null);

	private readonly PluginFactory<IStrategy> strategyFactory = new([typeof(IdleStrategy), typeof(LongAfterFirstBarStrategy),
		typeof(LongWithLevelsAfterFirstBarStrategy)]);

	private const string Format = "fake";

	private const string OtherFormat = "other";

	private readonly FakeBarStore barStore = new();

	private readonly FakeBarStore otherBarStore = new();

	private readonly BarStoreCatalog barStoreCatalog;

	public RunBacktestUseCaseTests()
	{
		barStoreCatalog = new BarStoreCatalog([new(Format, barStore), new(OtherFormat, otherBarStore)]);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsOfTheDataAtTheLocation()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, null, null, null));

		// Opened at the open of the second bar, and closed at the close of the last one, since it was still open.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, null, null,
			new DateTime(2026, 1, 5, 0, 2, 0), 1.10020m, PositionRowOutcome.EndOfData, 0.00010m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void GivesTheLevelsOfEachPositionAndHowItEnded()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null));

		// The high of Bar2, the bar it is opened on, reaches the take profit.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10000m,
			1.10030m, new DateTime(2026, 1, 5, 0, 1, 0), 1.10030m, PositionRowOutcome.TakeProfitHit, 0.00020m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void GivesAPositionClosedAtItsTimeLimitAsTimeLimitReached()
	{
		barStore.Store("eurusd", [Bar1, QuietBar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow position = Assert.Single(success.Positions);
		Assert.Equal(PositionRowOutcome.TimeLimitReached, position.Outcome);
		Assert.Equal(Bar3.Time, position.CloseTime);
		Assert.Equal(Bar3.Open, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionAsAmbiguousAtNoPriceByDefaultWhenABarReachesBothItsLevels()
	{
		barStore.Store("eurusd", [Bar1, WideBar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow position = Assert.Single(success.Positions);
		Assert.Equal(PositionRowOutcome.Ambiguous, position.Outcome);
		Assert.Equal(WideBar2.Time, position.CloseTime);
		Assert.Null(position.ClosePrice);
		Assert.Null(position.Profit);
	}

	[Fact]
	public void ClosesAPositionAtItsStopLossWhenABarReachesBothItsLevelsAndTheInputAssumesIt()
	{
		barStore.Store("eurusd", [Bar1, WideBar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null, AmbiguityHandling.AssumeStopLoss));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow position = Assert.Single(success.Positions);
		Assert.Equal(PositionRowOutcome.StopLossHit, position.Outcome);
		Assert.Equal(LongWithLevelsAfterFirstBarStrategy.StopLoss, position.ClosePrice);
	}

	[Fact]
	public void ClosesAPositionAtItsTakeProfitWhenABarReachesBothItsLevelsAndTheInputAssumesIt()
	{
		barStore.Store("eurusd", [Bar1, WideBar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null, AmbiguityHandling.AssumeTakeProfit));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow position = Assert.Single(success.Positions);
		Assert.Equal(PositionRowOutcome.TakeProfitHit, position.Outcome);
		Assert.Equal(LongWithLevelsAfterFirstBarStrategy.TakeProfit, position.ClosePrice);
	}

	[Fact]
	public void GivesThePositionsNotOpenedSinceTheOpenTheyWereToBeFilledAtWasPastALevel()
	{
		barStore.Store("eurusd", [Bar1, GapBar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-with-levels-after-first-bar", "eurusd",
			Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Empty(success.Positions);
		SkippedOpeningRow expectedSkippedOpening = new(PositionSide.Long, GapBar2.Time, GapBar2.Open,
			LongWithLevelsAfterFirstBarStrategy.StopLoss, LongWithLevelsAfterFirstBarStrategy.TakeProfit);
		Assert.Equal([expectedSkippedOpening], success.SkippedOpenings);
	}

	[Fact]
	public void GivesNoPositionsNotOpenedWhenEachOneWasOpened()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Empty(success.SkippedOpenings);
	}

	[Fact]
	public void AsksTheBarStoreForEveryBarOfTheLocationInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barStore.Requests);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsFromTheStartTimeToBeforeTheEndTime()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3, Bar4]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, null, Bar2.Time, Bar4.Time));

		// Bar2 being the first bar, the position is opened at the open of Bar3, and Bar3 being the last, it is closed at
		// the close of Bar3, rather than at that of Bar4.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 2, 0), 1.10030m, null, null,
			new DateTime(2026, 1, 5, 0, 2, 0), 1.10020m, PositionRowOutcome.EndOfData, -0.00010m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void AsksTheBarStoreForTheTimeIntervalInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, Bar2.Time, Bar4.Time));

		Assert.Equal([new BarsRequest("eurusd", new TimeInterval(Bar2.Time, Bar4.Time))], barStore.Requests);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsResampledToTheTimeframeInTheInput()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar5, Bar6]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, "5m", null, null));

		// Bar1 and Bar2 make the first 5m bar, so the position is opened at the open of the second, that of Bar5, rather
		// than at that of Bar2, and closed at its close, that of Bar6.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 5, 0), 1.10045m, null, null,
			new DateTime(2026, 1, 5, 0, 5, 0), 1.10065m, PositionRowOutcome.EndOfData, 0.00020m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheResampledBarsStartingWithinTheTimeIntervalEachOneWhole()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar5, Bar6]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, "5m", new DateTime(2026, 1, 5, 0, 0, 0), new DateTime(2026, 1, 5, 0, 6, 0)));

		// The 00:05 bar starts before 00:06, so it is made of Bar5 and Bar6, and the position is closed at the close of
		// Bar6, even though Bar6 starts after the end time.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 5, 0), 1.10045m, null, null,
			new DateTime(2026, 1, 5, 0, 5, 0), 1.10065m, PositionRowOutcome.EndOfData, 0.00020m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void AsksTheBarStoreForTheTimeIntervalRoundedUpToTheStartsOfThePeriodsOfTheTimeframe()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, "5m",
			new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 8, 0)));

		TimeInterval expectedInterval = new(new DateTime(2026, 1, 5, 0, 5, 0), new DateTime(2026, 1, 5, 0, 10, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barStore.Requests);
	}

	[Fact]
	public void ReturnsStrategyNotFoundWithTheKnownNamesWhenNoStrategyHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("unknown", "eurusd", Format, null, null, null, null, null, null, null));

		RunBacktestResult.StrategyNotFoundResult strategyNotFound = Assert.IsType<RunBacktestResult.StrategyNotFoundResult>(result);
		Assert.Equal(["idle", "long-after-first-bar", "long-with-levels-after-first-bar"], strategyNotFound.KnownStrategyNames);
	}

	[Fact]
	public void DoesNotAskForTheBarsWhenNoStrategyHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("unknown", "eurusd", Format, null, null, null, null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWithTheNameAndTheKnownNamesWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, "BTCUSD", null, null, null, null));

		RunBacktestResult.SymbolNotFoundResult symbolNotFound = Assert.IsType<RunBacktestResult.SymbolNotFoundResult>(result);
		Assert.Equal("BTCUSD", symbolNotFound.UnknownSymbolName);
		Assert.Equal(
			["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"],
			symbolNotFound.KnownSymbolNames);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoKnownSymbolHasTheName()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, "BTCUSD", null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsOfTheDataInTheFormatInTheInputIgnoringCase()
	{
		otherBarStore.Store("eurusd", [Bar1, Bar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestInput input = new("long-after-first-bar", "eurusd", "OTHER", null, null, null, null, null, null, null);
		RunBacktestResult result = useCase.Execute(input);

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(PositionSide.Long, new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, null, null,
			new DateTime(2026, 1, 5, 0, 2, 0), 1.10020m, PositionRowOutcome.EndOfData, 0.00010m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void AsksOnlyTheBarStoreOfTheFormatInTheInput()
	{
		otherBarStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", OtherFormat, null, null, null, null, null, null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], otherBarStore.Requests);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWithTheFormatAndTheKnownFormatsWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", "metatrader", null, null, null, null, null, null, null));

		RunBacktestResult.FormatNotFoundResult formatNotFound = Assert.IsType<RunBacktestResult.FormatNotFoundResult>(result);
		Assert.Equal("metatrader", formatNotFound.UnknownFormat);
		Assert.Equal([Format, OtherFormat], formatNotFound.KnownFormats);
	}

	[Fact]
	public void DoesNotAskAnyBarStoreWhenNoBarStoreHasTheFormat()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", "metatrader", null, null, null, null, null, null, null));

		Assert.Empty(barStore.Requests);
		Assert.Empty(otherBarStore.Requests);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWhenNoBarStoreHasTheFormatEither()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", "metatrader", null, null,
			"BTCUSD", null, null, null, null));

		Assert.IsType<RunBacktestResult.SymbolNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenTheTimeframeIsNotOneEither()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", "metatrader", null, null, null, null, "7m", null, null));

		Assert.IsType<RunBacktestResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void AsksTheBarStoreOnTheClockOfTheTimeZoneInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, "America/New_York", null, null, null, null, null, null));

		DataConventions newYorkClock = new(TimeZoneInfo.FindSystemTimeZoneById("America/New_York"));
		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded, newYorkClock)], barStore.Requests);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWithTheIdWhenNoTimeZoneHasTheIdInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestInput input = new("idle", "eurusd", Format, "Mars/Olympus", null, null, null, null, null, null);
		RunBacktestResult result = useCase.Execute(input);

		Assert.Equal(RunBacktestResult.TimeZoneNotFound("Mars/Olympus"), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenNoTimeZoneHasTheId()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, "Mars/Olympus", null, null, null, null, null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsFormatNotFoundWhenNoTimeZoneHasTheIdEither()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestInput input = new("idle", "eurusd", "metatrader", "Mars/Olympus", null, null, null, null, null, null);
		RunBacktestResult result = useCase.Execute(input);

		Assert.IsType<RunBacktestResult.FormatNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWhenTheTimeframeIsNotOneEither()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestInput input = new("idle", "eurusd", Format, "Mars/Olympus", null, null, null, "7m", null, null);
		RunBacktestResult result = useCase.Execute(input);

		Assert.IsType<RunBacktestResult.TimeZoneNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataOnTheClockInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RefuseClocks("eurusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestInput input = new("idle", "eurusd", Format, "Europe/London", null, null, null, null, null, null);
		RunBacktestResult result = useCase.Execute(input);

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.UnsupportedClock), result);
	}

	[Fact]
	public void AsksTheBarStoreWithTheTickSizeInTheInput()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, 0.0001m, null, null, null));

		BarsRequest request = Assert.Single(barStore.Requests);
		Assert.Equal(0.0001m, request.Conventions.TickSize);
	}

	[Fact]
	public void ReturnsInvalidTickSizeWhenTheTickSizeIsNotPositive()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, -0.00001m, null,
			null, null));

		Assert.Equal(RunBacktestResult.InvalidTickSize(), result);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheBarStoreDoesNotReadTheDataWithoutAClock()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RequireClock("eurusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.ClockRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithoutATickSize()
	{
		barStore.Store("eurusd", [Bar1]);
		barStore.RequireTickSize("eurusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataCountsItsSpreadsInPointsWithASymbolButWithoutATickSize()
	{
		barStore.Store("xauusd", [Bar1]);
		barStore.RequireTickSize("xauusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "xauusd", Format, null, null, "XAUUSD", null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.TickSizeRequired), result);
	}

	[Fact]
	public void ReturnsSymbolNotFoundWhenTheTimeframeIsNotOneEither()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, "BTCUSD", null, "7m", null, null));

		Assert.IsType<RunBacktestResult.SymbolNotFoundResult>(result);
	}

	[Fact]
	public void ReturnsInvalidTimeframeWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, "7m", null, null));

		Assert.Equal(RunBacktestResult.InvalidTimeframe(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheTimeframeIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, "5x", null, null));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeframeWhenTheEndTimeIsNotAfterTheStartTimeEither()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null,
			null, "7m", Bar3.Time, Bar2.Time));

		Assert.Equal(RunBacktestResult.InvalidTimeframe(), result);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null,
			null, null, Bar2.Time, Bar2.Time));

		Assert.Equal(RunBacktestResult.InvalidTimeInterval(), result);
	}

	[Fact]
	public void DoesNotAskTheBarStoreWhenTheEndTimeIsBeforeTheStartTime()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, Bar3.Time, Bar2.Time));

		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "missing", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barStore.StoreUnknownFormat("notes");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "notes", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralInstruments()
	{
		barStore.StoreSeveralInstruments("forex");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "forex", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.SeveralInstruments), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsOfSeveralTimeframes()
	{
		barStore.StoreSeveralTimeframes("eurusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, null, null, null));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsNotReadReason.SeveralTimeframes), result);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWhenTheTimeframeIsNotAWholeMultipleOfTheTimeframeOfTheData()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(5));
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, null, null, null, "1m", null, null));

		Assert.Equal(RunBacktestResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, null), result);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsResampledToAWholeMultipleOfTheTimeframeOfTheData()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar5, Bar6], null, TimeSpan.FromMinutes(1));
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			null, null, null, "5m", null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal([new DateTime(2026, 1, 5, 0, 5, 0)], success.Positions.Select(x => x.OpenTime));
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWhenTheTimeframeIsNotAWholeMultipleOfTheTimeframeInTheInputOfDataNamingNone()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, "5m", null, null, "1m", null, null));

		Assert.Equal(RunBacktestResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, null), result);
	}

	[Fact]
	public void BacktestsTheStrategyOnTheBarsResampledAsBarsOfTheTimeframeInTheInputWhenTheDataNamesAnother()
	{
		barStore.Store("eurusd", [Bar1, Bar2, Bar3], null, TimeSpan.FromMinutes(5));
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd", Format, null,
			"1m", null, null, "2m", null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal([new DateTime(2026, 1, 5, 0, 2, 0)], success.Positions.Select(x => x.OpenTime));
		Assert.Equal(TimeSpan.FromMinutes(5), success.OverriddenDataTimeframe);
	}

	[Fact]
	public void GivesNoOverriddenTimeframeWhenTheDataNamesTheOneInTheInput()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(1));
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, "1m", null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.OverriddenDataTimeframe);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfTheTimeframeInTheInputWithTheOneTheDataNamesWhenItOverridesIt()
	{
		barStore.Store("eurusd", [Bar1], null, TimeSpan.FromMinutes(1));
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, "5m", null, null, "1m", null, null));

		Assert.Equal(RunBacktestResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(1), null), result);
	}

	[Fact]
	public void ReturnsInvalidDataTimeframeWhenTheTimeframeOfTheDataIsNotOne()
	{
		barStore.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "eurusd", Format, null, "7m", null, null, null, null, null));

		Assert.Equal(RunBacktestResult.InvalidDataTimeframe(), result);
		Assert.Empty(barStore.Requests);
	}

	[Fact]
	public void GivesTheNameOfTheKnownSymbolOfTheInstrumentTheDataNamesIgnoringCase()
	{
		barStore.Store("data", [Bar1], "xauusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesTheNameTheDataGivesAnInstrumentThatIsNoKnownSymbol()
	{
		barStore.Store("data", [Bar1], "gbpjpy");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("gbpjpy", success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoInstrumentWhenTheDataNamesNone()
	{
		barStore.Store("data", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.Instrument);
		Assert.False(success.IsKnownSymbol);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheInputNamesNoSymbol()
	{
		barStore.Store("data", [Bar1], "gbpusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheNameOfTheSymbolTheInputNamesIgnoringCaseWhenTheDataNamesNoInstrument()
	{
		barStore.Store("data", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, "xauusd", null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("XAUUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverTheKnownSymbolOfTheInstrumentTheDataNames()
	{
		barStore.Store("data", [Bar1], "usdjpy");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, "EURUSD", null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("USDJPY", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesTheSymbolTheInputNamesOverAnInstrumentTheDataNamesThatIsNoKnownSymbol()
	{
		barStore.Store("data", [Bar1], "gbpjpy");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, "EURUSD", null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.True(success.IsKnownSymbol);
		Assert.Equal("gbpjpy", success.OverriddenInstrument);
	}

	[Fact]
	public void GivesNoOverriddenInstrumentWhenTheDataNamesTheSymbolTheInputNamesIgnoringCase()
	{
		barStore.Store("data", [Bar1], "eurusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, "EURUSD", null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal("EURUSD", success.Instrument);
		Assert.Null(success.OverriddenInstrument);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReports()
	{
		barStore.Store("data", [Bar1], "xauusd", null, 0.001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal(3, success.PriceDecimals);
	}

	[Fact]
	public void GivesNoPriceDecimalsWhenTheDataReportsNoTickSize()
	{
		barStore.Store("data", [Bar1], "xauusd");
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeTheDataReportsWhateverTheSymbolTheInputNames()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, "XAUUSD", null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal(5, success.PriceDecimals);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputOverTheOneTheDataReports()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, 0.0001m, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal(4, success.PriceDecimals);
		Assert.Equal(0.00001m, success.OverriddenTickSize);
	}

	[Fact]
	public void GivesThePriceDecimalsOfTheTickSizeInTheInputForDataReportingNone()
	{
		barStore.Store("data", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, 0.01m, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Equal(2, success.PriceDecimals);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheDataReportsTheTickSizeInTheInput()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, 0.000010m, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void GivesNoOverriddenTickSizeWhenTheInputGivesNone()
	{
		barStore.Store("data", [Bar1], "eurusd", null, 0.00001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, null, null, null, null));

		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		Assert.Null(success.OverriddenTickSize);
	}

	[Fact]
	public void ReturnsTimeframeNotMultipleOfDataWithTheTickSizeTheDataReportsWhenTheOneInTheInputOverridesIt()
	{
		barStore.Store("data", [Bar1], "eurusd", TimeSpan.FromMinutes(5), 0.00001m);
		RunBacktestUseCase useCase = new(strategyFactory, barStoreCatalog);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "data", Format, null, null, null, 0.0001m, "1m", null, null));

		Assert.Equal(RunBacktestResult.TimeframeNotMultipleOfData(TimeSpan.FromMinutes(5), null, 0.00001m), result);
	}
}