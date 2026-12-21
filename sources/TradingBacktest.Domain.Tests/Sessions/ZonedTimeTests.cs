using DustInTheWind.TradingBacktest.Domain.Sessions;

namespace DustInTheWind.TradingBacktest.Domain.Tests.Sessions;

/// <summary>
/// The tests of <see cref="ZonedTime"/>.
/// </summary>
public sealed class ZonedTimeTests
{
	private static readonly TimeZoneInfo Tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

	private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	private static readonly TimeZoneInfo NewYork = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	[Fact]
	public void ConvertsATimeUnderStandardTimeToUtc()
	{
		ZonedTime time = new(new TimeOnly(8, 0), London);

		DateTime utcTime = time.ToUtc(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 15, 8, 0, 0), utcTime);
	}

	[Fact]
	public void ConvertsATimeUnderDaylightSavingTimeToUtc()
	{
		ZonedTime time = new(new TimeOnly(8, 0), London);

		DateTime utcTime = time.ToUtc(new DateOnly(2026, 7, 15));

		Assert.Equal(new DateTime(2026, 7, 15, 7, 0, 0), utcTime);
	}

	[Fact]
	public void ConvertsATimeOfAZoneWithoutDaylightSavingTimeAtTheSameOffsetAllYear()
	{
		ZonedTime time = new(new TimeOnly(9, 0), Tokyo);

		Assert.Equal(new DateTime(2026, 1, 15, 0, 0, 0), time.ToUtc(new DateOnly(2026, 1, 15)));
		Assert.Equal(new DateTime(2026, 7, 15, 0, 0, 0), time.ToUtc(new DateOnly(2026, 7, 15)));
	}

	[Fact]
	public void ConvertsToAUtcTime()
	{
		ZonedTime time = new(new TimeOnly(8, 0), London);

		DateTime utcTime = time.ToUtc(new DateOnly(2026, 1, 15));

		Assert.Equal(DateTimeKind.Utc, utcTime.Kind);
	}

	[Fact]
	public void TakesATimeTheClockSkipsAtTheOffsetBeforeTheClockMovesForward()
	{
		// On 2026-03-08, New York's clock moves from 02:00 EST to 03:00 EDT, at 07:00 UTC.
		ZonedTime time = new(new TimeOnly(2, 30), NewYork);

		DateTime utcTime = time.ToUtc(new DateOnly(2026, 3, 8));

		Assert.Equal(new DateTime(2026, 3, 8, 7, 30, 0), utcTime);
	}

	[Fact]
	public void TakesATimeTheClockShowsTwiceTheFirstTime()
	{
		// On 2026-11-01, New York's clock moves back from 02:00 EDT to 01:00 EST, at 06:00 UTC.
		ZonedTime time = new(new TimeOnly(1, 30), NewYork);

		DateTime utcTime = time.ToUtc(new DateOnly(2026, 11, 1));

		Assert.Equal(new DateTime(2026, 11, 1, 5, 30, 0), utcTime);
	}
}