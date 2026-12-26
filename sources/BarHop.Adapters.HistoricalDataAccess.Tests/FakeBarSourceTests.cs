using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Testing.Contracts;
using DustInTheWind.BarHop.Testing.Fakes;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against the fake the other tests use, so that it cannot drift from the real adapters,
/// plus what is particular to the fake.
/// </summary>
public sealed class FakeBarSourceTests : BarSourceContract
{
	private static readonly BarDto Bar = new(new DateTime(2026, 1, 5, 0, 0, 0), 1.10000m, 1.10020m, 1.09990m, 1.10010m, null, null, null);

	private readonly FakeBarSource fakeBarSource = new();

	protected override string MissingLocation => "missing";

	protected override IBarSource CreateBarSource()
	{
		return fakeBarSource;
	}

	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		const string location = "bars";
		fakeBarSource.Store(location, bars);

		return location;
	}

	protected override string StoreUnknownFormat()
	{
		const string location = "unknown-format";
		fakeBarSource.StoreUnknownFormat(location);

		return location;
	}

	protected override string StoreMalformed()
	{
		const string location = "malformed";
		fakeBarSource.StoreMalformed(location, []);

		return location;
	}

	protected override string ChooseSaveLocation(IReadOnlyList<BarDto> bars)
	{
		return "saved";
	}

	protected override string ChooseUnknownFormatSaveLocation()
	{
		const string location = "unknown-format";
		fakeBarSource.RefuseSaving(location, SaveBarsFailure.UnknownFormat);

		return location;
	}

	[Fact]
	public void RecordsTheLocationsAndTheIntervalsItWasAskedFor()
	{
		TimeInterval january = new(new DateTime(2026, 1, 1, 0, 0, 0), new DateTime(2026, 2, 1, 0, 0, 0));
		fakeBarSource.GetBars("first", TimeInterval.Unbounded);
		fakeBarSource.GetBars("second", january);

		BarsRequest[] expectedRequests =
		[
			new("first", TimeInterval.Unbounded),
			new("second", january)
		];
		Assert.Equal(expectedRequests, fakeBarSource.Requests);
	}

	[Fact]
	public void GivesTheBarsBeforeTheErrorOfMalformedData()
	{
		fakeBarSource.StoreMalformed("malformed", [Bar]);

		BarsResult result = fakeBarSource.GetBars("malformed", TimeInterval.Unbounded);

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
		fakeBarSource.SaveBars("saved", [barWithVolumesAndSpread]);

		BarsResult result = fakeBarSource.GetBars("saved", TimeInterval.Unbounded);

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		Assert.Equal([barWithVolumesAndSpread], success.Bars);
	}

	[Fact]
	public void ReturnsTheFailureItWasToldToSavingAtALocation()
	{
		fakeBarSource.RefuseSaving("eurusd", SaveBarsFailure.BarOutsidePeriod);

		SaveBarsResult result = fakeBarSource.SaveBars("eurusd", [Bar]);

		Assert.Equal(SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), result);
	}
}