using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Synthetic;

/// <summary>
/// Bars made up at random, in place of historical data: 1000 one-minute bars from 2026-01-05, the first one opening at
/// 1.10000, and each next one at the close of the one before it. The numbers come from <see cref="Random.Shared"/>, so
/// each enumeration gives other bars. The bars have no volumes and no spread, and name no instrument, while their
/// timeframe is the one minute they are made up with, and their tick the step their prices move by. The location and
/// the conventions of the data are ignored, so the
/// bars are always given, those within the interval asked for. No bars are saved: the store makes its bars up, and
/// keeps none, so that no location is one it saves at.
/// </summary>
public sealed class RandomBarStore : IBarStore
{
	/// <summary>
	/// The number of bars given.
	/// </summary>
	private const int BarCount = 1000;

	/// <summary>
	/// The open of the first bar.
	/// </summary>
	private const decimal FirstPrice = 1.10000m;

	/// <summary>
	/// The smallest price change: each price differs from the first one by a whole number of steps.
	/// </summary>
	private const decimal PriceStep = 0.00001m;

	/// <summary>
	/// The time the first bar's period starts.
	/// </summary>
	private static readonly DateTime FirstBarTime = new(2026, 1, 5, 0, 0, 0);

	/// <summary>
	/// The length of each bar's period.
	/// </summary>
	private static readonly TimeSpan BarDuration = TimeSpan.FromMinutes(1);

	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions)
	{
		IEnumerable<BarDto> bars = GenerateBars()
			.Where(x => interval.Contains(x.Time));

		return BarsResult.Success(null, BarDuration, PriceStep, bars);
	}

	private static IEnumerable<BarDto> GenerateBars()
	{
		Random random = Random.Shared;
		DateTime time = FirstBarTime;
		decimal openPrice = FirstPrice;

		for (int i = 0; i < BarCount; i++)
		{
			decimal closePrice = openPrice + random.Next(-100, 101) * PriceStep;
			decimal highPrice = Math.Max(openPrice, closePrice) + random.Next(0, 51) * PriceStep;
			decimal lowPrice = Math.Min(openPrice, closePrice) - random.Next(0, 51) * PriceStep;

			yield return new BarDto(time, openPrice, highPrice, lowPrice, closePrice, null, null, null);

			time += BarDuration;
			openPrice = closePrice;
		}
	}

	/// <inheritdoc/>
	public SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars,
		DataConventions conventions)
	{
		return SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat);
	}
}