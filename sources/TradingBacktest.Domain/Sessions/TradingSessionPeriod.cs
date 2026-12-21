namespace DustInTheWind.TradingBacktest.Domain.Sessions;

/// <summary>
/// The period a trading session runs on one day, from its start to its end, as instants in UTC. The start is in the
/// period, the end is not.
/// </summary>
public sealed class TradingSessionPeriod
{
	/// <summary>
	/// Creates the period of a session.
	/// </summary>
	/// <exception cref="ArgumentException">The end is not after the start.</exception>
	public TradingSessionPeriod(TradingSession session, DateTime start, DateTime end)
	{
		if (end <= start)
			throw new ArgumentException($"The end ({end}) is not after the start ({start}).", nameof(end));

		Session = session;
		Start = start;
		End = end;
	}

	/// <summary>
	/// The session running in the period.
	/// </summary>
	public TradingSession Session { get; }

	/// <summary>
	/// When the session starts, in UTC.
	/// </summary>
	public DateTime Start { get; }

	/// <summary>
	/// When the session ends, in UTC: the first instant after it.
	/// </summary>
	public DateTime End { get; }
}