namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The values of the <c>--ambiguity</c> option of the <c>backtest</c> command: what the backtest does with a position
/// when one bar reaches both its stop loss and its take profit. The user types them as the Python version names them,
/// <c>exclude</c>, <c>assume-sl</c> and <c>assume-tp</c>, which <see cref="EnumNameConverter"/> reads as the kebab case
/// of their names.
/// </summary>
public enum AmbiguityOption
{
	/// <summary>
	/// The position is closed as ambiguous, at no price, so that it has no profit.
	/// </summary>
	Exclude,

	/// <summary>
	/// The bar is taken to have reached the stop loss first: the position is closed at it.
	/// </summary>
	AssumeSl,

	/// <summary>
	/// The bar is taken to have reached the take profit first: the position is closed at it.
	/// </summary>
	AssumeTp
}