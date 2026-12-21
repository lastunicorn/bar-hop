using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;
using Xunit;

namespace DustInTheWind.TradingBacktest.Testing.Contracts;

/// <summary>
/// What every <see cref="IBarSource"/> promises, real or fake. Each adapter runs it by deriving from it.
/// </summary>
public abstract class BarSourceContract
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
	/// Creates the source the contract is checked on.
	/// </summary>
	protected abstract IBarSource CreateBarSource();

	/// <summary>
	/// Keeps historical data holding the bars, in the given order, where the source reads it, and returns its
	/// location.
	/// </summary>
	protected abstract string Store(IReadOnlyList<BarDto> bars);

	/// <summary>
	/// Keeps data in a format the source does not read, and returns its location.
	/// </summary>
	protected abstract string StoreUnknownFormat();

	/// <summary>
	/// Keeps data in the format the source reads, but malformed, and returns its location.
	/// </summary>
	protected abstract string StoreMalformed();

	[Fact]
	public void GivesTheBarsOfTheDataAtTheLocation()
	{
		string location = Store([Bar1, Bar2, Bar3]);
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar3], success.Bars);
	}

	[Fact]
	public void GivesTheBarsInTheOrderTheDataHoldsThem()
	{
		string location = Store([Bar3, Bar1, Bar2]);
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar3, Bar1, Bar2], success.Bars);
	}

	[Fact]
	public void GivesTheDuplicateBarsTheDataHolds()
	{
		string location = Store([Bar1, Bar2, Bar2]);
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([Bar1, Bar2, Bar2], success.Bars);
	}

	[Fact]
	public void GivesThePricesTheDataRecordsEvenWhenInconsistent()
	{
		string location = Store([InconsistentBar]);
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([InconsistentBar], success.Bars);
	}

	[Fact]
	public void GivesNoBarsForDataWithoutBars()
	{
		string location = Store([]);
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Empty(success.Bars);
	}

	[Fact]
	public void ReturnsNotFoundWhenThereIsNothingAtTheLocation()
	{
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(MissingLocation);

		Assert.Equal(BarsResult.NotRead(BarsFailure.NotFound), result);
	}

	[Fact]
	public void ReturnsUnknownFormatWhenTheDataIsInAFormatTheSourceDoesNotRead()
	{
		string location = StoreUnknownFormat();
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnknownFormat), result);
	}

	[Fact]
	public void ThrowsInvalidDataExceptionWhenMalformedDataIsEnumerated()
	{
		string location = StoreMalformed();
		IBarSource barSource = CreateBarSource();

		BarsResult result = barSource.GetBars(location);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Throws<InvalidDataException>(() => success.Bars.ToList());
	}
}