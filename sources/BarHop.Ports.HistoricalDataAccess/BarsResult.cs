namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// What <see cref="IBarStore.GetBars"/> returns: one of the records nested in it.
/// </summary>
public abstract record BarsResult
{
	private BarsResult()
	{
	}

	/// <summary>
	/// There is historical data at the location.
	/// </summary>
	/// <param name="Instrument">
	/// The instrument the data is of, as the data names it, such as <c>EURUSD</c> or <c>eurusd</c>, or <c>null</c> if
	/// the data does not name it.
	/// </param>
	/// <param name="Bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public sealed record SuccessResult(string? Instrument, IEnumerable<BarDto> Bars) : BarsResult;

	/// <summary>
	/// Creates the outcome of a location holding historical data: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">
	/// The instrument the data is of, as the data names it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public static BarsResult Success(string? instrument, IEnumerable<BarDto> bars)
	{
		return new SuccessResult(instrument, bars);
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