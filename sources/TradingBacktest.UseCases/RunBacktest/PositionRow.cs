using DustInTheWind.TradingBacktest.Domain;

namespace DustInTheWind.TradingBacktest.UseCases.RunBacktest;

/// <summary>
/// One position opened by the backtest: a read model, one row of the positions list.
/// </summary>
/// <param name="Side">Whether the position profits from a rising or a falling price.</param>
/// <param name="OpenTime">When the position was opened.</param>
/// <param name="OpenPrice">The price the position was opened at.</param>
/// <param name="CloseTime">When the position was closed; <c>null</c> while it is open.</param>
/// <param name="ClosePrice">The price the position was closed at; <c>null</c> while it is open.</param>
/// <param name="Profit">The price difference earned, negative for a loss; <c>null</c> while it is open.</param>
public sealed record PositionRow(
	Side Side,
	DateTime OpenTime,
	decimal OpenPrice,
	DateTime? CloseTime,
	decimal? ClosePrice,
	decimal? Profit);