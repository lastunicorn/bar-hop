using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.UseCases.Tests.ExportBars;

/// <summary>
/// The tests of <see cref="ExportBarsUseCase"/>, with a fake bar source, which gives back the bars it saved.
/// </summary>
public sealed class ExportBarsUseCaseTests
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, 42, 1500, 0.000025m);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 7, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m);

	private readonly FakeBarSource barSource = new();

	[Fact]
	public void SavesTheBarsOfTheDataAtTheLocationAtTheOutputLocation()
	{
		barSource.Store("eurusd", [Bar1, Bar2]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", null, null, null, "export"));

		Assert.Equal([Bar1, Bar2], ReadSavedBars("export"));
	}

	private IEnumerable<BarDto> ReadSavedBars(string location)
	{
		BarsResult result = barSource.GetBars(location, TimeInterval.Unbounded);
		return Assert.IsType<BarsResult.SuccessResult>(result).Bars;
	}

	[Fact]
	public void ReturnsTheNumberOfBarsSaved()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", null, null, null, "export"));

		Assert.Equal(ExportBarsResult.Success(3), result);
	}

	[Fact]
	public void AsksTheBarSourceForEveryBarOfTheLocationInTheInput()
	{
		barSource.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", null, null, null, "export"));

		Assert.Equal([new BarsRequest("eurusd", TimeInterval.Unbounded)], barSource.Requests);
	}

	[Fact]
	public void SavesTheBarsFromTheStartTimeToBeforeTheEndTime()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", null, Bar2.Time, Bar3.Time, "export"));

		Assert.Equal([Bar2], ReadSavedBars("export"));
	}

	[Fact]
	public void SavesTheBarsResampledToTheTimeframeInTheInput()
	{
		barSource.Store("eurusd", [Bar1, Bar2, Bar3]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", "5m", null, null, "export"));

		BarDto[] expectedBars =
		[
			new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10035m, 1.09990m, 1.10030m, null, null, 0.000025m),
			new(new DateTime(2026, 1, 5, 0, 5, 0), 1.10030m, 1.10040m, 1.10020m, 1.10025m, 7, 300, 0.000030m)
		];
		Assert.Equal(expectedBars, ReadSavedBars("export"));
	}

	[Fact]
	public void AsksTheBarSourceForTheTimeIntervalRoundedUpToTheStartsOfThePeriodsOfTheTimeframe()
	{
		barSource.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", "5m", new DateTime(2026, 1, 5, 0, 1, 0), new DateTime(2026, 1, 5, 0, 8, 0), "export"));

		TimeInterval expectedInterval = new(new DateTime(2026, 1, 5, 0, 5, 0), new DateTime(2026, 1, 5, 0, 10, 0));
		Assert.Equal([new BarsRequest("eurusd", expectedInterval)], barSource.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeframeAndSavesNothingWhenTheTimeframeIsNotOne()
	{
		barSource.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", "7m", null, null, "export"));

		Assert.Equal(ExportBarsResult.InvalidTimeframe(), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barSource.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void DoesNotAskTheBarSourceWhenTheTimeframeIsNotOne()
	{
		barSource.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barSource);

		useCase.Execute(new ExportBarsInput("eurusd", "5x", null, null, "export"));

		Assert.Empty(barSource.Requests);
	}

	[Fact]
	public void ReturnsInvalidTimeIntervalAndSavesNothingWhenTheEndTimeIsNotAfterTheStartTime()
	{
		barSource.Store("eurusd", [Bar1]);
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", null, Bar2.Time, Bar2.Time, "export"));

		Assert.Equal(ExportBarsResult.InvalidTimeInterval(), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barSource.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsBarsNotReadAndSavesNothingWhenThereIsNothingAtTheLocation()
	{
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("missing", null, null, null, "export"));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsFailure.NotFound), result);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), barSource.GetBars("export", TimeInterval.Unbounded));
	}

	[Fact]
	public void ReturnsBarsNotReadWhenTheDataIsInAnUnknownFormat()
	{
		barSource.StoreUnknownFormat("notes");
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("notes", null, null, null, "export"));

		Assert.Equal(ExportBarsResult.BarsNotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void ReturnsBarsNotSavedAndKeepsTheDataThereWhenThereIsDataAtTheOutputLocation()
	{
		barSource.Store("eurusd", [Bar1]);
		barSource.Store("export", [Bar3]);
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", null, null, null, "export"));

		Assert.Equal(ExportBarsResult.BarsNotSaved(SaveBarsFailure.AlreadyExists), result);
		Assert.Equal([Bar3], ReadSavedBars("export"));
	}

	[Fact]
	public void ReturnsBarsNotSavedWithWhyTheBarSourceDidNotSaveThem()
	{
		barSource.Store("eurusd", [Bar1]);
		barSource.RefuseSaving("export", SaveBarsFailure.BarOutsidePeriod);
		ExportBarsUseCase useCase = new(barSource);

		ExportBarsResult result = useCase.Execute(new ExportBarsInput("eurusd", null, null, null, "export"));

		Assert.Equal(ExportBarsResult.BarsNotSaved(SaveBarsFailure.BarOutsidePeriod), result);
	}
}