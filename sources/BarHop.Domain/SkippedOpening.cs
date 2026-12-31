using DustInTheWind.BarHop.Domain.Strategies;

namespace DustInTheWind.BarHop.Domain;

/// <summary>
/// A position a strategy asked for that a <see cref="Backtest"/> did not open, since the open of the bar it was to be
/// filled at was not strictly between its levels, as when the price gapped past its stop loss.
/// </summary>
/// <param name="Opening">The position asked for.</param>
/// <param name="Time">The time of the bar it was to be opened on, the start of its period.</param>
/// <param name="Price">The open of that bar, the price it was to be filled at.</param>
public sealed record SkippedOpening(PositionOpening Opening, DateTime Time, decimal Price);