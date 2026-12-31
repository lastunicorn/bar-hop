using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;
using DustInTheWind.BarHop.Testing.Fakes;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against the fake the other tests use, so that it cannot drift from the real adapters,
/// plus what is particular to the fake.
/// </summary>
public sealed class FakeBarStoreTests : BarStoreContract
{
	private static readonly BarDto Bar = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private readonly FakeBarStore fakeBarStore = new();

	protected override string MissingLocation => "missing";

	protected override IBarStore CreateBarStore()
	{
		return fakeBarStore;
	}

	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		const string location = "bars";
		fakeBarStore.Store(location, bars, "EURUSD", TimeSpan.FromMinutes(1), 0.00001m);

		return location;
	}

	protected override string StoredInstrument => "EURUSD";

	protected override TimeSpan? StoredTimeframe => TimeSpan.FromMinutes(1);

	protected override decimal? StoredTickSize => 0.00001m;

	protected override string StoreSeveralInstruments(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		const string location = "several-instruments";
		fakeBarStore.StoreSeveralInstruments(location);

		return location;
	}

	protected override string StoreSeveralTimeframes(IReadOnlyList<BarDto> firstBars, IReadOnlyList<BarDto> secondBars)
	{
		const string location = "several-timeframes";
		fakeBarStore.StoreSeveralTimeframes(location);

		return location;
	}

	protected override string StoreUnknownFormat()
	{
		const string location = "unknown-format";
		fakeBarStore.StoreUnknownFormat(location);

		return location;
	}

	protected override string StoreMalformed()
	{
		const string location = "malformed";
		fakeBarStore.StoreMalformed(location, []);

		return location;
	}

	/// <summary>
	/// A location naming one minute, as the real stores' do.
	/// </summary>
	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		const string location = "saved";
		fakeBarStore.NameTimeframe(location, TimeSpan.FromMinutes(1));

		return location;
	}

	/// <summary>
	/// None: a location of the fake names nothing.
	/// </summary>
	protected override string? SavedInstrument => null;

	protected override string ChooseUnknownFormatSaveLocation()
	{
		const string location = "unknown-format";
		fakeBarStore.RefuseSaving(location, SaveBarsFailure.UnknownFormat);

		return location;
	}

	/// <summary>
	/// Any clock: the fake keeps the times in UTC, whatever the clock.
	/// </summary>
	protected override TimeZoneInfo SupportedClock => TimeZoneInfo.FindSystemTimeZoneById("Europe/Bucharest");

	[Fact]
	public void RecordsTheLocationsAndTheIntervalsItWasAskedFor()
	{
		TimeInterval january = new(new DateTime(2026, 1, 1, 0, 0, 0), new DateTime(2026, 2, 1, 0, 0, 0));
		fakeBarStore.GetBars("first", TimeInterval.Unbounded, DataConventions.None);
		fakeBarStore.GetBars("second", january, DataConventions.None);

		BarsRequest[] expectedRequests =
		[
			new("first", TimeInterval.Unbounded),
			new("second", january)
		];
		Assert.Equal(expectedRequests, fakeBarStore.Requests);
	}

	[Fact]
	public void RecordsTheConventionsItWasAskedWith()
	{
		DataConventions londonClock = new(TimeZoneInfo.FindSystemTimeZoneById("Europe/London"));
		fakeBarStore.GetBars("first", TimeInterval.Unbounded, londonClock);

		Assert.Equal([new BarsRequest("first", TimeInterval.Unbounded, londonClock)], fakeBarStore.Requests);
	}

	[Fact]
	public void ReturnsUnsupportedClockForAClockAtALocationRefusingClocks()
	{
		fakeBarStore.Store("bars", [Bar]);
		fakeBarStore.RefuseClocks("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, new DataConventions(TimeZoneInfo.Utc));

		Assert.Equal(BarsResult.NotRead(BarsFailure.UnsupportedClock), result);
	}

	[Fact]
	public void GivesTheBarsOfALocationRefusingClocksOnItsFormatsOwnClock()
	{
		fakeBarStore.Store("bars", [Bar]);
		fakeBarStore.RefuseClocks("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal([Bar], Assert.IsType<BarsResult.SuccessResult>(result).Bars);
	}

	[Fact]
	public void ReturnsUnsupportedClockForSavingOnAClockAtALocationRefusingClocks()
	{
		fakeBarStore.RefuseClocks("saved");

		SaveBarsResult result = fakeBarStore.SaveBars("saved", null, [Bar], new DataConventions(TimeZoneInfo.Utc));

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.UnsupportedClock), result);
	}

	[Fact]
	public void ReturnsClockRequiredWithoutAClockAtALocationRequiringOne()
	{
		fakeBarStore.Store("bars", [Bar]);
		fakeBarStore.RequireClock("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal(BarsResult.NotRead(BarsFailure.ClockRequired), result);
	}

	[Fact]
	public void GivesTheBarsOfALocationRequiringAClockOnAClock()
	{
		fakeBarStore.Store("bars", [Bar]);
		fakeBarStore.RequireClock("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, new DataConventions(TimeZoneInfo.Utc));

		Assert.Equal([Bar], Assert.IsType<BarsResult.SuccessResult>(result).Bars);
	}

	[Fact]
	public void ReturnsClockRequiredForSavingWithoutAClockAtALocationRequiringOne()
	{
		fakeBarStore.RequireClock("saved");

		SaveBarsResult result = fakeBarStore.SaveBars("saved", null, [Bar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.ClockRequired), result);
	}

	[Fact]
	public void ReturnsTickSizeRequiredWithoutATickSizeAtALocationRequiringOne()
	{
		fakeBarStore.Store("bars", [Bar]);
		fakeBarStore.RequireTickSize("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		Assert.Equal(BarsResult.NotRead(BarsFailure.TickSizeRequired), result);
	}

	[Fact]
	public void GivesTheBarsOfALocationRequiringATickSizeWithATickSize()
	{
		BarDto barWithSpread = Bar with { Spread = 0.00002m };
		fakeBarStore.Store("bars", [barWithSpread]);
		fakeBarStore.RequireTickSize("bars");

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None with { TickSize = 0.00001m });

		Assert.Equal([barWithSpread], Assert.IsType<BarsResult.SuccessResult>(result).Bars);
	}

	[Fact]
	public void ReturnsTickSizeRequiredForSavingBarsWithASpreadWithoutATickSizeAtALocationRequiringOne()
	{
		fakeBarStore.RequireTickSize("saved");

		SaveBarsResult result = fakeBarStore.SaveBars("saved", null, [Bar, Bar with { Spread = 0.00002m }], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.TickSizeRequired), result);
	}

	[Fact]
	public void SavesBarsWithoutASpreadWithoutATickSizeAtALocationRequiringOne()
	{
		fakeBarStore.RequireTickSize("saved");

		SaveBarsResult result = fakeBarStore.SaveBars("saved", null, [Bar], DataConventions.None);

		Assert.Equal(SaveBarsResult.Success(1), result);
	}

	[Fact]
	public void GivesTheTickSizeOfTheConventionsForDataKeptWithoutOne()
	{
		fakeBarStore.Store("bars", [Bar]);

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None with { TickSize = 0.01m });

		Assert.Equal(0.01m, Assert.IsType<BarsResult.SuccessResult>(result).TickSize);
	}

	[Fact]
	public void GivesNoTickSizeForDataKeptWithoutOneWithoutOneInTheConventions()
	{
		fakeBarStore.Store("bars", [Bar]);

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		Assert.Null(Assert.IsType<BarsResult.SuccessResult>(result).TickSize);
	}

	[Fact]
	public void GivesNoInstrumentForDataKeptWithoutOne()
	{
		fakeBarStore.Store("bars", [Bar]);

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.Instrument);
	}

	[Fact]
	public void GivesNoTimeframeForDataKeptWithoutOne()
	{
		fakeBarStore.Store("bars", [Bar]);

		BarsResult result = fakeBarStore.GetBars("bars", TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Null(success.Timeframe);
	}

	[Fact]
	public void GivesTheBarsBeforeTheErrorOfMalformedData()
	{
		fakeBarStore.StoreMalformed("malformed", [Bar]);

		BarsResult result = fakeBarStore.GetBars("malformed", TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		using IEnumerator<BarDto> bars = success.Bars.GetEnumerator();
		Assert.True(bars.MoveNext());
		Assert.Equal(Bar, bars.Current);
		Assert.Throws<InvalidDataException>(() => bars.MoveNext());
	}

	[Fact]
	public void GivesBackTheVolumesAndTheSpreadsItSaved()
	{
		BarDto barWithVolumesAndSpread = Bar with { TickVolume = 42, RealVolume = 1500, Spread = 0.000025m };
		fakeBarStore.SaveBars("saved", null, [barWithVolumesAndSpread], DataConventions.None);

		BarsResult result = fakeBarStore.GetBars("saved", TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([barWithVolumesAndSpread], success.Bars);
	}

	[Fact]
	public void GivesBackTheTimeframeItSavedBarsWithAtALocationNamingNone()
	{
		fakeBarStore.SaveBars("saved", TimeSpan.FromMinutes(5), [Bar], DataConventions.None);

		BarsResult result = fakeBarStore.GetBars("saved", TimeInterval.Unbounded, DataConventions.None);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal(TimeSpan.FromMinutes(5), success.Timeframe);
	}

	[Fact]
	public void ReturnsTheFailureItWasToldToSavingAtALocation()
	{
		fakeBarStore.RefuseSaving("eurusd", SaveBarsFailure.BarOutsidePeriod);

		SaveBarsResult result = fakeBarStore.SaveBars("eurusd", null, [Bar], DataConventions.None);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
	}
}