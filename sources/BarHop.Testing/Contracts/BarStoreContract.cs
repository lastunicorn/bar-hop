using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using Xunit;

namespace DustInTheWind.BarHop.Testing.Contracts;

/// <summary>
/// What every <see cref="IBarStore"/> promises, real or fake. Each adapter runs it by deriving from it.
/// </summary>
public abstract class BarStoreContract
{
	/// <summary>
	/// The timeframe of the bars saved, which the locations <see cref="ChooseSaveLocation"/> gives name.
	/// </summary>
	private static readonly TimeSpan OneMinute = TimeSpan.FromMinutes(1);

	/// <summary>
	/// Another timeframe than the one the locations <see cref="ChooseSaveLocation"/> gives name.
	/// </summary>
	private static readonly TimeSpan FiveMinutes = TimeSpan.FromMinutes(5);

	/// <summary>
	/// A tick size the conventions give, of no store's own for the data <see cref="Store"/> keeps, so that the one the
	/// store gives tells whether it took it.
	/// </summary>
	private const decimal StatedTickSize = 0.0001m;

	private static readonly BarDto Bar1 = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private static readonly BarDto Bar2 = new(new DateTime(2026, 1, 5, 0, 1, 0), 1.10010m, 1.10035m, 1.10005m, 1.10030m, null, null, null);

	private static readonly BarDto Bar3 = new(new DateTime(2026, 1, 5, 0, 2, 0), 1.10030m, 1.10040m, 1.10015m, 1.10020m, null, null, null);

	/// <summary>
	/// A bar whose low is above its open, as some of Dukascopy's data has.
	/// </summary>
	private static readonly BarDto InconsistentBar = new(new DateTime(2024, 10, 9, 23, 9, 0), 1.0939m, 1.094m, 1.09391m, 1.094m, null, null, null);

	/// <summary>
	/// A bar of another year than the others, so that the data holding it is outside an interval holding them.
	/// </summary>
	private static readonly BarDto BarOfTheYearBefore = new(new DateTime(2025, 6, 2, 10, 0, 0), 1.15000m, 1.15010m, 1.14990m, 1.15005m, null, null, null);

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
	/// The instrument the data <see cref="Store"/> keeps is of, as the store gives it.
	/// </summary>
	protected abstract string StoredInstrument { get; }

	/// <summary>
	/// Keeps the historical data of two instruments, each one holding its bars, where the store reads them from one
	/// location, such as two files of one folder, and returns the location.
	/// </summary>
	protected abstract string StoreSeveralInstruments(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars);

	/// <summary>
	/// The timeframe the data <see cref="Store"/> keeps is of, the length of its bars, as the store gives it.
	/// </summary>
	protected abstract TimeSpan? StoredTimeframe { get; }

	/// <summary>
	/// The size of the tick the data <see cref="Store"/> keeps is quoted in, as the store knows it, or <c>null</c> when
	/// the store knows none of that data, read with <see cref="Conventions"/>.
	/// </summary>
	protected abstract decimal? StoredTickSize { get; }

	/// <summary>
	/// Keeps the historical data of one instrument in two timeframes, each one holding its bars, where the store reads
	/// them from one location, such as two files of one folder, and returns the location.
	/// </summary>
	protected abstract string StoreSeveralTimeframes(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars);

	/// <summary>
	/// Keeps data in a format the store does not read, and returns its location.
	/// </summary>
	protected abstract string StoreUnknownFormat();

	/// <summary>
	/// Keeps data in the format the store reads, but malformed, and returns its location.
	/// </summary>
	protected abstract string StoreMalformed();

	/// <summary>
	/// Gives a location where there is nothing yet, where the store saves the bars, as bars of one minute, so that it
	/// reads them back: one that names that timeframe, as a file named after the length of its bars does.
	/// </summary>
	protected abstract string ChooseSaveLocation(IReadOnlyList<BarDto> bars);

	/// <summary>
	/// The instrument the data saved at a location <see cref="ChooseSaveLocation"/> gives is of, as the store gives it
	/// back, or <c>null</c> if the store names none there.
	/// </summary>
	protected abstract string? SavedInstrument { get; }

