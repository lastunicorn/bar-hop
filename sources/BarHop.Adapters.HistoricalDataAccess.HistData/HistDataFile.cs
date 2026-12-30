using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// A HistData download in MetaTrader's format, as its file name describes it. HistData names each one
/// <c>DAT_MT_{instrument}_{timeframe}_{period}.csv</c>, such as <c>DAT_MT_EURUSD_M1_202501.csv</c>, where the period is
/// a year (<c>2024</c>) or a month (<c>202501</c>), since HistData gives the past years whole and the current one month
/// by month. Beside it, HistData gives a report of its gaps, of the same name but for its extension, <c>.txt</c>, which
/// is not a download. The content of a download records neither its instrument nor its period: only its name does.
/// </summary>
/// <param name="Path">The path of the download.</param>
/// <param name="Instrument">The instrument, as the name writes it: <c>EURUSD</c>, <c>XAUUSD</c>.</param>
/// <param name="Timeframe">The length of the bars, as the name writes it: <c>M1</c>.</param>
/// <param name="Start">The first day of its period, on HistData's clock.</param>
/// <param name="End">The day after the last day of its period, on HistData's clock.</param>
internal sealed partial record HistDataFile(string Path, string Instrument, string Timeframe, DateOnly Start, DateOnly End)
{
	/// <summary>
	/// The length of the bars, as the timeframe of the name gives it in MetaTrader's notation, a unit followed by a
	/// number: <c>M</c> for minutes, <c>H</c> for hours, <c>D</c> for days and <c>W</c> for weeks, so that <c>M1</c> is
	/// one minute. It is <c>null</c> for a timeframe without a fixed length, such as <c>MN1</c>, a month.
	/// </summary>
	public TimeSpan? TimeframeDuration => ParseTimeframeDuration(Timeframe);

	private static TimeSpan? ParseTimeframeDuration(string timeframe)
	{
		Match match = TimeframePattern().Match(timeframe);
		if (!match.Success)
			return null;

		int count = int.Parse(match.Groups["count"].Value, CultureInfo.InvariantCulture);

		return match.Groups["unit"].Value switch
		{
			"M" => TimeSpan.FromMinutes(count),
			"H" => TimeSpan.FromHours(count),
			"D" => TimeSpan.FromDays(count),
			"W" => TimeSpan.FromDays(7 * count),
			_ => throw new UnreachableException()
		};
	}

	/// <summary>
	/// Reads what the file name of a path says of the download, without reading the file.
	/// </summary>
	/// <returns>The download, or <c>null</c> if the file name is not a download's.</returns>
	public static HistDataFile? Parse(string path)
	{
		Match match = NamePattern().Match(System.IO.Path.GetFileName(path));
		if (!match.Success)
			return null;

		string instrument = match.Groups["instrument"].Value;
		string timeframe = match.Groups["timeframe"].Value;
		int year = int.Parse(match.Groups["year"].Value, CultureInfo.InvariantCulture);

		if (!match.Groups["month"].Success)
		{
			DateOnly yearStart = new(year, 1, 1);
			return new HistDataFile(path, instrument, timeframe, yearStart, yearStart.AddYears(1));
		}

		int month = int.Parse(match.Groups["month"].Value, CultureInfo.InvariantCulture);
		DateOnly monthStart = new(year, month, 1);

		return new HistDataFile(path, instrument, timeframe, monthStart, monthStart.AddMonths(1));
	}

	/// <summary>
	/// Tells whether the period the name gives overlaps an interval, so that the download may hold bars within it. The
	/// period runs from midnight of its first day, on the clock of the download, to midnight of its <see cref="End"/>,
	/// which are taken to UTC, the clock of the interval.
	/// </summary>
	/// <param name="interval">The interval.</param>
	/// <param name="clock">The clock the download writes its times on.</param>
	public bool Overlaps(TimeInterval interval, IDownloadClock clock)
	{
		DateTime start = clock.ToPeriodBoundary(Start.ToDateTime(TimeOnly.MinValue));
		DateTime end = clock.ToPeriodBoundary(End.ToDateTime(TimeOnly.MinValue));

		bool startsBeforeTheIntervalEnds = interval.End is null || start < interval.End;
		bool endsAfterTheIntervalStarts = interval.Start is null || end > interval.Start;

		return startsBeforeTheIntervalEnds && endsAfterTheIntervalStarts;
	}

	/// <summary>
	/// Tells whether a time is within the period the name gives, from midnight of its first day to midnight of its
	/// <see cref="End"/>, both on the clock of the download, so that the download may hold a bar starting then.
	/// </summary>
	/// <param name="time">The time, on the clock of the download.</param>
	public bool IsWithinPeriod(DateTime time)
	{
		return time >= Start.ToDateTime(TimeOnly.MinValue) && time < End.ToDateTime(TimeOnly.MinValue);
	}

	[GeneratedRegex(@"^DAT_MT_(?<instrument>[A-Z0-9]+)_(?<timeframe>[A-Z0-9]+)_(?<year>[12][0-9]{3})(?<month>0[1-9]|1[0-2])?\.csv\z")]
	private static partial Regex NamePattern();

	[GeneratedRegex(@"^(?<unit>[MHDW])(?<count>[1-9][0-9]{0,3})\z")]
	private static partial Regex TimeframePattern();
}