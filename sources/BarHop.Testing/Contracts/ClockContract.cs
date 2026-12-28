using DustInTheWind.BarHop.Ports.ClockAccess;
using Xunit;

namespace DustInTheWind.BarHop.Testing.Contracts;

/// <summary>
/// What every <see cref="IClock"/> promises, real or fake. Each adapter runs it by deriving from it. Which time is the
/// current one is each clock's own: the real one's tests check that it is the system's.
/// </summary>
public abstract class ClockContract
{
	/// <summary>
	/// Creates the clock the contract is checked on.
	/// </summary>
	protected abstract IClock CreateClock();

	[Fact]
	public void GivesTheTimeInUtc()
	{
		IClock clock = CreateClock();

		DateTime utcNow = clock.UtcNow;

		Assert.Equal(DateTimeKind.Utc, utcNow.Kind);
	}
}