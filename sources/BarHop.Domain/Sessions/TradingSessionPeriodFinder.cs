using System.Diagnostics.CodeAnalysis;

namespace DustInTheWind.BarHop.Domain.Sessions;

/// <summary>
/// Finds the period of a trading session holding each instant it is given: the last period starting at the instant or
/// before it, when the instant is before its end. Since the ends of the periods follow each other as their starts do, no
/// earlier period holds the instant then, and of two periods holding it, the later one is found. The finder remembers
/// that period and the one after it, so that the instants given in order, as the bars of historical data are, are placed
/// by comparing them with the bounds of those two, new periods being computed once a day.
/// </summary>
/// <param name="session">The session whose periods are found.</param>
internal sealed class TradingSessionPeriodFinder(TradingSession session)
{
	/// <summary>
	/// The last period starting at the last instant given, or before it.
	/// </summary>
	private TradingSessionPeriod? period;

	/// <summary>
	/// The period starting the day after <see cref="period"/>'s, after the last instant given.
	/// </summary>
	private TradingSessionPeriod? nextPeriod;

	/// <summary>
	/// The period of the session holding an instant, from its start, included, to its end, excluded, or <c>null</c> when
	/// the session is not running then.
	/// </summary>
	/// <param name="time">The instant, in UTC.</param>
	public TradingSessionPeriod? FindPeriodContaining(DateTime time)
	{
		if (period is null || nextPeriod is null || time < period.Start || time >= nextPeriod.Start)
			MoveTo(time);

		return time < period.End
			? period
			: null;
	}

	[MemberNotNull(nameof(period), nameof(nextPeriod))]
	private void MoveTo(DateTime time)
	{
		DateOnly date = session.GetLastStartDate(time);

		period = session.GetPeriodStartingOn(date);
		nextPeriod = session.GetPeriodStartingOn(date.AddDays(1));
	}
}