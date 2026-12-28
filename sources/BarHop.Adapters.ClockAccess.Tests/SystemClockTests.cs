using DustInTheWind.BarHop.Ports.ClockAccess;
using DustInTheWind.BarHop.Testing.Contracts;

namespace DustInTheWind.BarHop.Adapters.ClockAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="SystemClock"/>, plus what is particular to it: its time is the
/// system's.
/// </summary>
public sealed class SystemClockTests : ClockContract
{
	protected override IClock CreateClock()
	{
		return new SystemClock();
	}

	[Fact]
	public void GivesTheTimeOfTheSystemClock()
	{
		SystemClock clock = new();

		DateTime before = DateTime.UtcNow;
		DateTime utcNow = clock.UtcNow;
		DateTime after = DateTime.UtcNow;

		Assert.InRange(utcNow, before, after);
	}
}