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
	
	public static RunBacktestResult Success(IReadOnlyList<PositionRow> positions)
	{
		return new SuccessResult(positions);
	}

	/// <summary>
	/// No strategy has the name asked for.
	/// </summary>
	/// <param name="KnownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public sealed record StrategyNotFoundResult(IReadOnlyList<string> KnownStrategyNames) : RunBacktestResult;

	public static RunBacktestResult StrategyNotFound(IReadOnlyList<string> knownStrategyNames)
	{
		return new StrategyNotFoundResult(knownStrategyNames);
	}

	/// <summary>
	/// The strategy was found and created, and the backtest ran without errors.
	/// </summary>
	public sealed record OkResult : RunBacktestResult;
	
	public static readonly RunBacktestResult Ok = new OkResult();
}