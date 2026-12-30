namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// The input of <see cref="ListSessionBarsUseCase"/>. The sessions listed are those whose period starts from the start
/// time, included, to the end time, excluded, in UTC, each one with all its bars, even those after the end time.
/// </summary>
/// <param name="DataLocation">Where the historical data is: for now, the path of a file, or of a folder of files.</param>
/// <param name="DataFormat">
/// The name of the format the historical data is in, that of the bar store reading it, such as <c>histdata</c>, case
/// ignored.
/// </param>
/// <param name="SymbolName">
/// The name of the known symbol the data is of, case ignored, whatever the instrument the data names, or <c>null</c> to
/// take the one the data names.
/// </param>
/// <param name="SessionNames">The names of the sessions to list, case ignored, or none for every known session.</param>
/// <param name="StartTime">The first time a session listed may start at, or <c>null</c> to list from the first one.</param>
/// <param name="EndTime">
/// The time from which the sessions starting are no longer listed, or <c>null</c> to list to the last one.
/// </param>
public sealed record ListSessionBarsInput(string DataLocation, string DataFormat, string? SymbolName,
	IReadOnlyList<string> SessionNames, DateTime? StartTime, DateTime? EndTime);