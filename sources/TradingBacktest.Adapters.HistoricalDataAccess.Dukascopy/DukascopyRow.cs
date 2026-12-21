namespace DustInTheWind.TradingBacktest.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// One row of a Dukascopy export: the prices of one side, bid or ask, over the period of one bar.
/// </summary>
/// <param name="Time">The time the bar's period starts.</param>
/// <param name="Open">The first price of the period.</param>
/// <param name="High">The highest price of the period.</param>
/// <param name="Low">The lowest price of the period.</param>
/// <param name="Close">The last price of the period.</param>
internal sealed record DukascopyRow(DateTime Time, decimal Open, decimal High, decimal Low, decimal Close);