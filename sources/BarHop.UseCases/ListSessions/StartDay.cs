namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// The day the sessions start on, as the input of <see cref="ListSessionsUseCase"/> gives it: one of the records nested
/// in it.
/// </summary>
public abstract record StartDay
{
	private StartDay()
	{
	}

	/// <summary>
	/// A date, on the clock of each session's start.
	/// </summary>
	/// <param name="Date">The date.</param>
	public sealed record OnDateStartDay(DateOnly Date) : StartDay;

	/// <summary>
	/// Creates the day of a date: an <see cref="OnDateStartDay"/>.
	/// </summary>
	/// <param name="date">The date, on the clock of each session's start.</param>
	public static StartDay OnDate(DateOnly date)
	{
		return new OnDateStartDay(date);
	}

	/// <summary>
	/// A day counted from today, the day it is on the clock of the time zone of the input.
	/// </summary>
	/// <param name="Days">The number of days after today, negative for the days before: -1 for yesterday, 0 for today.</param>
	public sealed record FromTodayStartDay(int Days) : StartDay;

	/// <summary>
	/// Creates a day counted from today: a <see cref="FromTodayStartDay"/>.
	/// </summary>
	/// <param name="days">The number of days after today, negative for the days before: -1 for yesterday, 0 for today.</param>
	public static StartDay FromToday(int days)
	{
		return new FromTodayStartDay(days);
	}
}