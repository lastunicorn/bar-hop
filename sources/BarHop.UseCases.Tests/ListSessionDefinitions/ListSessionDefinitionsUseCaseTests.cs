using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

namespace DustInTheWind.BarHop.UseCases.Tests.ListSessionDefinitions;

/// <summary>
/// The tests of <see cref="ListSessionDefinitionsUseCase"/>, on the known sessions of the domain.
/// </summary>
public sealed class ListSessionDefinitionsUseCaseTests
{
	private readonly ListSessionDefinitionsUseCase useCase = new();

	[Fact]
	public void ListsEveryKnownSessionByItsHoursInTheOrderTheyAreKnownWhenTheInputNamesNone()
	{
		ListSessionDefinitionsResult result = useCase.Execute(new ListSessionDefinitionsInput([]));

		ListSessionDefinitionsResult.SuccessResult success = Assert.IsType<ListSessionDefinitionsResult.SuccessResult>(result);
		SessionDefinitionRow[] expectedSessions =
		[
			new("Tokyo", new TimeOnly(9, 0), "Asia/Tokyo", new TimeOnly(15, 30), "Asia/Tokyo"),
			new("Asia", new TimeOnly(9, 0), "Asia/Tokyo", new TimeOnly(18, 0), "Asia/Tokyo"),
			new("London", new TimeOnly(8, 0), "Europe/London", new TimeOnly(16, 30), "Europe/London"),
			new("Europe", new TimeOnly(8, 0), "Europe/London", new TimeOnly(17, 0), "Europe/London"),
			new("New York", new TimeOnly(9, 30), "America/New_York", new TimeOnly(16, 0), "America/New_York"),
			new("America", new TimeOnly(8, 0), "America/New_York", new TimeOnly(17, 0), "America/New_York")
		];
		Assert.Equal(expectedSessions, success.Sessions);
	}

	[Fact]
	public void ListsTheSessionsNamedInTheInputIgnoringCaseInTheOrderTheyAreKnown()
	{
		ListSessionDefinitionsResult result = useCase.Execute(new ListSessionDefinitionsInput(["new york", "Tokyo"]));

		ListSessionDefinitionsResult.SuccessResult success = Assert.IsType<ListSessionDefinitionsResult.SuccessResult>(result);
		Assert.Equal(["Tokyo", "New York"], success.Sessions.Select(x => x.Name));
	}

	[Fact]
	public void ReturnsSessionNotFoundWithTheUnknownAndTheKnownNamesWhenANameIsTheNameOfNoKnownSession()
	{
		ListSessionDefinitionsResult result = useCase.Execute(new ListSessionDefinitionsInput(["Sydney", "London", "Frankfurt"]));

		ListSessionDefinitionsResult.SessionNotFoundResult sessionNotFound =
			Assert.IsType<ListSessionDefinitionsResult.SessionNotFoundResult>(result);
		Assert.Equal(["Sydney", "Frankfurt"], sessionNotFound.UnknownSessionNames);
		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], sessionNotFound.KnownSessionNames);
	}
}