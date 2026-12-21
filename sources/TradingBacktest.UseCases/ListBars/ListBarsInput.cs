namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// The input of <see cref="ListBarsUseCase"/>. Every bar of the data is listed.
/// </summary>
/// <param name="DataLocation">Where the historical data is: for now, the path of a file, or of a folder of files.</param>
public sealed record ListBarsInput(string DataLocation);