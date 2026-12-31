namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// A position the strategy asked for that the backtest did not open, since the open of the bar it was to be filled at
/// was not strictly between its stop loss and its take profit: a read model, one row of the skipped openings list.
/// </summary>
/// <param name="Side">Whether the position was to profit from a rising or a falling price.</param>
/// <param name="Time">The time of the bar it was to be opened on.</param>
/// <param name="Price">The open of that bar, the price it was to be filled at.</param>
/// <param name="StopLoss">The price it was to be closed at, at a loss, or <c>null</c> for none.</param>
/// <param name="TakeProfit">The price it was to be closed at, at a profit, or <c>null</c> for none.</param>
public sealed record SkippedOpeningRow(
	PositionSide Side,
	DateTime Time,
	decimal Price,
	decimal? StopLoss,
	decimal? TakeProfit);