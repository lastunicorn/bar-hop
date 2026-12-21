using DustInTheWind.Switchboard;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.Domain.Strategies;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;
using DustInTheWind.TradingBacktest.Testing.Fakes;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.UseCases.Tests.RunBacktest;

/// <summary>
/// The tests of <see cref="RunBacktestUseCase"/>, with a fake bar source and a factory of the test strategies.
/// </summary>
public sealed class RunBacktestUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 2, 0), 1.10030m, 1.10040m, 1.10015m, 1.10020m, null, null, null);

	private readonly PluginFactory<IStrategy> strategyFactory = new([typeof(IdleStrategy), typeof(LongAfterFirstBarStrategy)]);

	private readonly FakeBarSource barSource = new();

	[Fact]
	public void BacktestsTheStrategyOnTheBarsOfTheDataAtTheLocation()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("long-after-first-bar", "eurusd"));

		// Opened at the open of the second bar, and closed at the close of the last one, since it was still open.
		RunBacktestResult.SuccessResult success = Assert.IsType<RunBacktestResult.SuccessResult>(result);
		PositionRow expectedPosition = new(Side.Long, new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m,
			new DateTime(2026, 1, 5, 0, 2, 0), 1.10020m, 0.00010m);
		Assert.Equal([expectedPosition], success.Positions);
	}

	[Fact]
	public void AsksTheBarSourceForTheLocationInTheInput()
	{
		barSource.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		useCase.Execute(new RunBacktestInput("idle", "eurusd"));

		Assert.Equal(["eurusd"], barSource.RequestedLocations);
	}

	[Fact]
	public void ReturnsStrategyNotFoundWithTheKnownNamesWhenNoStrategyHasTheName()
	{
		barSource.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("unknown", "eurusd"));

		RunBacktestResult.StrategyNotFoundResult strategyNotFound = Assert.IsType<RunBacktestResult.StrategyNotFoundResult>(result);
		Assert.Equal(["idle", "long-after-first-bar"], strategyNotFound.KnownStrategyNames);
	}

	[Fact]
	public void DoesNotAskForTheBarsWhenNoStrategyHasTheName()
	{
		barSource.Store("eurusd", [Bar1]);
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		useCase.Execute(new RunBacktestInput("unknown", "eurusd"));

		Assert.Empty(barSource.RequestedLocations);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "missing"));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barSource.StoreUnknownFormat("notes");
		RunBacktestUseCase useCase = new(strategyFactory, barSource);

		RunBacktestResult result = useCase.Execute(new RunBacktestInput("idle", "notes"));

		Assert.Equal(RunBacktestResult.BarsNotRead(BarsFailure.UnknownFormat), result);
	}
}