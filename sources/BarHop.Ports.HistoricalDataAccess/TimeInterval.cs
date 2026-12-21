namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// The times an <see cref="IBarSource"/> gives the bars of: those from its start, included, to its end, excluded, so
/// that intervals following each other share no bar. Its times are on the clock of the bars' times. An interval whose
/// end is not after its start holds no time.
/// </summary>
/// <param name="Start">The first time of the interval, or <c>null</c> for no limit before.</param>
/// <param name="End">The time right after the interval, or <c>null</c> for no limit after.</param>
public sealed record TimeInterval(DateTime? Start, DateTime? End)
{
	/// <summary>
	/// The interval holding every time: no bar is left out.
	/// </summary>
	public static TimeInterval Unbounded { get; } = new(null, null);

	/// <summary>
	/// Tells whether a time is within the interval: not before its start, and before its end.
	/// </summary>
	public bool Contains(DateTime time)
	{
		return (Start is null || time >= Start) && (End is null || time < End);
	}
}