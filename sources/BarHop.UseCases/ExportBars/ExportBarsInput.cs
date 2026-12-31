namespace DustInTheWind.BarHop.UseCases.ExportBars;

/// <summary>
/// The input of <see cref="ExportBarsUseCase"/>. The bars exported are those whose time, the start of their period, is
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
/// <param name="TickSize">
/// The size of the tick the historical data is quoted in, the smallest change of its prices at the broker or the vendor
/// it comes from, in the unit of the prices, such as <c>0.00001</c> for EURUSD, or <c>null</c> to take the one the data
/// reports, if any. It overrides the one the data reports, which the outcome then gives. It is MetaTrader's point,
/// which a format counting its spreads in points, such as MetaTrader's, reads and saves them in: the data is read with
/// it, and the bars are saved with the tick of the data, this one, or, without one, the one the data reports, without
/// which such a format reads and saves no spreads.
/// </param>
/// <param name="Timeframe">
/// The timeframe to resample the bars to, as the user gave it, such as <c>5m</c>, <c>1h</c> or <c>1d</c>, or
/// <c>null</c> to export the bars as the data holds them.
/// </param>
/// <param name="StartTime">The first time a bar exported may start at, or <c>null</c> to export from the first bar.</param>
/// <param name="EndTime">
/// The time from which the bars are no longer exported, or <c>null</c> to export to the last bar.
/// </param>
/// <param name="OutputLocation">
/// Where to save the bars, as historical data in the output format, where there is nothing yet: for now, the path of a
/// file, named as that format names its files.
/// </param>
/// <param name="OutputFormat">
/// The name of the format to save the bars in, that of the bar store saving them, case ignored, so that they are read
/// back in that format, or <c>null</c> to save them in the format they are read in.
/// </param>
/// <param name="OutputTimeZone">
/// The id of the time zone to write the times of the bars on, given as <paramref name="DataTimeZone"/> is, or
/// <c>null</c> for the output format's own clock, whatever the clock they are read on, which a format without one, such
/// as MetaTrader's, does not save on. Their spreads are saved in points of the tick of the data, for a format counting
/// them so.
/// </param>
public sealed record ExportBarsInput(string DataLocation, string DataFormat, string? DataTimeZone, string? DataTimeframe,
	decimal? TickSize, string? Timeframe, DateTime? StartTime, DateTime? EndTime, string OutputLocation,
	string? OutputFormat, string? OutputTimeZone);