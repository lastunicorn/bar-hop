using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// A Dukascopy export, as its file name describes it. dukascopy-node names each export
/// <c>{instrument}-{timeframe}-{side}-{start}-{end}.csv</c>, such as <c>eurusd-m1-bid-2020-01-01-2020-02-01.csv</c>,
/// where the end is the day after the period for a whole one, or the download time for a partial one
/// (<c>2026-09-21T17-14</c>). The content of an export records neither its instrument nor its side: only its name does.
/// </summary>
/// <param name="Path">The path of the export.</param>
/// <param name="Instrument">The instrument, as the name writes it: <c>eurusd</c>, <c>deuidxeur</c>.</param>
/// <param name="Timeframe">The length of the bars, as the name writes it: <c>m1</c>, <c>h1</c>.</param>
/// <param name="Side">The side of the prices it holds.</param>
/// <param name="Start">The first day it covers.</param>
/// <param name="End">
/// The day after the last day it covers, for a whole period, or <c>null</c> for a partial one, whose name ends at its
/// download time, on a clock the name does not give.
/// </param>
internal sealed partial record DukascopyFile(string Path, string Instrument, string Timeframe, PriceSide Side, DateOnly Start, DateOnly? End)
{
	/// <summary>
	/// The format of the dates in the name.
	/// </summary>
	private const string DateFormat = "yyyy-MM-dd";

	/// <summary>
	/// The length of the bars, as the timeframe of the name gives it in dukascopy-node's notation, a unit followed by a
	/// number: <c>s</c> for seconds, <c>m</c> for minutes, <c>h</c> for hours and <c>d</c> for days, so that <c>m1</c> is
	/// one minute. It is <c>null</c> for a timeframe without a fixed length, such as <c>mn1</c>, a month, or
	/// <c>tick</c>.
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
			"s" => TimeSpan.FromSeconds(count),
			"m" => TimeSpan.FromMinutes(count),
			"h" => TimeSpan.FromHours(count),
			"d" => TimeSpan.FromDays(count),
			_ => throw new UnreachableException()
		};
	}

	/// <summary>
	/// Reads what the file name of a path says of the export, without reading the file.
	/// </summary>
	/// <returns>The export, or <c>null</c> if the file name is not an export's.</returns>
	public static DukascopyFile? Parse(string path)
	{
		Match match = NamePattern().Match(System.IO.Path.GetFileName(path));
		if (!match.Success)
			return null;

		if (!DateOnly.TryParseExact(match.Groups["start"].Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly start))
			return null;

		if (!DateOnly.TryParseExact(match.Groups["end"].Value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly end))
			return null;

		PriceSide side = match.Groups["side"].Value == "bid" ? PriceSide.Bid : PriceSide.Ask;
		DateOnly? wholePeriodEnd = match.Groups["downloadTime"].Success ? null : end;

		return new DukascopyFile(path, match.Groups["instrument"].Value, match.Groups["timeframe"].Value, side, start, wholePeriodEnd);
	}

	/// <summary>
	/// Tells whether an export holds the other side of the same period as this one, as <see cref="IsOfPeriodOf"/>
	/// tells it.
	/// </summary>
	public bool IsOtherSideOf(DukascopyFile other)
	{
		return other.Side != Side && IsOfPeriodOf(other);
	}

	/// <summary>
	/// Tells whether an export, of either side, holds the prices of the same period as this one: the same instrument,
	/// timeframe and start, whatever their ends, since that of a partial download is its download time, which is
	/// rarely the same for both sides. Where the two exports are is not compared.
	/// </summary>
	public bool IsOfPeriodOf(DukascopyFile other)
	{
		return other.Instrument == Instrument
			&& other.Timeframe == Timeframe
			&& other.Start == Start;
	}

	/// <summary>
	/// Gives the export of the other side of the same period, of the same end, in the same folder: the one whose name
	/// differs from this one's by its side only.
	/// </summary>
	public DukascopyFile ToOtherSide()
	{
		PriceSide otherSide = Side == PriceSide.Bid ? PriceSide.Ask : PriceSide.Bid;

		// The instrument and the timeframe have no hyphen, so the side is the third part of the name.
		string[] nameParts = System.IO.Path.GetFileName(Path).Split('-', 4);
		string otherSideName = $"{nameParts[0]}-{nameParts[1]}-{FormatSide(otherSide)}-{nameParts[3]}";
		string folder = System.IO.Path.GetDirectoryName(Path) ?? string.Empty;

		return this with { Path = System.IO.Path.Combine(folder, otherSideName), Side = otherSide };
	}

	private static string FormatSide(PriceSide side)
	{
		return side == PriceSide.Bid ? "bid" : "ask";
	}

	/// <summary>
	/// Tells whether the period the name gives overlaps an interval, so that the export may hold bars within it. The
	/// period starts at midnight of its first day, in UTC, as Dukascopy's times are, and ends at midnight of its
	/// <see cref="End"/>. A partial one is taken to run on, since the clock of its download time is not known.
	/// </summary>
	public bool Overlaps(TimeInterval interval)
	{
		DateTime start = Start.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
		DateTime? end = End?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

		bool startsBeforeTheIntervalEnds = interval.End is null || start < interval.End;
		bool endsAfterTheIntervalStarts = end is null || interval.Start is null || end > interval.Start;

		return startsBeforeTheIntervalEnds && endsAfterTheIntervalStarts;
	}

	/// <summary>
	/// Tells whether a time, in UTC, is within the period the name gives, as <see cref="Overlaps"/> takes it, so that the
	/// export may hold a bar starting then.
	/// </summary>
	public bool IsWithinPeriod(DateTime time)
	{
		DateTime start = Start.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
		DateTime? end = End?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);

		return time >= start && (end is null || time < end);
	}

	[GeneratedRegex(@"^(?<instrument>[a-z0-9]+)-(?<timeframe>[a-z0-9]+)-(?<side>bid|ask)-(?<start>[0-9]{4}-[0-9]{2}-[0-9]{2})-(?<end>[0-9]{4}-[0-9]{2}-[0-9]{2})(?<downloadTime>T[0-9]{2}-[0-9]{2})?\.csv\z")]
	private static partial Regex NamePattern();

	[GeneratedRegex(@"^(?<unit>[smhd])(?<count>[1-9][0-9]{0,3})\z")]
	private static partial Regex TimeframePattern();
}