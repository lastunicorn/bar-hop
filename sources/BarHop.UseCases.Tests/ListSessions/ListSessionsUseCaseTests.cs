using DustInTheWind.BarHop.Testing.Fakes;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.UseCases.Tests.ListSessions;

/// <summary>
/// The tests of <see cref="ListSessionsUseCase"/>, on the known sessions of the domain, with a clock stopped on a day that
/// no other test gives.
/// </summary>
public sealed class ListSessionsUseCaseTests
{
	private static readonly DateOnly WinterDay = new(2026, 1, 15);

	private static readonly DateOnly SummerDay = new(2026, 7, 15);

	/// <summary>
	/// The time of the clock: noon in UTC, so that the zones 14 hours east and west of it are on the day after and before.
	/// </summary>
	private static readonly DateTime Now = Utc(2026, 3, 10, 12, 0);

	private readonly ListSessionsUseCase useCase = new(new FakeClock(Now));

	[Fact]
	public void ListsEveryKnownSessionInTheOrderTheyStartThenEndWhenTheInputNamesNone()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), [], null));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		SessionRow[] expectedSessions =
		[
			new("Tokyo", Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 15, 6, 30), new TimeOnly(9, 0), "Asia/Tokyo", new TimeOnly(15, 30), "Asia/Tokyo"),
			new("Asia", Utc(2026, 1, 15, 0, 0), Utc(2026, 1, 15, 9, 0), new TimeOnly(9, 0), "Asia/Tokyo", new TimeOnly(18, 0), "Asia/Tokyo"),
			new("London", Utc(2026, 1, 15, 8, 0), Utc(2026, 1, 15, 16, 30), new TimeOnly(8, 0), "Europe/London", new TimeOnly(16, 30), "Europe/London"),
			new("Europe", Utc(2026, 1, 15, 8, 0), Utc(2026, 1, 15, 17, 0), new TimeOnly(8, 0), "Europe/London", new TimeOnly(17, 0), "Europe/London"),
			new("America", Utc(2026, 1, 15, 13, 0), Utc(2026, 1, 15, 22, 0), new TimeOnly(8, 0), "America/New_York", new TimeOnly(17, 0), "America/New_York"),
			new("New York", Utc(2026, 1, 15, 14, 30), Utc(2026, 1, 15, 21, 0), new TimeOnly(9, 30), "America/New_York", new TimeOnly(16, 0), "America/New_York")
		];
		Assert.Equal(expectedSessions, success.Sessions);
	}

	[Fact]
	public void ListsTheSessionsNamedInTheInputIgnoringCase()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["new york", "London"], null));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(["London", "New York"], success.Sessions.Select(x => x.Name));
	}

	[Fact]
	public void ListsTheSessionsAsTheyRunOnTheDayInTheInputWithThatDay()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(SummerDay), ["London"], null));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(SummerDay, success.Date);
		SessionRow expectedSession = new("London", Utc(2026, 7, 15, 7, 0), Utc(2026, 7, 15, 15, 30), new TimeOnly(8, 0),
			"Europe/London", new TimeOnly(16, 30), "Europe/London");
		Assert.Equal([expectedSession], success.Sessions);
	}

	[Theory]
	[InlineData(null, 0, 10)]
	[InlineData("UTC+14", 0, 11)]
	[InlineData("Pacific/Kiritimati", 0, 11)]
	[InlineData("UTC-14", 0, 9)]
	[InlineData(null, -1, 9)]
	[InlineData(null, 1, 11)]
	[InlineData("UTC+14", -1, 10)]
	[InlineData("UTC-14", 1, 10)]
	public void ListsTheSessionsStartingOnTheDayCountedFromTodayOnTheClockOfTheTimeZoneInTheInput(string? timeZone,
		int daysFromToday, int expectedDay)
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.FromToday(daysFromToday), [], timeZone));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		DateOnly expectedDate = new(2026, 3, expectedDay);
		Assert.Equal(expectedDate, success.Date);
		ListSessionsResult.SuccessResult expectedSuccess = Assert.IsType<ListSessionsResult.SuccessResult>(
			useCase.Execute(new ListSessionsInput(StartDay.OnDate(expectedDate), [], timeZone)));
		Assert.Equal(expectedSuccess.Sessions, success.Sessions);
	}

	[Fact]
	public void GivesTheInstantsInUtcWhenTheInputNamesNoTimeZone()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], null));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal("UTC", success.TimeZone);
		Assert.Equal(Utc(2026, 1, 15, 8, 0), success.Sessions[0].Start);
	}

	[Fact]
	public void GivesTheInstantsOnTheClockOfTheTimeZoneInTheInputKeepingTheLocalHours()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], "Asia/Tokyo"));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal("Asia/Tokyo", success.TimeZone);
		SessionRow expectedSession = new("London", ZoneTime(2026, 1, 15, 17, 0), ZoneTime(2026, 1, 16, 1, 30),
			new TimeOnly(8, 0), "Europe/London", new TimeOnly(16, 30), "Europe/London");
		Assert.Equal([expectedSession], success.Sessions);
	}

	[Theory]
	[InlineData(1, 0)]
	[InlineData(7, 1)]
	public void GivesTheInstantsAtTheOffsetTheTimeZoneHasOnTheDay(int month, int expectedHour)
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(new DateOnly(2026, month, 15)), ["Tokyo"], "Europe/London"));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(ZoneTime(2026, month, 15, expectedHour, 0), success.Sessions[0].Start);
	}

	[Fact]
	public void FindsTheTimeZoneIgnoringCase()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], "europe/bucharest"));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal("Europe/Bucharest", success.TimeZone);
		Assert.Equal(ZoneTime(2026, 1, 15, 10, 0), success.Sessions[0].Start);
	}

	[Theory]
	[InlineData("UTC+2", "UTC+02:00", 15, 10, 0)]
	[InlineData("utc+02", "UTC+02:00", 15, 10, 0)]
	[InlineData("UTC+05:30", "UTC+05:30", 15, 13, 30)]
	[InlineData("UTC-3", "UTC-03:00", 15, 5, 0)]
	[InlineData("UTC-02", "UTC-02:00", 15, 6, 0)]
	[InlineData("UTC-0", "UTC+00:00", 15, 8, 0)]
	[InlineData("UTC+14", "UTC+14:00", 15, 22, 0)]
	[InlineData("UTC-14:00", "UTC-14:00", 14, 18, 0)]
	public void GivesTheInstantsAtTheOffsetFromUtcInTheInput(string timeZone, string expectedTimeZone, int expectedDay,
		int expectedHour, int expectedMinute)
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], timeZone));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(expectedTimeZone, success.TimeZone);
		Assert.Equal(ZoneTime(2026, 1, expectedDay, expectedHour, expectedMinute), success.Sessions[0].Start);
	}

	[Fact]
	public void KeepsTheOffsetFromUtcAllYear()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(SummerDay), ["London"], "UTC+2"));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(ZoneTime(2026, 7, 15, 9, 0), success.Sessions[0].Start);
	}

	[Theory]
	[InlineData("ny-close")]
	[InlineData("NY-Close")]
	public void GivesTheInstantsOnNewYorkCloseTimeForNyCloseIgnoringCase(string timeZone)
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], timeZone));

		// London opens at 08:00 UTC in winter, 10:00 on New York close time, at UTC+2.
		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal("ny-close", success.TimeZone);
		Assert.Equal(ZoneTime(2026, 1, 15, 10, 0), success.Sessions[0].Start);
	}

	[Theory]
	[InlineData("UTC+15")]
	[InlineData("UTC+14:30")]
	[InlineData("UTC+2:7")]
	[InlineData("UTC+2:60")]
	[InlineData("UTC+123")]
	[InlineData("UTC+")]
	[InlineData("UTC 2")]
	[InlineData("GMT+2")]
	public void ReturnsTimeZoneNotFoundWhenAnOffsetFromUtcIsBeyond14HoursOrMalformed(string timeZone)
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], timeZone));

		ListSessionsResult.TimeZoneNotFoundResult timeZoneNotFound = Assert.IsType<ListSessionsResult.TimeZoneNotFoundResult>(result);
		Assert.Equal(timeZone, timeZoneNotFound.TimeZone);
	}

	[Fact]
	public void ReturnsTimeZoneNotFoundWithTheIdWhenNoTimeZoneHasTheIdInTheInput()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["London"], "Nowhere/City"));

		ListSessionsResult.TimeZoneNotFoundResult timeZoneNotFound = Assert.IsType<ListSessionsResult.TimeZoneNotFoundResult>(result);
		Assert.Equal("Nowhere/City", timeZoneNotFound.TimeZone);
	}

	[Fact]
	public void ReturnsSessionNotFoundWithTheUnknownAndTheKnownNamesWhenANameIsTheNameOfNoKnownSession()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(StartDay.OnDate(WinterDay), ["Sydney", "London", "Frankfurt"], null));

		ListSessionsResult.SessionNotFoundResult sessionNotFound = Assert.IsType<ListSessionsResult.SessionNotFoundResult>(result);
		Assert.Equal(["Sydney", "Frankfurt"], sessionNotFound.UnknownSessionNames);
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], sessionNotFound.KnownSessionNames);
	}

	private static DateTime Utc(int year, int month, int day, int hour, int minute)
	{
		return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
	}

	/// <summary>
	/// A time on the clock of the time zone asked for.
	/// </summary>
	private static DateTime ZoneTime(int year, int month, int day, int hour, int minute)
	{
		return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Unspecified);
	}
}