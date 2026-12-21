using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// The outcome of <see cref="RunBacktestUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record RunBacktestResult
{
	private RunBacktestResult()
	{
	}

	/// <summary>
	/// The strategy was backtested.
	/// </summary>
	/// <param name="Positions">The positions opened, in the order they were opened.</param>
	public sealed record SuccessResult(IReadOnlyList<PositionRow> Positions) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a strategy that was backtested: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="positions">The positions opened, in the order they were opened.</param>
	public static RunBacktestResult Success(IReadOnlyList<PositionRow> positions)
	{
		return new SuccessResult(positions);
	}

	/// <summary>
	/// No strategy has the name asked for.
	/// </summary>
	/// <param name="KnownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public sealed record StrategyNotFoundResult(IReadOnlyList<string> KnownStrategyNames) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a name that no strategy has: a <see cref="StrategyNotFoundResult"/>.
	/// </summary>
	/// <param name="knownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public static RunBacktestResult StrategyNotFound(IReadOnlyList<string> knownStrategyNames)
	{
		return new StrategyNotFoundResult(knownStrategyNames);
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsFailure Reason) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static RunBacktestResult BarsNotRead(BarsFailure reason)
	{
		return new BarsNotReadResult(reason);
	}
}