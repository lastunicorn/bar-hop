namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// What a <see cref="Backtest"/> does with a position when one bar reaches both its stop loss and its take profit:
/// the bar's open, high, low and close do not tell which one it reached first.
/// </summary>
public enum AmbiguityPolicy
{
	/// <summary>
	/// The position is closed as <see cref="PositionOutcome.Ambiguous"/>, at no price, so that it has no profit.
	/// </summary>
	Exclude,

	/// <summary>
	/// The bar is taken to have reached the stop loss first: the position is closed at it, as
	/// <see cref="PositionOutcome.StopLossHit"/>.
	/// </summary>
	AssumeStopLoss,

	/// <summary>
	/// The bar is taken to have reached the take profit first: the position is closed at it, as
	/// <see cref="PositionOutcome.TakeProfitHit"/>.
	/// </summary>
	AssumeTakeProfit
}