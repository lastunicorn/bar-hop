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
	public sealed record Backtested(IReadOnlyList<PositionRow> Positions) : RunBacktestResult;

	/// <summary>
	/// No strategy has the name asked for.
	/// </summary>
	/// <param name="KnownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public sealed record StrategyNotFound(IReadOnlyList<string> KnownStrategyNames) : RunBacktestResult;
}