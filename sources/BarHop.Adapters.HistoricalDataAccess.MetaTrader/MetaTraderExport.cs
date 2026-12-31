namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;

/// <summary>
/// A file found to be a MetaTrader export, by its extension and by its first line that is not blank, with what that
/// line tells of its bars before they are read.
/// </summary>
/// <param name="File">The file, as its path describes it.</param>
/// <param name="HasSpreadColumn">
/// Whether the export has a column for the spread, which it counts in points, MetaTrader's name for the tick, so that a
/// tick size is needed to read it.
/// </param>
internal sealed record MetaTraderExport(MetaTraderFile File, bool HasSpreadColumn);