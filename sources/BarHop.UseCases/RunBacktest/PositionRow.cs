namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// One position opened by the backtest: a read model, one row of the positions list.
/// </summary>
/// <param name="Side">Whether the position profits from a rising or a falling price.</param>
/// <param name="OpenTime">When the position was opened.</param>
/// <param name="OpenPrice">The price the position was opened at.</param>
/// <param name="StopLoss">The price the position was to be closed at, at a loss, or <c>null</c> for none.</param>
/// <param name="TakeProfit">The price the position was to be closed at, at a profit, or <c>null</c> for none.</param>
/// <param name="CloseTime">When the position was closed; <c>null</c> while it is open.</param>
/// <param name="ClosePrice">
/// The price the position was closed at; <c>null</c> while it is open, or when it ended
/// <see cref="PositionRowOutcome.Ambiguous"/>.
/// </param>
/// <param name="Outcome">How the position ended; <c>null</c> while it is open.</param>
/// <param name="Profit">
/// The price difference earned, negative for a loss; <c>null</c> while it is open, or when it ended
/// <see cref="PositionRowOutcome.Ambiguous"/>.
/// </param>
public sealed record PositionRow(
	PositionSide Side,
	DateTime OpenTime,
	decimal OpenPrice,
	decimal? StopLoss,
	decimal? TakeProfit,
	DateTime? CloseTime,
	decimal? ClosePrice,
	PositionRowOutcome? Outcome,
	decimal? Profit);