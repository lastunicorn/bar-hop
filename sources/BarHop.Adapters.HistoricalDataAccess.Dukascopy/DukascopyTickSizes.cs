namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// The ticks Dukascopy quotes its instruments in, the smallest changes of their prices, by the names its exports give
/// them. An export does not record its tick, and writes its prices without their trailing zeros, so the decimals of its
/// prices do not give it: <c>1520.38</c> is a price of gold, quoted in ticks of <c>0.001</c>.
/// </summary>
internal static class DukascopyTickSizes
{
	/// <summary>
	/// The tick of each instrument known: the dollar pairs in ticks of <c>0.00001</c>, the yen pair, the metals and the
	/// DAX in ticks of <c>0.001</c>.
	/// </summary>
	private static readonly Dictionary<string, decimal> TickSizesByInstrument = new(StringComparer.Ordinal)
	{
		["eurusd"] = 0.00001m,
		["gbpusd"] = 0.00001m,
		["audusd"] = 0.00001m,
		["nzdusd"] = 0.00001m,
		["usdcad"] = 0.00001m,
		["usdchf"] = 0.00001m,
		["usdjpy"] = 0.001m,
		["xauusd"] = 0.001m,
		["xagusd"] = 0.001m,
		["deuidxeur"] = 0.001m
	};

	/// <summary>
	/// Finds the tick Dukascopy quotes an instrument in.
	/// </summary>
	/// <param name="instrument">The instrument, as the names of the exports write it, such as <c>eurusd</c>.</param>
	/// <returns>The size of the tick, or <c>null</c> for an instrument whose tick is not known.</returns>
	public static decimal? Find(string instrument)
	{
		return TickSizesByInstrument.TryGetValue(instrument, out decimal tickSize)
			? tickSize
			: null;
	}
}