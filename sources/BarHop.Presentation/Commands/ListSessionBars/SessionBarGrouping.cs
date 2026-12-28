namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// How <see cref="ListSessionBarsView"/> splits the sessions of historical data into tables.
/// </summary>
public enum SessionBarGrouping
{
	/// <summary>
	/// A table for each session, its name in the title.
	/// </summary>
	Session,

	/// <summary>
	/// A table for each day, its date in the title: the date the sessions start on, in UTC.
	/// </summary>
	Date
}