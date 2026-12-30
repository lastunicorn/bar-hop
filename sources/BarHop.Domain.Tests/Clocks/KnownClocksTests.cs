using System.Globalization;
using DustInTheWind.BarHop.Domain.Clocks;

namespace DustInTheWind.BarHop.Domain.Tests.Clocks;

/// <summary>
/// The tests of <see cref="KnownClocks"/>, against New York's clock of the system's tz database.
/// </summary>
public sealed class KnownClocksTests
{
	private static readonly TimeZoneInfo NewYorkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	[Theory]
	[InlineData(1990)]
	[InlineData(2000)]
	[InlineData(2006)]
	[InlineData(2007)]
	[InlineData(2020)]
	[InlineData(2021)]
	[InlineData(2022)]
	[InlineData(2023)]
	[InlineData(2024)]
	[InlineData(2025)]
	[InlineData(2026)]
	public void ReadsNewYorkCloseTimeAsNewYorksPlusSevenHoursEveryQuarterOfAnHourOfAYear(int year)
	{
		DateTime instant = new(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		DateTime nextYear = instant.AddYears(1);

		for (; instant < nextYear; instant = instant.AddMinutes(15))
		{
			DateTime expectedTime = TimeZoneInfo.ConvertTimeFromUtc(instant, NewYorkTimeZone).AddHours(7);

			Assert.Equal(expectedTime, TimeZoneInfo.ConvertTimeFromUtc(instant, KnownClocks.NewYorkClose));
		}
	}

	[Theory]
	[InlineData("2026-01-05 00:00", "2026-01-04 22:00")] // Winter: UTC+2.
	[InlineData("2026-07-06 00:00", "2026-07-05 21:00")] // Summer: UTC+3.
	[InlineData("2026-03-23 00:00", "2026-03-22 21:00")] // On American summer time, before the European one.
	[InlineData("2026-11-02 00:00", "2026-11-01 22:00")] // Back on winter time, the day after the first Sunday of November.
	public void GivesTheInstantOfANewYorkCloseTime(string time, string expectedInstant)
	{
		DateTime instant = TimeZoneInfo.ConvertTimeToUtc(ParseTime(time), KnownClocks.NewYorkClose);

		Assert.Equal(ParseTime(expectedInstant), instant);
	}

	[Theory]
	[InlineData("2026-03-08 09:30")] // The clock goes from 09:00 to 10:00, as New York's goes from 02:00 to 03:00.
	[InlineData("2006-04-02 09:30")] // On the first Sunday of April, before 2007.
	public void SkipsTheHourDaylightSavingTimeStartsAt(string time)
	{
		Assert.True(KnownClocks.NewYorkClose.IsInvalidTime(ParseTime(time)));
	}

	[Theory]
	[InlineData("2026-11-01 08:30")] // The clock goes back from 09:00 to 08:00, as New York's from 02:00 to 01:00.
	[InlineData("2006-10-29 08:30")] // On the last Sunday of October, before 2007.
	public void ReadsTwiceTheHourBeforeDaylightSavingTimeEnds(string time)
	{
		Assert.True(KnownClocks.NewYorkClose.IsAmbiguousTime(ParseTime(time)));
	}

	[Fact]
	public void NamesNewYorkCloseTimeNyClose()
	{
		Assert.Equal("ny-close", KnownClocks.NewYorkClose.Id);
	}

	private static DateTime ParseTime(string time)
	{
		return DateTime.ParseExact(time, "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
	}
}