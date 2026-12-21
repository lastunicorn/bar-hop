using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.UseCases.Tests.ListBars;

/// <summary>
/// The tests of <see cref="ListBarsUseCase"/>, with a fake bar source.
/// </summary>
public sealed class ListBarsUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 7, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m);

	private readonly FakeBarSource barSource = new();

	[Fact]
	public void ListsTheBarsOfTheDataAtTheLocation()
	{
		barSource.Store("eurusd", [Bar1, Bar2]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", null, null, null));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarSourceForEveryBarOfTheLocationInTheInput()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd", null, null, null));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barSource.Requests);
	}

	[Fact]
	public void ListsTheBarsFromTheStartTimeToBeforeTheEndTime()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", null, Bar2.Time, Bar3.Time));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarSourceForTheTimeIntervalInTheInput()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd", null, Bar2.Time, Bar3.Time));

		Assert.Equal([new BarsRequest("eurusd", new TimeInterval(Bar2.Time, Bar3.Time))], barSource.Requests);
	}

	[Fact]
	public void ResamplesTheBarsToTheTimeframeInTheInput()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "5m", null, null));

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
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ListBarsUseCase useCase = new(barSource);

		// The 00:00 bar starts before 00:01, so it is not listed, even though Bar2 is within the interval, while the
		// 00:05 bar is made of Bar3, even though Bar3 is after 00:06.
		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "5m", new DateTime(2026, 1, 5, 0, 1, 0),
			new DateTime(2026, 1, 5, 0, 6, 0)));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarSourceForTheTimeIntervalRoundedUpToTheStartsOfThePeriodsOfTheTimeframe()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd", "5m", new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 8, 0)));

		TimeInterval expectedInterval = new(new DateTime(2026, 1, 5, 0, 5, 0), new DateTime(2026, 1, 5, 0, 10, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barSource.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeframeWhenTheTimeframeIsNotOne()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", "7m", null, null));

		Assert.Equal(ListBarsResult.InvalidTimeframe(), result);
	}

	[Fact]
	public void DoesNotAskTheBarSourceWhenTheTimeframeIsNotOne()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd", "5x", null, null));

		Assert.Empty(barSource.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd", null, Bar2.Time, Bar2.Time));

		Assert.Equal(ListBarsResult.InvalidTimeInterval(), result);
	}

	[Fact]
	public void DoesNotAskTheBarSourceWhenTheEndTimeIsBeforeTheStartTime()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd", null, Bar3.Time, Bar2.Time));

		Assert.Empty(barSource.Requests);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("missing", null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barSource.StoreUnknownFormat("notes");
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("notes", null, null, null));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsFailure.UnknownFormat), result);
	}
}