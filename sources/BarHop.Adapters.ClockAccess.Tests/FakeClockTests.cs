using DustInTheWind.BarHop.Ports.ClockAccess;
using DustInTheWind.BarHop.Testing.Contracts;
using DustInTheWind.BarHop.Testing.Fakes;

namespace DustInTheWind.BarHop.Adapters.ClockAccess.Tests;

/// <summary>
/// Runs the contract of the port against the fake the other tests use, so that it cannot drift from the real adapter,
/// plus what is particular to the fake.
/// </summary>
public sealed class FakeClockTests : ClockContract
{
	private static readonly DateTime Time = new(2026, 3, 10, 12, 30, 0, DateTimeKind.Utc);

	protected override IClock CreateClock()
	{
		return new FakeClock(Time);
	}

	[Fact]
	public void GivesTheTimeItIsCreatedWithAtEachRead()
	{
		FakeClock clock = new(Time);

		Assert.Equal(Time, clock.UtcNow);
		Assert.Equal(Time, clock.UtcNow);
	}

	[Theory]
	[InlineData(DateTimeKind.Local)]
	[InlineData(DateTimeKind.Unspecified)]
	public void RefusesATimeThatIsNotInUtc(DateTimeKind kind)
	{
		DateTime time = DateTime.SpecifyKind(Time, kind);

		Assert.Throws<ArgumentException>(() => new FakeClock(time));
	}
}