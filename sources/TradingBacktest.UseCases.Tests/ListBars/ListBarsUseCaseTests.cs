using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;
using DustInTheWind.TradingBacktest.Testing.Fakes;
using DustInTheWind.TradingBacktest.UseCases.ListBars;

namespace DustInTheWind.TradingBacktest.UseCases.Tests.ListBars;

/// <summary>
/// The tests of <see cref="ListBarsUseCase"/>, with a fake bar source.
/// </summary>
public sealed class ListBarsUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private readonly FakeBarSource barSource = new();

	[Fact]
	public void ListsTheBarsOfTheDataAtTheLocation()
	{
		barSource.Store("eurusd", [Bar1, Bar2]);
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("eurusd"));

		ListBarsResult.SuccessResult success = Assert.IsType<ListBarsResult.SuccessResult>(result);
		BarRow[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null)
		];
		Assert.Equal(expectedBars, success.Bars);
	}

	[Fact]
	public void AsksTheBarSourceForTheLocationInTheInput()
	{
		barSource.Store("eurusd", [Bar1]);
		ListBarsUseCase useCase = new(barSource);

		useCase.Execute(new ListBarsInput("eurusd"));

		Assert.Equal(["eurusd"], barSource.RequestedLocations);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenThereIsNothingAtTheLocation()
	{
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("missing"));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barSource.StoreUnknownFormat("notes");
		ListBarsUseCase useCase = new(barSource);

		ListBarsResult result = useCase.Execute(new ListBarsInput("notes"));

		Assert.Equal(ListBarsResult.BarsNotRead(BarsFailure.UnknownFormat), result);
	}
}