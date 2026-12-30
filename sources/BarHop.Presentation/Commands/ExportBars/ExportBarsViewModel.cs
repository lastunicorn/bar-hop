using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ExportBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// What <see cref="ExportBarsView"/> displays.
/// </summary>
/// <param name="DataLocation">Where the historical data is, as the user gave it.</param>
/// <param name="DataFormat">The name of the format the historical data is in, as the user gave it.</param>
/// <param name="DataTimeZone">
/// The id of the time zone the historical data writes its times on, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="DataTimeframe">
/// The length of the bars of the historical data, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="PointSize">
/// The size of the points the historical data counts its spreads in, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="Timeframe">The timeframe to resample the bars to, as the user gave it, or <c>null</c> for none.</param>
/// <param name="OutputLocation">Where to save the bars, as the user gave it.</param>
/// <param name="OutputFormat">
/// The name of the format to save the bars in, as the user gave it, or, without one, that of the historical data.
/// </param>
/// <param name="OutputTimeZone">
/// The id of the time zone to save the times of the bars on, as the user gave it, or <c>null</c> for none.
/// </param>
/// <param name="Result">The outcome of the export.</param>
public sealed record ExportBarsViewModel(string DataLocation, string DataFormat, string? DataTimeZone,
	string? DataTimeframe, decimal? PointSize, string? Timeframe, string OutputLocation, string OutputFormat,
	string? OutputTimeZone, ExportBarsResult Result) : IHasExitCode
{
	/// <summary>
	/// The exit code of the process: 1 when no bar store has the format or the output format given, no time zone has
	/// either id given, the point size is not positive, the timeframe or the data's is not one, the end time is not
	/// after the start time, the bars could not be read, the data names another timeframe than the one given of it, the
	/// timeframe is not a whole multiple of the data's, or the bars could not be saved, and 0 when they are saved.
	/// </summary>
	public int ExitCode => Result is ExportBarsResult.SuccessResult ? 0 : 1;
}