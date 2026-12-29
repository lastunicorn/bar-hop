namespace DustInTheWind.BarHop.Domain.Tests;

/// <summary>
/// The tests of <see cref="Timeframe"/>.
/// </summary>
public sealed class TimeframeTests
{
	private static readonly Timeframe FiveMinutes = new(TimeSpan.FromMinutes(5));

	[Theory]
	[InlineData("1m", 1)]
	[InlineData("5m", 5)]
	[InlineData("15m", 15)]
	[InlineData("1h", 60)]
	[InlineData("4h", 240)]
	[InlineData("1d", 1440)]
	public void ReadsAWholeNumberOfMinutesHoursOrDays(string text, int expectedMinutes)
	{
		bool isTimeframe = Timeframe.TryParse(text, out Timeframe? timeframe);

		Assert.True(isTimeframe);
		Assert.Equal(TimeSpan.FromMinutes(expectedMinutes), timeframe?.Duration);
	}

	[Theory]
	[InlineData("")]
	[InlineData("5")]
	[InlineData("m")]
	[InlineData("0m")]
	[InlineData("-5m")]
	[InlineData("+5m")]
	[InlineData(" 5m")]
	[InlineData("5 m")]
	[InlineData("5m ")]
	[InlineData("5min")]
	[InlineData("5M")]
	[InlineData("1w")]
	[InlineData("99999999999m")]
	public void DoesNotReadATextOutOfTheForm(string text)
	{
		bool isTimeframe = Timeframe.TryParse(text, out Timeframe? timeframe);

		Assert.False(isTimeframe);
		Assert.Null(timeframe);
	}

	[Theory]
	[InlineData("7m")]
	[InlineData("7h")]
	[InlineData("2d")]
	[InlineData("2000000000d")]
	public void DoesNotReadADurationThatDoesNotDivideADay(string text)
	{
		bool isTimeframe = Timeframe.TryParse(text, out Timeframe? timeframe);

		Assert.False(isTimeframe);
		Assert.Null(timeframe);
	}

	[Fact]
	public void ThrowsWhenTheDurationIsNotPositive()
	{
		Assert.Throws<ArgumentException>(() => new Timeframe(TimeSpan.Zero));
	}

	[Fact]
	public void ThrowsWhenTheDurationDoesNotDivideADay()
	{
		Assert.Throws<ArgumentException>(() => new Timeframe(TimeSpan.FromMinutes(7)));
	}

	[Theory]
	[InlineData("15m", 5)]
	[InlineData("5m", 5)]
	[InlineData("1h", 1)]
	[InlineData("1d", 240)]
	public void IsAMultipleOfADurationThatFitsInItAWholeNumberOfTimes(string text, int minutes)
	{
		Timeframe.TryParse(text, out Timeframe? timeframe);

		Assert.True(timeframe!.IsMultipleOf(TimeSpan.FromMinutes(minutes)));
	}

	[Theory]
	[InlineData("10m", 4)]
	[InlineData("1m", 5)]
	[InlineData("1d", 7 * 1440)]
	public void IsNotAMultipleOfADurationThatDoesNotFitInItAWholeNumberOfTimes(string text, int minutes)
	{
		Timeframe.TryParse(text, out Timeframe? timeframe);

		Assert.False(timeframe!.IsMultipleOf(TimeSpan.FromMinutes(minutes)));
	}

	[Fact]
	public void IsAMultipleOfADurationOfSeconds()
	{
		Assert.True(FiveMinutes.IsMultipleOf(TimeSpan.FromSeconds(1)));
	}

	[Fact]
	public void ThrowsWhenTheDurationItIsAMultipleOfIsNotPositive()
	{
		Assert.Throws<ArgumentException>(() => FiveMinutes.IsMultipleOf(TimeSpan.Zero));
	}

