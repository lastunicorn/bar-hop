using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// The length of the period each bar covers, such as 5 minutes or 1 hour. It divides a day, so that the periods tile
/// each day from midnight: the 5-minute periods start at 00:00, 00:05, 00:10, and so on.
/// </summary>
public sealed record Timeframe
{
	private const int MinutesPerDay = 24 * 60;

	private static readonly Dictionary<char, int> MinutesPerUnit = new()
	{
		['m'] = 1,
		['h'] = 60,
		['d'] = MinutesPerDay
	};

	/// <summary>
	/// Creates a timeframe of a duration that divides a day.
	/// </summary>
	/// <exception cref="ArgumentException">The duration is not positive, or does not divide a day.</exception>
	public Timeframe(TimeSpan duration)
	{
		if (duration <= TimeSpan.Zero)
			throw new ArgumentException($"The duration ({duration}) is not positive.", nameof(duration));

		if (TimeSpan.TicksPerDay % duration.Ticks != 0)
			throw new ArgumentException($"The duration ({duration}) does not divide a day.", nameof(duration));

		Duration = duration;
	}

	/// <summary>
	/// The length of the period each bar covers.
	/// </summary>
	public TimeSpan Duration { get; }

	/// <summary>
	/// Reads a timeframe as a whole number of minutes, hours or days, followed by its unit, <c>m</c>, <c>h</c> or
	/// <c>d</c>, with no space: <c>5m</c>, <c>4h</c>, <c>1d</c>. The unit is case-sensitive, so that <c>M</c> stays free
	/// for months.
	/// </summary>
	/// <param name="text">The timeframe, as the user gave it.</param>
	/// <param name="timeframe">The timeframe read, or <c>null</c> when the text is not one.</param>
	/// <returns>
	/// Whether the text is a timeframe: <c>false</c> when it is not in that form, or when its duration does not divide a
	/// day.
	/// </returns>
	public static bool TryParse(string text, [NotNullWhen(true)] out Timeframe? timeframe)
	{
		timeframe = null;

		if (text.Length < 2 || !MinutesPerUnit.TryGetValue(text[^1], out int minutesPerUnit))
			return false;

		if (!int.TryParse(text.AsSpan(0, text.Length - 1), NumberStyles.None, CultureInfo.InvariantCulture, out int amount))
			return false;

		// In a long, since a large amount of hours or days overflows an int.
		long minutes = (long)amount * minutesPerUnit;

		if (minutes == 0 || minutes > MinutesPerDay || MinutesPerDay % minutes != 0)
			return false;

		timeframe = new Timeframe(TimeSpan.FromMinutes(minutes));
		return true;
	}

	/// <summary>
	/// Tells whether the timeframe is a whole multiple of a duration, such as the length of the bars of some data, so
	/// that each of its periods is made of whole bars of that length: <c>15m</c> is a multiple of 5 minutes, while
	/// <c>10m</c> is not a multiple of 4 minutes, though both divide a day. <see cref="Resample"/> cannot tell bars
	/// longer than the timeframe, so this is how a caller knows the bars can be resampled to it.
	/// </summary>
	/// <exception cref="ArgumentException">The duration is not positive.</exception>
	public bool IsMultipleOf(TimeSpan duration)
	{
		if (duration <= TimeSpan.Zero)
			throw new ArgumentException($"The duration ({duration}) is not positive.", nameof(duration));

		return Duration.Ticks % duration.Ticks == 0;
	}

	/// <summary>
	/// Merges the bars of each period into one bar, which starts when the period starts. Its open is the open of the
	/// period's first bar, its close the close of its last one, its high the highest of their highs and its low the
	/// lowest of their lows. Its volumes are the sums of theirs, or <c>null</c> when one of them does not record its
	/// volume, and its spread is the mean of the spreads they record, rounded to the decimals of the most precise of
	/// them, or <c>null</c> when none does. A period with no bars has no bar.
	/// </summary>
	/// <param name="bars">
	/// The bars, in chronological order, each one covering a period no longer than the timeframe. Only the bars that
	/// follow each other are merged: bars out of order give a bar of their own. They are enumerated once, as the
	/// merged bars are.
	/// </param>
	/// <returns>The merged bars, in the order of the bars they are merged from.</returns>
	public IEnumerable<Bar> Resample(IEnumerable<Bar> bars)
	{
		List<Bar> periodBars = [];
		DateTime periodStart = default;

		foreach (Bar bar in bars)
		{
			DateTime barPeriodStart = GetPeriodStart(bar.Time);

			if (periodBars.Count > 0 && barPeriodStart != periodStart)
			{
				yield return Merge(periodStart, periodBars);
				periodBars.Clear();
			}

			periodStart = barPeriodStart;
			periodBars.Add(bar);
		}

		if (periodBars.Count > 0)
			yield return Merge(periodStart, periodBars);
	}

	private DateTime GetPeriodStart(DateTime time)
	{
		// The ticks are counted from a midnight, and the duration divides a day, so the periods start at midnight.
		long ticks = time.Ticks - time.Ticks % Duration.Ticks;
		return new DateTime(ticks, time.Kind);
	}

	private static Bar Merge(DateTime time, List<Bar> bars)
	{
		return new Bar(
			time,
			bars[0].Open,
			bars.Max(x => x.High),
			bars.Min(x => x.Low),
			bars[^1].Close,
			SumOrNull(bars, x => x.TickVolume),
			SumOrNull(bars, x => x.RealVolume),
			MeanSpreadOrNull(bars));
	}

	/// <summary>
	/// The sum of the bars' volumes. Unlike a mean, a sum missing some of its terms is not a measure of the period, so
	/// it is <c>null</c> as soon as one bar does not record its volume.
	/// </summary>
	private static long? SumOrNull(List<Bar> bars, Func<Bar, long?> volume)
	{
		return bars.All(x => volume(x) is not null)
			? bars.Sum(volume)
			: null;
	}

	/// <summary>
	/// The mean of the spreads the bars record, rounded to the decimals of the most precise of them, since it is no more
	/// precise than they are: a decimal mean would otherwise carry up to 28 decimals.
	/// </summary>
	private static decimal? MeanSpreadOrNull(List<Bar> bars)
	{
		List<decimal> spreads = bars
			.Select(x => x.Spread)
			.OfType<decimal>()
			.ToList();

		if (spreads.Count == 0)
			return null;

		int decimals = spreads.Max(x => x.Scale);
		return Math.Round(spreads.Average(), decimals);
	}

	/// <summary>
	/// Rounds a time up to the start of a period: the time itself when a period starts at it, or the start of the next
	/// period. The bars from one such time to another are those that make up the bars <see cref="Resample"/> gives for
	/// the periods starting between the times they are rounded from, each one whole.
	/// </summary>
	public DateTime RoundUpToPeriodStart(DateTime time)
	{
		DateTime periodStart = GetPeriodStart(time);

		return periodStart == time
			? time
			: periodStart + Duration;
	}
}