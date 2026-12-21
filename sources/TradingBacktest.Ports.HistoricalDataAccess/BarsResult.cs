namespace DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

/// <summary>
/// What <see cref="IBarSource.GetBars"/> returns: one of the records nested in it.
/// </summary>
public abstract record BarsResult
{
	private BarsResult()
	{
	}

	/// <summary>
	/// There is historical data at the location.
	/// </summary>
	/// <param name="Bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public sealed record SuccessResult(IEnumerable<BarDto> Bars) : BarsResult;

	/// <summary>
	/// Creates the outcome of a location holding historical data: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public static BarsResult Success(IEnumerable<BarDto> bars)
	{
		return new SuccessResult(bars);
	}

	/// <summary>
	/// The bars could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record NotReadResult(BarsFailure Reason) : BarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="NotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static BarsResult NotRead(BarsFailure reason)
	{
		return new NotReadResult(reason);
	}
}