	[Fact]
	public void MergesTheBarsOfAPeriodIntoOneBar()
	{
		Bar[] bars =
		[
			CreateBar(0, 1.10000m, 1.10020m, 1.09990m, 1.10010m),
			CreateBar(1, 1.10010m, 1.10050m, 1.10000m, 1.10040m),
			CreateBar(2, 1.10040m, 1.10045m, 1.09970m, 1.09980m),
			CreateBar(3, 1.09980m, 1.10000m, 1.09975m, 1.09995m),
			CreateBar(4, 1.09995m, 1.10030m, 1.09990m, 1.10025m)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Equal(new DateTime(2026, 1, 5, 0, 0, 0), bar.Time);
		Assert.Equal(1.10000m, bar.Open);
		Assert.Equal(1.10050m, bar.High);
		Assert.Equal(1.09970m, bar.Low);
		Assert.Equal(1.10025m, bar.Close);
	}

	[Fact]
	public void StartsEachPeriodAtAWholeNumberOfTimeframesFromMidnight()
	{
		Bar[] bars =
		[
			CreateBar(3),
			CreateBar(4),
			CreateBar(5),
			CreateBar(9),
			CreateBar(10)
		];

		List<DateTime> times = FiveMinutes.Resample(bars)
			.Select(x => x.Time)
			.ToList();

		DateTime[] expectedTimes =
		[
			new(2026, 1, 5, 0, 0, 0),
			new(2026, 1, 5, 0, 5, 0),
			new(2026, 1, 5, 0, 10, 0)
		];
		Assert.Equal(expectedTimes, times);
	}

	[Fact]
	public void KeepsTheKindOfTheBarsTimes()
	{
		Bar[] bars = [CreateBar(new DateTime(2026, 1, 5, 0, 3, 0, DateTimeKind.Utc))];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Equal(DateTimeKind.Utc, bar.Time.Kind);
	}

	[Fact]
	public void GivesNoBarForAPeriodWithNoBars()
	{
		Bar[] bars =
		[
			CreateBar(0),
			CreateBar(12)
		];

		List<DateTime> times = FiveMinutes.Resample(bars)
			.Select(x => x.Time)
			.ToList();

		DateTime[] expectedTimes =
		[
			new(2026, 1, 5, 0, 0, 0),
			new(2026, 1, 5, 0, 10, 0)
		];
		Assert.Equal(expectedTimes, times);
	}

	[Fact]
	public void GivesNoBarsForNoBars()
	{
		Assert.Empty(FiveMinutes.Resample([]));
	}

	[Fact]
	public void SumsTheVolumes()
	{
		Bar[] bars =
		[
			CreateBar(0, tickVolume: 42, realVolume: 1500),
			CreateBar(1, tickVolume: 8, realVolume: 500)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Equal(50, bar.TickVolume);
		Assert.Equal(2000, bar.RealVolume);
	}

	[Fact]
	public void HasNoVolumeWhenABarDoesNotRecordIt()
	{
		Bar[] bars =
		[
			CreateBar(0, tickVolume: 42, realVolume: null),
			CreateBar(1, tickVolume: null, realVolume: 500)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Null(bar.TickVolume);
		Assert.Null(bar.RealVolume);
	}

	[Fact]
	public void AveragesTheSpreadsTheBarsRecord()
	{
		Bar[] bars =
		[
			CreateBar(0, spread: 0.00002m),
			CreateBar(1, spread: null),
			CreateBar(2, spread: 0.00004m)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Equal(0.00003m, bar.Spread);
	}

	[Fact]
	public void RoundsTheMeanSpreadToTheDecimalsOfTheMostPreciseSpread()
	{
		Bar[] bars =
		[
			CreateBar(0, spread: 0.00125m),
			CreateBar(1, spread: 0.001m),
			CreateBar(2, spread: 0.001m)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Equal(0.00108m, bar.Spread);
		Assert.Equal<byte?>(5, bar.Spread?.Scale);
	}

	[Fact]
	public void HasNoSpreadWhenNoBarRecordsIt()
	{
		Bar[] bars =
		[
			CreateBar(0, spread: null),
			CreateBar(1, spread: null)
		];

		Bar bar = Assert.Single(FiveMinutes.Resample(bars));

		Assert.Null(bar.Spread);
	}

	[Fact]
	public void DoesNotMergeBarsOfAPeriodThatDoNotFollowEachOther()
	{
		Bar[] bars =
		[
			CreateBar(0),
			CreateBar(5),
			CreateBar(1)
		];

		List<DateTime> times = FiveMinutes.Resample(bars)
			.Select(x => x.Time)
			.ToList();

		DateTime[] expectedTimes =
		[
			new(2026, 1, 5, 0, 0, 0),
			new(2026, 1, 5, 0, 5, 0),
			new(2026, 1, 5, 0, 0, 0)
		];
		Assert.Equal(expectedTimes, times);
	}

	[Fact]
	public void RoundsATimeWithinAPeriodUpToTheStartOfTheNextPeriod()
	{
		DateTime time = FiveMinutes.RoundUpToPeriodStart(new DateTime(2026, 1, 5, 0, 1, 30));

		Assert.Equal(new DateTime(2026, 1, 5, 0, 5, 0), time);
	}

	[Fact]
	public void KeepsATimeAPeriodStartsAt()
	{
		DateTime time = FiveMinutes.RoundUpToPeriodStart(new DateTime(2026, 1, 5, 0, 10, 0));

		Assert.Equal(new DateTime(2026, 1, 5, 0, 10, 0), time);
	}

	[Fact]
	public void RoundsTheLastPeriodOfADayUpToTheNextMidnight()
	{
		Timeframe fourHours = new(TimeSpan.FromHours(4));

		DateTime time = fourHours.RoundUpToPeriodStart(new DateTime(2026, 1, 5, 21, 0, 0));

		Assert.Equal(new DateTime(2026, 1, 6, 0, 0, 0), time);
	}

	[Fact]
	public void KeepsTheKindOfTheTimeItRoundsUp()
	{
		DateTime time = FiveMinutes.RoundUpToPeriodStart(new DateTime(2026, 1, 5, 0, 1, 0, DateTimeKind.Utc));

		Assert.Equal(DateTimeKind.Utc, time.Kind);
	}

	private static Bar CreateBar(int minute, decimal open = 1.1m, decimal high = 1.1m, decimal low = 1.1m, decimal close = 1.1m,
		long? tickVolume = null, long? realVolume = null, decimal? spread = null)
	{
		DateTime time = new(2026, 1, 5, 0, minute, 0);
		return new Bar(time, open, high, low, close, tickVolume, realVolume, spread);
	}

	private static Bar CreateBar(DateTime time)
	{
		return new Bar(time, 1.1m, 1.1m, 1.1m, 1.1m, null, null, null);
	}
}