using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// What <see cref="ListBarsView"/> displays.
/// </summary>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="DataFormat">The name of the format the historical data is in, as the user gave it.</param>
/// <param name="Timeframe">The timeframe to resample the bars to, as the user gave it, or <c>null</c> for none.</param>
/// <param name="Result">The outcome of the listing.</param>
public sealed record ListBarsViewModel(string DataLocation, string DataFormat, string? Timeframe, ListBarsResult Result)
	: IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when no known symbol has the name given, no bar store has the format given, the
	/// timeframe is not one, the end time is not after the start time, the bars could not be read, or the timeframe is
	/// not a whole multiple of the data's, and 0 when they are listed, even with a warning.
	/// </summary>
	public int ExitCode => Result is ListBarsResult.SuccessResult ? 0 : 1;
}