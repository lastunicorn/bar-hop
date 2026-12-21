using DustInTheWind.TradingBacktest.Domain.Sessions;

namespace DustInTheWind.TradingBacktest.Domain.Tests.Sessions;

/// <summary>
/// The tests of <see cref="KnownTradingSessions"/>.
/// </summary>
public sealed class KnownTradingSessionsTests
{
	[Fact]
	public void HoldsEveryKnownSession()
	{
		TradingSession[] expectedSessions =
		[
			KnownTradingSessions.Tokyo,
			KnownTradingSessions.Asia,
			KnownTradingSessions.London,
			KnownTradingSessions.Europe,
			KnownTradingSessions.NewYork,
			KnownTradingSessions.America
		];

		Assert.Equal(expectedSessions, KnownTradingSessions.All);
	}

	[Fact]
	public void NamesTheSessions()
	{
		IEnumerable<string> names = KnownTradingSessions.All.Select(x => x.Name);

		Assert.Equal(["Tokyo", "Asia", "London", "Europe", "New York", "America"], names);
	}

	[Theory]
	[InlineData("Tokyo", 1, "00:00", "06:30")]
	[InlineData("Tokyo", 7, "00:00", "06:30")]
	[InlineData("Asia", 1, "00:00", "09:00")]
	[InlineData("Asia", 7, "00:00", "09:00")]
	[InlineData("London", 1, "08:00", "16:30")]
	[InlineData("London", 7, "07:00", "15:30")]
	[InlineData("Europe", 1, "08:00", "17:00")]
	[InlineData("Europe", 7, "07:00", "16:00")]
	[InlineData("New York", 1, "14:30", "21:00")]
	[InlineData("New York", 7, "13:30", "20:00")]
	[InlineData("America", 1, "13:00", "22:00")]
	[InlineData("America", 7, "12:00", "21:00")]
	public void RunsAtItsHoursInUtcInWinterAndInSummer(string name, int month, string start, string end)
	{
		DateOnly date = new(2026, month, 15);
		TradingSession session = KnownTradingSessions.All.Single(x => x.Name == name);

		TradingSessionPeriod period = session.GetPeriodStartingOn(date);

		Assert.Equal(date.ToDateTime(TimeOnly.Parse(start)), period.Start);
		Assert.Equal(date.ToDateTime(TimeOnly.Parse(end)), period.End);
	}

	[Fact]
	public void SelectsTheSessionsHavingTheNames()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["London", "New York"]);

		Assert.Equal([KnownTradingSessions.London, KnownTradingSessions.NewYork], selection.Sessions);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void SelectsOneSession()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["Asia"]);

		Assert.Equal([KnownTradingSessions.Asia], selection.Sessions);
	}

	[Fact]
	public void IgnoresTheCaseOfTheNames()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["new YORK"]);

		Assert.Equal([KnownTradingSessions.NewYork], selection.Sessions);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void SelectsTheSessionsInTheOrderOfAll()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["America", "Tokyo"]);

		Assert.Equal([KnownTradingSessions.Tokyo, KnownTradingSessions.America], selection.Sessions);
	}

	[Fact]
	public void SelectsASessionOnceWhenItsNameIsGivenTwice()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["London", "LONDON"]);

		Assert.Equal([KnownTradingSessions.London], selection.Sessions);
	}

	[Fact]
	public void SelectsNothingFromNoNames()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select([]);

		Assert.Empty(selection.Sessions);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void ReturnsTheNamesNoKnownSessionHasInTheOrderTheyWereGiven()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["Sydney", "London", "Frankfurt"]);

		Assert.Equal([KnownTradingSessions.London], selection.Sessions);
		Assert.Equal(["Sydney", "Frankfurt"], selection.UnknownNames);
	}

	[Fact]
	public void ReturnsAnUnknownNameOnceWhenItIsGivenTwice()
	{
		TradingSessionSelection selection = KnownTradingSessions.Select(["Sydney", "sydney"]);

		Assert.Equal(["Sydney"], selection.UnknownNames);
	}
}