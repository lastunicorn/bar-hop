namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// How a closed <see cref="Position"/> ended: what closed it.
/// </summary>
public enum PositionOutcome
{
	/// <summary>
	/// A bar reached its stop loss, which it was closed at.
	/// </summary>
	StopLossHit,

	/// <summary>
	/// A bar reached its take profit, which it was closed at.
	/// </summary>
	TakeProfitHit,

	/// <summary>
	/// The strategy asked to close it, which it was at the open of the next bar.
	/// </summary>
	ClosedByStrategy,

	/// <summary>
	/// Its time limit was reached, at the open of the bar it was closed at.
	/// </summary>
	TimeLimitReached,

	/// <summary>
	/// It was still open when the bars ran out, at the end of the data or of the time interval run on, and was closed
	/// at the close of the last bar.
	/// </summary>
	EndOfData,

	/// <summary>
	/// A bar reached both its stop loss and its take profit, so that which one it reached first is not known. It was
	/// closed at that bar's time, at no price, so that it has no profit.
	/// </summary>
	Ambiguous
}