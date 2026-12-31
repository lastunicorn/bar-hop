namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// The input of <see cref="ListBarsUseCase"/>. The bars listed are those whose time, the start of their period, is
/// from the start time, included, to the end time, excluded, on the clock of the bars' times.
/// </summary>
/// <param name="DataLocation">
/// Where the historical data is: for now, the path of a file, or of a folder of files.
/// </param>
/// <param name="DataFormat">
/// The name of the format the historical data is in, that of the bar store reading it, such as <c>histdata</c>, case
/// ignored.
/// </param>
/// <param name="DataTimeZone">
/// The id of the time zone the historical data writes its times on, as the user gave it, case ignored: the IANA id of a
/// zone of the tz database, such as <c>America/New_York</c>, an offset from UTC, such as <c>UTC+2</c>, or
/// <c>ny-close</c>, the New York close time many MetaTrader servers run on, or <c>null</c> for the format's own clock,
/// which a format without one, such as MetaTrader's, does not read on.
/// </param>
/// <param name="DataTimeframe">
/// The length of the bars of the historical data, as the user gave it, such as <c>1m</c>, so that the timeframe is
/// checked to be a whole multiple of it: for data whose format does not name it, as some MetaTrader exports do not, or
/// in place of the one the data names, which the outcome then gives, or <c>null</c> to take the one the data names, if
/// any.
/// </param>
/// <param name="SymbolName">
/// The name of the known symbol the data is of, case ignored, whatever the instrument the data names, or <c>null</c> to
/// take the one the data names.
/// </param>
/// <param name="TickSize">
/// The size of the tick the historical data is quoted in, the smallest change of its prices at the broker or the vendor
/// it comes from, in the unit of the prices, such as <c>0.00001</c> for EURUSD, whose decimals the prices are written
/// with, or <c>null</c> to take the one the data reports, if any. It overrides the one the data reports, which the
/// outcome then gives. It is MetaTrader's point, which a format counting its spreads in points, such as MetaTrader's,
/// takes them to the unit of the prices with, data counting its spreads so being read only with a tick. The symbol named
/// gives none, since the tick of a feed may differ, as for XAUUSD, quoted in ticks of 0.001 by Dukascopy and of 0.01 by
/// many brokers.
/// </param>
/// <param name="Timeframe">
/// The timeframe to resample the bars to, as the user gave it, such as <c>5m</c>, <c>1h</c> or <c>1d</c>, or
/// <c>null</c> to list the bars as the data holds them.
/// </param>
/// <param name="StartTime">The first time a bar listed may start at, or <c>null</c> to list from the first bar.</param>
/// <param name="EndTime">The time from which the bars are no longer listed, or <c>null</c> to list to the last bar.</param>
public sealed record ListBarsInput(string DataLocation, string DataFormat, string? DataTimeZone, string? DataTimeframe,
	string? SymbolName, decimal? TickSize, string? Timeframe, DateTime? StartTime, DateTime? EndTime);