namespace DustInTheWind.BarHop.Domain.Sessions;

/// <summary>
/// Builds the bar of a trading session's period from the bars starting within it, given in any order: the open of the
/// earliest bar, the highest high, the lowest low and the close of the latest bar. Of bars at the same time, the first one
/// given opens and the last one given closes.
/// </summary>
/// <param name="period">The period of the session.</param>
/// <param name="firstBar">The first bar given, which starts within the period.</param>
internal sealed class SessionBarBuilder(TradingSessionPeriod period, Bar firstBar)
{
	private Bar openingBar = firstBar;

	private Bar closingBar = firstBar;

	private decimal high = firstBar.High;

	private decimal low = firstBar.Low;

	private int barCount = 1;

	/// <summary>
	/// Adds a bar starting within the period.
	/// </summary>
	public void Add(Bar bar)
	{
		if (bar.Time < openingBar.Time)
			openingBar = bar;

		if (bar.Time >= closingBar.Time)
			closingBar = bar;

		high = Math.Max(high, bar.High);
		low = Math.Min(low, bar.Low);
		barCount++;
	}

	/// <summary>
	/// The bar of the period, made of the bars added.
	/// </summary>
	public SessionBar Build()
	{
		return new SessionBar(period, openingBar.Open, high, low, closingBar.Close, barCount);
	}
}