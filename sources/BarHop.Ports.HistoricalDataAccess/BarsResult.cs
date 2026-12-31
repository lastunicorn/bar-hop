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
	/// <param name="Timeframe">
	/// The length of the bars, as the data names it, such as one minute for <c>M1</c> or <c>m1</c>, or <c>null</c> if the
	/// data does not name it, or names one that has no fixed length, such as a month.
	/// </param>
	/// <param name="Bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public sealed record SuccessResult(string? Instrument, TimeSpan? Timeframe, IEnumerable<BarDto> Bars) : BarsResult
	{
		/// <summary>
		/// The size of the tick the prices are quoted in, the smallest change of the price at the feed the data comes
		/// from, such as <c>0.00001</c> for EURUSD: the one the store knows of the data, such as the tick its format
		/// quotes the instrument in, or, when it knows none, the one the conventions give, or <c>null</c> when neither
		/// does. A property rather than a parameter, so that a store built before it still runs.
		/// </summary>
		public decimal? TickSize { get; init; }
	}

	/// <summary>
	/// Creates the outcome of a location holding historical data: a <see cref="SuccessResult"/>, without a tick size.
	/// </summary>
	/// <param name="instrument">
	/// The instrument the data is of, as the data names it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="timeframe">
	/// The length of the bars, as the data names it, or <c>null</c> if the data does not name it, or names one that has
	/// no fixed length.
	/// </param>
	/// <param name="bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public static BarsResult Success(string? instrument, TimeSpan? timeframe, IEnumerable<BarDto> bars)
	{
		return new SuccessResult(instrument, timeframe, bars);
	}

	/// <summary>
	/// Creates the outcome of a location holding historical data: a <see cref="SuccessResult"/>, with a tick size.
	/// </summary>
	/// <param name="instrument">
	/// The instrument the data is of, as the data names it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="timeframe">
	/// The length of the bars, as the data names it, or <c>null</c> if the data does not name it, or names one that has
	/// no fixed length.
	/// </param>
	/// <param name="tickSize">
	/// The size of the tick the prices are quoted in: the one the store knows of the data, or, when it knows none, the
	/// one the conventions give, or <c>null</c> when neither does.
	/// </param>
	/// <param name="bars">Its bars, which may be read as they are enumerated, so they are enumerated once.</param>
	public static BarsResult Success(string? instrument, TimeSpan? timeframe, decimal? tickSize, IEnumerable<BarDto> bars)
	{
		return new SuccessResult(instrument, timeframe, bars) { TickSize = tickSize };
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