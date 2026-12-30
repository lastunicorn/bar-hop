namespace DustInTheWind.BarHop.Domain.Clocks;

/// <summary>
/// The clocks known by name that historical data writes its times on, besides the time zones of the tz database.
/// </summary>
public static class KnownClocks
{
	/// <summary>
	/// The time of the transitions of daylight saving time on <see cref="NewYorkClose"/>: New York's 02:00, 7 hours
	/// later, on the clock in effect before each transition.
	/// </summary>
	private static readonly DateTime TransitionTime = new(1, 1, 1, 9, 0, 0);

	/// <summary>
	/// New York close time, a convention of the FX market that many brokers run their MetaTrader servers on, and which
	/// the Python version calls <c>broker</c>: New York's clock plus 7 hours, so that it reads midnight at 17:00 in New
	/// York, when the FX day rolls over. Each daily bar then closes at the New York close, and each week runs from
	/// Monday 00:00 to Friday 23:59. It is at UTC+2 in winter and UTC+3 in summer, switching on the American dates of
	/// daylight saving time, at 09:00 on its own clock: since 2007, from the second Sunday of March to the first Sunday
	/// of November, and from 1987 to 2006, from the first Sunday of April to the last Sunday of October. Before 1987,
	/// it is at UTC+2 all year. No zone of the tz database is this clock: <c>Europe/Athens</c>, at the same offsets,
	/// switches on the European dates. Its id is <c>ny-close</c>.
	/// </summary>
	public static TimeZoneInfo NewYorkClose { get; } = CreateNewYorkClose();

	private static TimeZoneInfo CreateNewYorkClose()
	{
		TimeZoneInfo.AdjustmentRule[] adjustmentRules =
		[
			CreateAdjustmentRule(1987, 2006, (4, 1), (10, 5)),
			CreateAdjustmentRule(2007, 9999, (3, 2), (11, 1))
		];

		return TimeZoneInfo.CreateCustomTimeZone("ny-close", TimeSpan.FromHours(2),
			"New York close (New York + 7 hours)", "New York close standard time", "New York close daylight time",
			adjustmentRules);
	}

	/// <summary>
	/// Creates the rule of the years from the first to the last, daylight saving time starting and ending on the Sunday
	/// of a week of a month, the fifth being the last.
	/// </summary>
	private static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(int firstYear, int lastYear,
		(int Month, int Week) start, (int Month, int Week) end)
	{
		TimeZoneInfo.TransitionTime startTransition = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(TransitionTime,
			start.Month, start.Week, DayOfWeek.Sunday);
		TimeZoneInfo.TransitionTime endTransition = TimeZoneInfo.TransitionTime.CreateFloatingDateRule(TransitionTime,
			end.Month, end.Week, DayOfWeek.Sunday);

		return TimeZoneInfo.AdjustmentRule.CreateAdjustmentRule(new DateTime(firstYear, 1, 1),
			new DateTime(lastYear, 12, 31), TimeSpan.FromHours(1), startTransition, endTransition);
	}
}