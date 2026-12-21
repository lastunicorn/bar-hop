using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;
using DustInTheWind.TradingBacktest.Testing.Contracts;
using DustInTheWind.TradingBacktest.Testing.Fakes;

namespace DustInTheWind.TradingBacktest.Adapters.HistoricalDataAccess.Tests;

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

	[Fact]
	public void RecordsTheLocationsItWasAskedFor()
	{
		fakeBarSource.GetBars("first");
		fakeBarSource.GetBars("second");

		Assert.Equal(["first", "second"], fakeBarSource.RequestedLocations);
	}

	[Fact]
	public void GivesTheBarsBeforeTheErrorOfMalformedData()
	{
		fakeBarSource.StoreMalformed("malformed", [Bar]);

		BarsResult result = fakeBarSource.GetBars("malformed");

		BarsResult.SuccessResult success = Assert.IsType<BarsResult.SuccessResult>(result);
		using IEnumerator<BarDto> bars = success.Bars.GetEnumerator();
		Assert.True(bars.MoveNext());
		Assert.Equal(Bar, bars.Current);
		Assert.Throws<InvalidDataException>(() => bars.MoveNext());
	}
}