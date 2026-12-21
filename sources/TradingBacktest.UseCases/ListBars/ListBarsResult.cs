using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.UseCases.ListBars;

/// <summary>
/// The outcome of <see cref="ListBarsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListBarsResult
{
	private ListBarsResult()
	{
	}

	/// <summary>
	/// The bars were listed.
	/// </summary>
	/// <param name="Bars">The bars, in the order the data holds them.</param>
	public sealed record SuccessResult(IReadOnlyList<BarRow> Bars) : ListBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="bars">The bars, in the order the data holds them.</param>
	public static ListBarsResult Success(IReadOnlyList<BarRow> bars)
	{
		return new SuccessResult(bars);
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsFailure Reason) : ListBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ListBarsResult BarsNotRead(BarsFailure reason)
	{
		return new BarsNotReadResult(reason);
	}
}