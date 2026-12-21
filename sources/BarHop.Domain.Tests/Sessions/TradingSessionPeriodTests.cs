using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.Domain.Tests.Sessions;

/// <summary>
/// The tests of <see cref="TradingSessionPeriod"/>.
/// </summary>
public sealed class TradingSessionPeriodTests
{
	private static readonly DateTime Start = new(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc);

	[Fact]
	public void ThrowsWhenTheEndIsTheStart()
	{
		Assert.Throws<ArgumentException>(() => new TradingSessionPeriod(KnownTradingSessions.London, Start, Start));
	}

	[Fact]
	public void ThrowsWhenTheEndIsBeforeTheStart()
	{
		Assert.Throws<ArgumentException>(() => new TradingSessionPeriod(KnownTradingSessions.London, Start, Start.AddMinutes(-1)));
	}
}