namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// The input of <see cref="ListSessionBarsUseCase"/>. The sessions listed are those whose period starts from the start
/// time, included, to the end time, excluded, in UTC, each one with all its bars, even those after the end time.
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
/// <param name="SessionNames">
/// The names of the sessions to list, case ignored, or none for every known session.
/// </param>
/// <param name="StartTime">The first time a session listed may start at, or <c>null</c> to list from the first one.</param>
/// <param name="EndTime">
/// The time from which the sessions starting are no longer listed, or <c>null</c> to list to the last one.
/// </param>
public sealed record ListSessionBarsInput(string DataLocation, string DataFormat, string? DataTimeZone, string? SymbolName,
	decimal? TickSize, IReadOnlyList<string> SessionNames, DateTime? StartTime, DateTime? EndTime);