using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessionBars;

/// <summary>
/// What <see cref="ListSessionBarsView"/> displays.
/// </summary>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="DataFormat">The name of the format the historical data is in, as the user gave it.</param>
/// <param name="DataTimeZone">
/// The id of the time zone the historical data writes its times on, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="PointSize">
/// The size of the points the historical data counts its spreads in, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="GroupBy">How the sessions are split into tables, or <c>null</c> for a single table.</param>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListSessionBarsViewModel(string DataLocation, string DataFormat, string? DataTimeZone,
	decimal? PointSize, SessionBarGrouping? GroupBy, ListSessionBarsResult Result) : IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when a name is the name of no known session, no known symbol has the name given,
	/// no bar store has the format given, no time zone has the id given, the point size is not positive, the end time
	/// is not after the start time, or the bars could not be read, and 0 when the sessions are listed, even with a
	/// warning.
	/// </summary>
	public int ExitCode => Result is ListSessionBarsResult.SuccessResult ? 0 : 1;
}