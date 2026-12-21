using DustInTheWind.TradingBacktest.UseCases.ListSessions;

namespace DustInTheWind.TradingBacktest.UseCases.Tests.ListSessions;

/// <summary>
/// The tests of <see cref="ListSessionsUseCase"/>, on the known sessions of the domain.
/// </summary>
public sealed class ListSessionsUseCaseTests
{
	private static readonly DateOnly WinterDay = new(2026, 1, 15);

	private static readonly DateOnly SummerDay = new(2026, 7, 15);

	private readonly ListSessionsUseCase useCase = new();

	[Fact]
	public void ListsEveryKnownSessionInTheOrderTheyStartThenEndWhenTheInputNamesNone()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(WinterDay, []));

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
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(WinterDay, ["new york", "London"]));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		Assert.Equal(["London", "New York"], success.Sessions.Select(x => x.Name));
	}

	[Fact]
	public void ListsTheSessionsAsTheyRunOnTheDayInTheInput()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(SummerDay, ["London"]));

		ListSessionsResult.SuccessResult success = Assert.IsType<ListSessionsResult.SuccessResult>(result);
		SessionRow expectedSession = new("London", Utc(2026, 7, 15, 7, 0), Utc(2026, 7, 15, 15, 30), new TimeOnly(8, 0),
			"Europe/London", new TimeOnly(16, 30), "Europe/London");
		Assert.Equal([expectedSession], success.Sessions);
	}

	[Fact]
	public void ReturnsSessionNotFoundWithTheUnknownAndTheKnownNamesWhenANameIsTheNameOfNoKnownSession()
	{
		ListSessionsResult result = useCase.Execute(new ListSessionsInput(WinterDay, ["Sydney", "London", "Frankfurt"]));

		ListSessionsResult.SessionNotFoundResult sessionNotFound = Assert.IsType<ListSessionsResult.SessionNotFoundResult>(result);
		Assert.Equal(["Sydney", "Frankfurt"], sessionNotFound.UnknownSessionNames);
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], sessionNotFound.KnownSessionNames);
	}

	private static DateTime Utc(int year, int month, int day, int hour, int minute)
	{
		return new DateTime(year, month, day, hour, minute, 0, DateTimeKind.Utc);
	}
}