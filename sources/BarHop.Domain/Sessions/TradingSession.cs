namespace DustInTheWind.BarHop.Domain.Sessions;

/// <summary>
/// A trading session: the part of each day it runs, from a time of day to another, each one on the clock of its own
/// time zone, so that the two may be in different zones. It runs past midnight when its end comes before its start.
/// Its instants in UTC change from day to day when a zone's offset from UTC changes, with daylight saving time.
/// </summary>
public sealed class TradingSession
{
	/// <summary>
	/// Creates a trading session.
	/// </summary>
	/// <exception cref="ArgumentException">The name is empty, or only spaces.</exception>
	public TradingSession(string name, ZonedTime start, ZonedTime end)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("A trading session has a name.", nameof(name));

		Name = name;
		Start = start;
		End = end;
	}

	/// <summary>
	/// The name the session is known by, such as London.
	/// </summary>
	public string Name { get; }

	/// <summary>
	/// The time of day the session starts at.
	/// </summary>
	public ZonedTime Start { get; }

	/// <summary>
	/// The time of day the session ends at, the first instant after it.
	/// </summary>
	public ZonedTime End { get; }

	/// <summary>
	/// The period the session runs on, from its start on a day to the first time its end comes after it. The day is a date
	/// on the clock of the start's time zone.
	/// </summary>
	/// <param name="date">The day the session starts on, on the clock of the start's time zone.</param>
	public TradingSessionPeriod GetPeriodStartingOn(DateOnly date)
	{
		DateTime start = Start.ToUtc(date);

		// In a zone behind the start's, the end may come after the start on the day before.
		DateOnly endDate = date.AddDays(-1);
		DateTime end = End.ToUtc(endDate);

		while (end <= start)
		{
			endDate = endDate.AddDays(1);
			end = End.ToUtc(endDate);
		}

		return new TradingSessionPeriod(this, start, end);
	}

	/// <summary>
	/// The last period of the session starting before an instant: the one starting on the instant's date, on the clock of
	/// the start's time zone, or the one starting the day before, when the first one starts at the instant or after it.
	/// </summary>
	/// <param name="time">The instant, in UTC.</param>
	public TradingSessionPeriod GetLastPeriodStartingBefore(DateTime time)
	{
		DateOnly date = GetLastStartDate(time);
		TradingSessionPeriod period = GetPeriodStartingOn(date);

		return period.Start < time
			? period
			: GetPeriodStartingOn(date.AddDays(-1));
	}

	/// <summary>
	/// The day the last period starting at an instant, or before it, starts on, on the clock of the start's time zone: the
	/// instant's date on that clock, or the day before, when the session starts after the instant that day.
	/// </summary>
	/// <param name="time">The instant, in UTC.</param>
	internal DateOnly GetLastStartDate(DateTime time)
	{
		DateTime startZoneTime = TimeZoneInfo.ConvertTimeFromUtc(time, Start.TimeZone);
		DateOnly date = DateOnly.FromDateTime(startZoneTime);

		return Start.ToUtc(date) <= time
			? date
			: date.AddDays(-1);
	}
}