namespace DustInTheWind.BarHop.Domain.Sessions;

/// <summary>
/// The bar of a trading session's period: the prices of the bars starting within it, from the open of the first to the
/// close of the last, as one bar over the period, with the number of those bars.
/// </summary>
public sealed class SessionBar
{
	/// <summary>
	/// Creates the bar of a session's period. Its open and close must be within its low-high range, and it is made of one
	/// bar at least.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The low is above the high, the open or the close is outside the low-high range, or the number of bars is below 1.
	/// </exception>
	public SessionBar(TradingSessionPeriod period, decimal open, decimal high, decimal low, decimal close, int barCount)
	{
		if (low > high)
			throw new ArgumentException($"The low ({low}) is above the high ({high}).", nameof(low));

		if (open < low || open > high)
			throw new ArgumentException($"The open ({open}) is outside the low-high range ({low} - {high}).", nameof(open));

		if (close < low || close > high)
			throw new ArgumentException($"The close ({close}) is outside the low-high range ({low} - {high}).", nameof(close));

		if (barCount < 1)
			throw new ArgumentException($"A session bar is made of one bar at least, not {barCount}.", nameof(barCount));

		Period = period;
		Open = open;
		High = high;
		Low = low;
		Close = close;
		BarCount = barCount;
	}

	/// <summary>
	/// The period of the session the bar is over.
	/// </summary>
	public TradingSessionPeriod Period { get; }

	/// <summary>
	/// The open of the first bar of the period.
	/// </summary>
	public decimal Open { get; }

	/// <summary>
	/// The highest price of the period.
	/// </summary>
	public decimal High { get; }

	/// <summary>
	/// The lowest price of the period.
	/// </summary>
	public decimal Low { get; }

	/// <summary>
	/// The close of the last bar of the period.
	/// </summary>
	public decimal Close { get; }

	/// <summary>
	/// The number of bars starting within the period.
	/// </summary>
	public int BarCount { get; }

	/// <summary>
	/// Merges the bars into the bars of the sessions' periods, enumerating them once. A bar belongs to a period when its
	/// time, the start of the bar, is from the period's start, included, to its end, excluded, whatever the bar's length,
	/// so the bars must be shorter than the sessions: a bar starting just before a session's end counts whole. A bar
	/// within the periods of several sessions, as the overlapping ones, counts in each, while the bars outside every
	/// period are left out. The bars need not be in order: the open is the earliest bar's and the close the latest's. Of
	/// bars at the same time, the first one opens and the last one closes, each one counting.
	/// </summary>
	/// <param name="sessions">The sessions.</param>
	/// <param name="bars">The bars, their times in UTC.</param>
	/// <returns>
	/// The bars of the periods holding bars, a period without bars having none, in the order the periods start, then end,
	/// then in the order of the sessions.
	/// </returns>
	public static IReadOnlyList<SessionBar> Aggregate(IReadOnlyList<TradingSession> sessions, IEnumerable<Bar> bars)
	{
		List<TradingSessionPeriodFinder> finders = sessions
			.Select(x => new TradingSessionPeriodFinder(x))
			.ToList();

		// Each period by the index of its session and its start, since a period found again is another instance.
		Dictionary<(int SessionIndex, DateTime Start), SessionBarBuilder> builders = [];

		foreach (Bar bar in bars)
		{
			for (int sessionIndex = 0; sessionIndex < finders.Count; sessionIndex++)
			{
				TradingSessionPeriod? period = finders[sessionIndex].FindPeriodContaining(bar.Time);

				if (period is null)
					continue;

				if (builders.TryGetValue((sessionIndex, period.Start), out SessionBarBuilder? builder))
					builder.Add(bar);
				else
					builders.Add((sessionIndex, period.Start), new SessionBarBuilder(period, bar));
			}
		}

		return builders
			.Select(x => (x.Key.SessionIndex, SessionBar: x.Value.Build()))
			.OrderBy(x => x.SessionBar.Period.Start)
			.ThenBy(x => x.SessionBar.Period.End)
			.ThenBy(x => x.SessionIndex)
			.Select(x => x.SessionBar)
			.ToList();
	}
}