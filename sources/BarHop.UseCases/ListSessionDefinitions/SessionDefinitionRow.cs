namespace DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

/// <summary>
/// One trading session, by the hours it is defined by: a read model, one row of the session definitions list.
/// </summary>
/// <param name="Name">The name the session is known by.</param>
/// <param name="StartTime">The time of day the session starts at, on the clock of its start's time zone.</param>
/// <param name="StartTimeZone">The id of its start's time zone, such as Europe/London.</param>
/// <param name="EndTime">
/// The time of day the session ends at, the first instant after it, on the clock of its end's time zone. It comes before
/// the start time for a session that runs past midnight.
/// </param>
/// <param name="EndTimeZone">The id of its end's time zone.</param>
public sealed record SessionDefinitionRow(
	string Name,
	TimeOnly StartTime,
	string StartTimeZone,
	TimeOnly EndTime,
	string EndTimeZone);