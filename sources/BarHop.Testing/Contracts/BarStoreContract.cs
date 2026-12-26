using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using Xunit;

namespace DustInTheWind.BarHop.Testing.Contracts;

/// <summary>
/// What every <see cref="IBarStore"/> promises, real or fake. Each adapter runs it by deriving from it.
/// </summary>
public abstract class BarStoreContract
{
	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 2, 0), 1.10030m, 1.10040m, 1.10015m, 1.10020m, null, null, null);

	/// <summary>
	/// A bar whose low is above its open, as some of Dukascopy's data has.
	/// </summary>
	private static readonly BarDto InconsistentBar = new(new DateTime(2024, 10, 9, 23, 9, 0), 1.0939m, 1.094m, 1.09391m, 1.094m, null, null, null);

	/// <summary>
	/// A location where there is nothing.
	/// </summary>
	protected abstract string MissingLocation { get; }

	/// <summary>
	/// Creates the store the contract is checked on.
	/// </summary>
	protected abstract IBarStore CreateBarStore();

	/// <summary>
	/// Keeps historical data holding the bars, in the given order, where the store reads it, and returns its
	/// location.
	/// </summary>
	protected abstract string Store(IReadOnlyList<BarDto> bars);

	/// <summary>
	/// Keeps data in a format the store does not read, and returns its location.
	/// </summary>
	protected abstract string StoreUnknownFormat();

	/// <summary>
	/// Keeps data in the format the store reads, but malformed, and returns its location.
	/// </summary>
	protected abstract string StoreMalformed();

	/// <summary>
	/// Gives a location where there is nothing yet, where the store saves the bars, so that it reads them back.
	/// </summary>
	protected abstract string ChooseSaveLocation(IReadOnlyList<BarDto> bars);

	/// <summary>
	/// Gives a location where there is nothing, which is not one the store saves at.
	/// </summary>
	protected abstract string ChooseUnknownFormatSaveLocation();

	[Fact]
	public void GivesTheBarsOfTheDataAtTheLocation()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesTheBarsInTheOrderTheDataHoldsThem()
	{
		string location = Store([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar1, Bar2], success.Bars);
	}

	[Fact]
	public void GivesTheDuplicateBarsTheDataHolds()
	{
		string location = Store([Bar1, Bar2, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar2], success.Bars);
	}

	[Fact]
	public void GivesThePricesTheDataRecordsEvenWhenInconsistent()
	{
		string location = Store([InconsistentBar]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([InconsistentBar], success.Bars);
	}

	[Fact]
	public void GivesNoBarsForDataWithoutBars()
	{
		string location = Store([]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesTheBarsFromTheStartOfTheIntervalToBeforeItsEnd()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, Bar3.Time));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar2], success.Bars);
	}

	[Fact]
	public void GivesTheBarsFromTheStartOfAnIntervalWithoutEnd()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesTheBarsBeforeTheEndOfAnIntervalWithoutStart()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(null, Bar2.Time));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1], success.Bars);
	}

	[Fact]
	public void KeepsOrLeavesOutEachBarByItsOwnTimeWhereverItIsInTheData()
	{
		string location = Store([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar2], success.Bars);
	}

	[Fact]
	public void GivesNoBarsForAnIntervalWhoseEndIsNotAfterItsStart()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, Bar2.Time));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesNoBarsRatherThanAFailureForAnIntervalOutsideTheData()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2027, 1, 1, 0, 0, 0), null));

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReturnsNotFoundWhenThereIsNothingAtTheLocation()
	{
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(MissingLocation, TimeInterval.Unbounded);

		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsUnknownFormatWhenTheDataIsInAFormatTheSourceDoesNotRead()
	{
		string location = StoreUnknownFormat();
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenMalformedDataIsEnumerated()
	{
		string location = StoreMalformed();
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void ReturnsTheNumberOfBarsSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult result = barStore.SaveBars(location, [Bar1, Bar2, Bar3]);

		Assert.Equal(SaveBarsResult.Success(3), result);
	}

	[Fact]
	public void GivesBackTheBarsItSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, [Bar1, Bar2, Bar3]);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesBackTheBarsItSavedInTheOrderTheyWereGiven()
	{
		string location = ChooseSaveLocation([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, [Bar3, Bar1, Bar2]);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar1, Bar2], success.Bars);
	}

	[Fact]
	public void GivesBackThePricesItSavedEvenWhenInconsistent()
	{
		string location = ChooseSaveLocation([InconsistentBar]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, [InconsistentBar]);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([InconsistentBar], success.Bars);
	}

	[Fact]
	public void SavesDataWithoutBarsWhenGivenNone()
	{
		string location = ChooseSaveLocation([]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, []);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		Assert.Equal(SaveBarsResult.Success(0), saveResult);
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReturnsAlreadyExistsAndKeepsTheDataThereWhenThereIsDataAtTheLocation()
	{
		string location = Store([Bar1]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, [Bar2]);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), saveResult);
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1], success.Bars);
	}

	[Fact]
	public void ReturnsUnknownFormatAndSavesNothingAtALocationItDoesNotSaveAt()
	{
		string location = ChooseUnknownFormatSaveLocation();
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, [Bar1]);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat), saveResult);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void LeavesNothingAtTheLocationWhenTheEnumerationOfTheBarsThrows()
	{
		string location = ChooseSaveLocation([Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		Assert.Throws<InvalidDataException>(() => barStore.SaveBars(location, EnumerateBarsThenThrow([Bar1, Bar2])));
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded);

		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	/// <summary>
	/// Gives the bars, then throws <see cref="InvalidDataException"/>, as the bars of malformed data do.
	/// </summary>
	private static IEnumerable<BarDto> EnumerateBarsThenThrow(IEnumerable<BarDto> bars)
	{
		foreach (BarDto bar in bars)
			yield return bar;

		throw new InvalidDataException("The data is malformed.");
	}
}