using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.Domain.Tests.Sessions;

/// <summary>
/// The tests of <see cref="SessionBar"/>, on sessions of their own, in January unless said otherwise, when London's
/// clock is on UTC.
/// </summary>
public sealed class SessionBarTests
{
	private static readonly TimeZoneInfo London = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	/// <summary>
	/// 08:00-16:30 in London.
	/// </summary>
	private static readonly TradingSession Day = CreateSession("Day", 8, 0, London, 16, 30, London);

	/// <summary>
	/// 08:00-17:00 in London: starting with <see cref="Day"/>, and ending after it.
	/// </summary>
	private static readonly TradingSession LongDay = CreateSession("Long day", 8, 0, London, 17, 0, London);

	/// <summary>
	/// 13:00-15:00 in London: starting after <see cref="Day"/>, and ending before it.
	/// </summary>
	private static readonly TradingSession Afternoon = CreateSession("Afternoon", 13, 0, London, 15, 0, London);

	/// <summary>
	/// 22:00-02:00 UTC: running past midnight.
	/// </summary>
	private static readonly TradingSession Night = CreateSession("Night", 22, 0, TimeZoneInfo.Utc, 2, 0, TimeZoneInfo.Utc);

	[Fact]
	public void MakesTheBarOfAPeriodFromTheOpenOfItsFirstBarTheExtremesAndTheCloseOfItsLastBar()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 8, 0), 1.1000m, 1.1010m, 1.0995m, 1.1005m),
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1005m, 1.1030m, 1.1000m, 1.1020m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1020m, 1.1025m, 1.0980m, 1.0990m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Same(Day, sessionBar.Period.Session);
		Assert.Equal(Utc(2026, 1, 15, 8, 0), sessionBar.Period.Start);
		Assert.Equal(Utc(2026, 1, 15, 16, 30), sessionBar.Period.End);
		Assert.Equal(1.1000m, sessionBar.Open);
		Assert.Equal(1.1030m, sessionBar.High);
		Assert.Equal(1.0980m, sessionBar.Low);
		Assert.Equal(1.0990m, sessionBar.Close);
		Assert.Equal(3, sessionBar.BarCount);
	}

	[Fact]
	public void TakesTheOpenFromTheEarliestBarAndTheCloseFromTheLatestWhenTheBarsAreOutOfOrder()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1005m, 1.1030m, 1.1000m, 1.1020m),
			CreateBar(Utc(2026, 1, 15, 15, 0), 1.1020m, 1.1025m, 1.0980m, 1.0990m),
			CreateBar(Utc(2026, 1, 15, 8, 0), 1.1000m, 1.1010m, 1.0995m, 1.1005m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Equal(1.1000m, sessionBar.Open);
		Assert.Equal(1.0990m, sessionBar.Close);
	}

	[Fact]
	public void PlacesBarsOutOfOrderInThePeriodsOfTheirDays()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1005m, 1.1030m, 1.1000m, 1.1020m),
			CreateBar(Utc(2026, 1, 14, 12, 0), 1.2000m, 1.2000m, 1.2000m, 1.2000m),
			CreateBar(Utc(2026, 1, 15, 9, 0), 1.1000m, 1.1010m, 1.0995m, 1.1005m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		Assert.Equal([Utc(2026, 1, 14, 8, 0), Utc(2026, 1, 15, 8, 0)], sessionBars.Select(x => x.Period.Start));
		Assert.Equal([1, 2], sessionBars.Select(x => x.BarCount));
		Assert.Equal(1.1000m, sessionBars[1].Open);
		Assert.Equal(1.1020m, sessionBars[1].Close);
	}

	[Fact]
	public void OpensWithTheFirstAndClosesWithTheLastOfTheBarsAtTheSameTimeCountingEach()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1000m, 1.1010m, 1.0990m, 1.1001m),
			CreateBar(Utc(2026, 1, 15, 12, 0), 1.1002m, 1.1010m, 1.0990m, 1.1003m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Equal(1.1000m, sessionBar.Open);
		Assert.Equal(1.1003m, sessionBar.Close);
		Assert.Equal(2, sessionBar.BarCount);
	}

	[Fact]
	public void CountsTheBarStartingAtTheStartOfAPeriodButNotTheOneStartingAtItsEnd()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 8, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 16, 29), 1.1001m, 1.1001m, 1.1001m, 1.1001m),
			CreateBar(Utc(2026, 1, 15, 16, 30), 1.1002m, 1.1002m, 1.1002m, 1.1002m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Equal(1.1000m, sessionBar.Open);
		Assert.Equal(1.1001m, sessionBar.Close);
		Assert.Equal(2, sessionBar.BarCount);
	}

	[Fact]
	public void LeavesOutTheBarsOutsideEveryPeriod()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 7, 59), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 20, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		Assert.Empty(sessionBars);
	}

	[Fact]
	public void GivesNoBarToAPeriodWithoutBars()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 14, 12, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 16, 12, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		Assert.Equal([Utc(2026, 1, 14, 8, 0), Utc(2026, 1, 16, 8, 0)], sessionBars.Select(x => x.Period.Start));
	}

	[Fact]
	public void CountsABarInTheOverlappingPeriodsOfEachSession()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 14, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 15, 16, 45), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day, LongDay, Afternoon], bars);

		Assert.Equal(["Day", "Long day", "Afternoon"], sessionBars.Select(x => x.Period.Session.Name));
		Assert.Equal([1, 2, 1], sessionBars.Select(x => x.BarCount));
	}

	[Fact]
	public void OrdersTheBarsByTheStartOfTheirPeriodsThenByTheirEndThenByTheOrderOfTheSessions()
	{
		TradingSession sameDay = CreateSession("Same day", 8, 0, London, 16, 30, London);
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 14, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 16, 9, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Afternoon, LongDay, sameDay, Day], bars);

		(string, DateTime)[] expectedPeriods =
		[
			("Same day", Utc(2026, 1, 15, 8, 0)),
			("Day", Utc(2026, 1, 15, 8, 0)),
			("Long day", Utc(2026, 1, 15, 8, 0)),
			("Afternoon", Utc(2026, 1, 15, 13, 0)),
			("Same day", Utc(2026, 1, 16, 8, 0)),
			("Day", Utc(2026, 1, 16, 8, 0)),
			("Long day", Utc(2026, 1, 16, 8, 0))
		];
		Assert.Equal(expectedPeriods, sessionBars.Select(x => (x.Period.Session.Name, x.Period.Start)));
	}

	[Fact]
	public void PlacesABarAfterMidnightInThePeriodStartingTheDayBefore()
	{
		Bar[] bars =
		[
			CreateBar(Utc(2026, 1, 15, 23, 0), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 1, 16, 1, 0), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Night], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Equal(Utc(2026, 1, 15, 22, 0), sessionBar.Period.Start);
		Assert.Equal(Utc(2026, 1, 16, 2, 0), sessionBar.Period.End);
		Assert.Equal(2, sessionBar.BarCount);
	}

	[Fact]
	public void FollowsTheStartOfASessionAcrossAChangeOfTheClock()
	{
		// London's clock moves forward on the 29th of March 2026, so that 08:00 there is 08:00 UTC before and 07:00 UTC
		// after.
		Bar[] bars =
		[
			CreateBar(Utc(2026, 3, 27, 7, 30), 1.1000m, 1.1000m, 1.1000m, 1.1000m),
			CreateBar(Utc(2026, 3, 30, 7, 30), 1.1001m, 1.1001m, 1.1001m, 1.1001m)
		];

		IReadOnlyList<SessionBar> sessionBars = SessionBar.Aggregate([Day], bars);

		SessionBar sessionBar = Assert.Single(sessionBars);
		Assert.Equal(Utc(2026, 3, 30, 7, 0), sessionBar.Period.Start);
	}

	[Fact]
	public void ThrowsWhenTheLowIsAboveTheHigh()
	{
		TradingSessionPeriod period = Day.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Throws<ArgumentException>(() => new SessionBar(period, 1.1000m, 1.1000m, 1.1010m, 1.1000m, 1));
	}

	[Fact]
	public void ThrowsWhenTheOpenIsOutsideTheLowHighRange()
	{
		TradingSessionPeriod period = Day.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Throws<ArgumentException>(() => new SessionBar(period, 1.1020m, 1.1010m, 1.1000m, 1.1005m, 1));
	}

	[Fact]
	public void ThrowsWhenTheCloseIsOutsideTheLowHighRange()
	{
		TradingSessionPeriod period = Day.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Throws<ArgumentException>(() => new SessionBar(period, 1.1005m, 1.1010m, 1.1000m, 1.0990m, 1));
	}

	[Fact]
	public void ThrowsWhenItIsMadeOfNoBar()
	{
		TradingSessionPeriod period = Day.GetPeriodStartingOn(new DateOnly(2026, 1, 15));

		Assert.Throws<ArgumentException>(() => new SessionBar(period, 1.1005m, 1.1010m, 1.1000m, 1.1005m, 0));
	}

	private static TradingSession CreateSession(string name, int startHour, int startMinute, TimeZoneInfo startTimeZone,
		int endHour, int endMinute, TimeZoneInfo endTimeZone)
	{
		ZonedTime start = new(new TimeOnly(startHour, startMinute), startTimeZone);
		ZonedTime end = new(new TimeOnly(endHour, endMinute), endTimeZone);

		return new TradingSession(name, start, end);
	}

	private static Bar CreateBar(DateTime time, decimal open, decimal high, decimal low, decimal close)
	{
		return new Bar(time, open, high, low, close, null, null, null);
	}

	private static DateTime Utc(int year, int month, int day, int hour, int minute)
	{
		return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
	}
}