namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// What the backtest does with a position when one bar reaches both its stop loss and its take profit, in a
/// <see cref="RunBacktestInput"/>: the bar's open, high, low and close do not tell which one it reached first.
/// </summary>
public enum AmbiguityHandling
{
	/// <summary>
	/// The position is closed as <see cref="PositionRowOutcome.Ambiguous"/>, at no price, so that it has no profit.
	/// </summary>
	Exclude,

	/// <summary>
	/// The bar is taken to have reached the stop loss first: the position is closed at it.
	/// </summary>
	AssumeStopLoss,

	/// <summary>
	/// The bar is taken to have reached the take profit first: the position is closed at it.
	/// </summary>
	AssumeTakeProfit
}