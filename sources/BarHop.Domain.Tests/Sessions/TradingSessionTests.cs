using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.Domain.Tests.Sessions;

/// <summary>
/// The tests of <see cref="TradingSession"/>.
/// </summary>
public sealed class TradingSessionTests
{
	private static readonly TimeZoneInfo Tokyo = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

	private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	private static readonly TimeZoneInfo Sydney = TimeZoneInfo.FindSystemTimeZoneById("Australia/Sydney");

	[Fact]
	public void ThrowsWhenTheNameIsEmpty()
	{
		ZonedTime start = new(new TimeOnly(8, 0), London);
		ZonedTime end = new(new TimeOnly(16, 30), London);

		Assert.Throws<ArgumentException>(() => new TradingSession(" ", start, end));
	}

	[Fact]
	public void RunsFromItsStartToItsEndOnTheDay()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 15, 8, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 15, 16, 30, 0), period.End);
	}

	[Fact]
	public void RunsAtOtherInstantsUnderDaylightSavingTime()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 7, 15));

		Assert.Equal(new DateTime(2026, 7, 15, 7, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 7, 15, 15, 30, 0), period.End);
	}

	[Fact]
	public void GivesThePeriodOfTheSession()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Same(session, period.Session);
	}

	[Fact]
	public void StartsOnTheDayOnTheClockOfItsStartZone()
	{
		// Sydney is at UTC+11 in January: 08:00 there is 21:00 UTC, the day before.
		TradingSession session = CreateSession(8, 0, Sydney, 16, 0, Sydney);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 14, 21, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 15, 5, 0, 0), period.End);
	}

	[Fact]
	public void EndsTheNextDayWhenItRunsPastMidnight()
	{
		TradingSession session = CreateSession(22, 0, TimeZoneInfo.Utc, 2, 0, TimeZoneInfo.Utc);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 15, 22, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 16, 2, 0, 0), period.End);
	}

	[Fact]
	public void RunsAFullDayWhenItEndsAtTheTimeItStarts()
	{
		TradingSession session = CreateSession(8, 0, London, 8, 0, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 15, 8, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 16, 8, 0, 0), period.End);
	}

	[Fact]
	public void EndsAtItsEndInAnotherZoneThanItsStart()
	{
		// 09:00 in Tokyo is 00:00 UTC.
		TradingSession session = CreateSession(9, 0, Tokyo, 16, 30, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 15, 0, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 15, 16, 30, 0), period.End);
	}

	[Fact]
	public void EndsOnTheDayBeforeOnTheClockOfItsEndZoneWhenThatIsTheFirstEndAfterItsStart()
	{
		// 01:00 in Tokyo on the 15th is 16:00 UTC on the 14th, when it is 16:00 in London, still on the 14th.
		TradingSession session = CreateSession(1, 0, Tokyo, 20, 0, London);

		TradingSessionPeriod period = session.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Equal(new DateTime(2026, 1, 14, 16, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 14, 20, 0, 0), period.End);
	}

	[Fact]
	public void GivesThePeriodOfTheDayAsTheLastStartingBeforeAnInstantAfterItsStart()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetLastPeriodStartingBefore(new DateTime(2026, 1, 15, 20, 0, 0, DateTimeKind.Utc));

		Assert.Equal(new DateTime(2026, 1, 15, 8, 0, 0), period.Start);
		Assert.Equal(new DateTime(2026, 1, 15, 16, 30, 0), period.End);
	}

	[Fact]
	public void GivesThePeriodOfTheDayBeforeAsTheLastStartingBeforeAnInstantBeforeTheStartOfTheDay()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetLastPeriodStartingBefore(new DateTime(2026, 1, 15, 7, 0, 0, DateTimeKind.Utc));

		Assert.Equal(new DateTime(2026, 1, 14, 8, 0, 0), period.Start);
	}

	[Fact]
	public void GivesThePeriodOfTheDayBeforeAsTheLastStartingBeforeTheStartOfTheDay()
	{
		TradingSession session = CreateSession(8, 0, London, 16, 30, London);

		TradingSessionPeriod period = session.GetLastPeriodStartingBefore(new DateTime(2026, 1, 15, 8, 0, 0, DateTimeKind.Utc));

		Assert.Equal(new DateTime(2026, 1, 14, 8, 0, 0), period.Start);
	}

	[Fact]
	public void GivesTheLastPeriodStartingBeforeAnInstantOnTheClockOfItsStartZone()
	{
		// Sydney is at UTC+11 in January: at 22:00 UTC on the 14th, it is 09:00 on the 15th there, after the start of the
		// session of the 15th, at 21:00 UTC on the 14th.
		TradingSession session = CreateSession(8, 0, Sydney, 16, 0, Sydney);

		TradingSessionPeriod period = session.GetLastPeriodStartingBefore(new DateTime(2026, 1, 14, 22, 0, 0, DateTimeKind.Utc));

		Assert.Equal(new DateTime(2026, 1, 14, 21, 0, 0), period.Start);
	}

	private static TradingSession CreateSession(int startHour, int startMinute, TimeZoneInfo startTimeZone,
		int endHour, int endMinute, TimeZoneInfo endTimeZone)
	{
		ZonedTime start = new(new TimeOnly(startHour, startMinute), startTimeZone);
		ZonedTime end = new(new TimeOnly(endHour, endMinute), endTimeZone);

		return new TradingSession("Test", start, end);
	}
}