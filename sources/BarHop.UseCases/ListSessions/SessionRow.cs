namespace DustInTheWind.BarHop.UseCases.ListSessions;

/// <summary>
/// One trading session on one day: a read model, one row of the sessions list.
/// </summary>
/// <param name="Name">The name the session is known by.</param>
/// <param name="Start">When the session starts that day, on the clock of the time zone asked for.</param>
/// <param name="End">
/// When the session ends, on the clock of the time zone asked for: the first instant after it.
/// </param>
/// <param name="LocalStartTime">The time of day the session starts at, on the clock of its start's time zone.</param>
/// <param name="StartTimeZone">The id of its start's time zone, such as Europe/London.</param>
/// <param name="LocalEndTime">The time of day the session ends at, on the clock of its end's time zone.</param>
/// <param name="EndTimeZone">The id of its end's time zone.</param>
public sealed record SessionRow(
	string Name,
	DateTime Start,
	DateTime End,
	TimeOnly LocalStartTime,
	string StartTimeZone,
	TimeOnly LocalEndTime,
	string EndTimeZone);