	/// <summary>
	/// Gives a location where there is nothing, which is not one the store saves at.
	/// </summary>
	protected abstract string ChooseUnknownFormatSaveLocation();

	/// <summary>
	/// A clock the store reads and saves its format on, other than the format's own when the store takes another, so
	/// that the bars saved on it are read back on it.
	/// </summary>
	protected abstract TimeZoneInfo SupportedClock { get; }

	/// <summary>
	/// The conventions the data is read and saved with, with <see cref="SupportedClock"/> as their clock in the test of
	/// that clock: the format's own by default, or, for a format that is not read without some, such as a format
	/// without a clock of its own, those its data is written with.
	/// </summary>
	protected virtual DataConventions Conventions => DataConventions.None;

	[Fact]
	public void GivesTheBarsOfTheDataAtTheLocation()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesTheBarsInTheOrderTheDataHoldsThem()
	{
		string location = Store([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar1, Bar2], success.Bars);
	}

	[Fact]
	public void GivesTheDuplicateBarsTheDataHolds()
	{
		string location = Store([Bar1, Bar2, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar2], success.Bars);
	}

	[Fact]
	public void GivesThePricesTheDataRecordsEvenWhenInconsistent()
	{
		string location = Store([InconsistentBar]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([InconsistentBar], success.Bars);
	}

	[Fact]
	public void GivesNoBarsForDataWithoutBars()
	{
		string location = Store([]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesTheBarsFromTheStartOfTheIntervalToBeforeItsEnd()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, Bar3.Time), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar2], success.Bars);
	}

	[Fact]
	public void GivesTheBarsFromTheStartOfAnIntervalWithoutEnd()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesTheBarsBeforeTheEndOfAnIntervalWithoutStart()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(null, Bar2.Time), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1], success.Bars);
	}

	[Fact]
	public void KeepsOrLeavesOutEachBarByItsOwnTimeWhereverItIsInTheData()
	{
		string location = Store([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar2], success.Bars);
	}

	[Fact]
	public void GivesNoBarsForAnIntervalWhoseEndIsNotAfterItsStart()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar2.Time, Bar2.Time), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesNoBarsRatherThanAFailureForAnIntervalOutsideTheData()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2027, 1, 1, 0, 0, 0), null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void GivesTheInstrumentTheDataIsOf()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredInstrument, success.Instrument);
	}

	[Fact]
	public void GivesTheInstrumentTheDataIsOfForAnIntervalOutsideTheData()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2027, 1, 1, 0, 0, 0), null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredInstrument, success.Instrument);
	}

	[Fact]
	public void ReturnsSeveralInstrumentsWhenTheDataAtTheLocationIsOfSeveralInstruments()
	{
		string location = StoreSeveralInstruments([Bar1, Bar2], [Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.SeveralInstruments), result);
	}

	[Fact]
	public void ReturnsSeveralInstrumentsEvenWhenTheDataOfOneOfThemIsOutsideTheInterval()
	{
		string location = StoreSeveralInstruments([Bar1, Bar2, Bar3], [BarOfTheYearBefore]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar1.Time, null), Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.SeveralInstruments), result);
	}

	[Fact]
	public void GivesTheTimeframeTheDataIsOf()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredTimeframe, success.Timeframe);
	}

	[Fact]
	public void GivesTheTimeframeTheDataIsOfForAnIntervalOutsideTheData()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2027, 1, 1, 0, 0, 0), null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredTimeframe, success.Timeframe);
	}

	[Fact]
	public void ReturnsSeveralTimeframesWhenTheDataAtTheLocationIsOfSeveralTimeframes()
	{
		string location = StoreSeveralTimeframes([Bar1, Bar2], [Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.SeveralTimeframes), result);
	}

	[Fact]
	public void ReturnsSeveralTimeframesEvenWhenTheDataOfOneOfThemIsOutsideTheInterval()
	{
		string location = StoreSeveralTimeframes([Bar1, Bar2, Bar3], [BarOfTheYearBefore]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(Bar1.Time, null), Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.SeveralTimeframes), result);
	}

	[Fact]
	public void GivesTheTickSizeTheDataIsQuotedIn()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredTickSize, success.TickSize);
	}

	[Fact]
	public void GivesTheTickSizeTheDataIsQuotedInForAnIntervalOutsideTheData()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, new TimeInterval(new DateTime(2027, 1, 1, 0, 0, 0), null), Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredTickSize, success.TickSize);
	}

	[Fact]
	public void GivesItsOwnTickSizeOfTheDataOrWhenItKnowsNoneTheOneOfTheConventions()
	{
		DataConventions conventions = Conventions with { TickSize = StatedTickSize };
		string location = Store([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(StoredTickSize ?? StatedTickSize, success.TickSize);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void ReturnsNotFoundWhenThereIsNothingAtTheLocation()
	{
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(MissingLocation, TimeInterval.Unbounded, Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsUnknownFormatWhenTheDataIsInAFormatTheSourceDoesNotRead()
	{
		string location = StoreUnknownFormat();
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenMalformedDataIsEnumerated()
	{
		string location = StoreMalformed();
		IBarStore barStore = CreateBarStore();

		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}

	[Fact]
	public void ReturnsTheNumberOfBarsSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult result = barStore.SaveBars(location, OneMinute, [Bar1, Bar2, Bar3], Conventions);

		Assert.Equal(SaveBarsResult.Success(3), result);
	}

	[Fact]
	public void GivesBackTheBarsItSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [Bar1, Bar2, Bar3], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesBackOnAClockTheBarsItSavedOnThatClock()
	{
		DataConventions conventions = Conventions with { Clock = SupportedClock };
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [Bar1, Bar2, Bar3], conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesBackTheBarsItSavedInTheOrderTheyWereGiven()
	{
		string location = ChooseSaveLocation([Bar3, Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [Bar3, Bar1, Bar2], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar1, Bar2], success.Bars);
	}

	[Fact]
	public void GivesBackThePricesItSavedEvenWhenInconsistent()
	{
		string location = ChooseSaveLocation([InconsistentBar]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [InconsistentBar], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([InconsistentBar], success.Bars);
	}

	[Fact]
	public void GivesTheInstrumentOfTheDataItSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [Bar1, Bar2, Bar3], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(SavedInstrument, success.Instrument);
	}

	[Fact]
	public void GivesTheTimeframeOfTheDataItSaved()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		barStore.SaveBars(location, OneMinute, [Bar1, Bar2, Bar3], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(OneMinute, success.Timeframe);
	}

	[Fact]
	public void SavesBarsOfAnUnknownTimeframeAsBarsOfTheTimeframeTheLocationNames()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, null, [Bar1, Bar2, Bar3], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(SaveBarsResult.Success(3), saveResult);
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(OneMinute, success.Timeframe);
	}

	[Fact]
	public void ReturnsTimeframeMismatchAndSavesNothingWhenTheLocationNamesAnotherTimeframe()
	{
		string location = ChooseSaveLocation([Bar1, Bar2, Bar3]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, FiveMinutes, [Bar1, Bar2, Bar3], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch), saveResult);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void SavesDataWithoutBarsWhenGivenNone()
	{
		string location = ChooseSaveLocation([]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, OneMinute, [], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(SaveBarsResult.Success(0), saveResult);
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReturnsAlreadyExistsAndKeepsTheDataThereWhenThereIsDataAtTheLocation()
	{
		string location = Store([Bar1]);
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, OneMinute, [Bar2], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists), saveResult);
		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1], success.Bars);
	}

	[Fact]
	public void ReturnsUnknownFormatAndSavesNothingAtALocationItDoesNotSaveAt()
	{
		string location = ChooseUnknownFormatSaveLocation();
		IBarStore barStore = CreateBarStore();

		SaveBarsResult saveResult = barStore.SaveBars(location, OneMinute, [Bar1], Conventions);
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat), saveResult);
		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void LeavesNothingAtTheLocationWhenTheEnumerationOfTheBarsThrows()
	{
		string location = ChooseSaveLocation([Bar1, Bar2]);
		IBarStore barStore = CreateBarStore();

		Assert.Throws<InvalidDataException>(() => barStore.SaveBars(location, OneMinute, EnumerateBarsThenThrow([Bar1, Bar2]), Conventions));
		BarsResult result = barStore.GetBars(location, TimeInterval.Unbounded, Conventions);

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