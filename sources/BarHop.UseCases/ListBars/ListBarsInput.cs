namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// The input of <see cref="ListBarsUseCase"/>. Every bar of the data is listed.
/// </summary>
/// <param name="DataLocation">Where the historical data is: for now, the path of a file, or of a folder of files.</param>
/// <param name="Timeframe">
/// The timeframe to resample the bars to, as the user gave it, such as <c>5m</c>, <c>1h</c> or <c>1d</c>, or
/// <c>null</c> to list the bars as the data holds them.
/// </param>
public sealed record ListBarsInput(string DataLocation, string? Timeframe);