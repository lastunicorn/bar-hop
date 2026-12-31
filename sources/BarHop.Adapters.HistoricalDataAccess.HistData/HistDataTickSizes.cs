namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The ticks HistData quotes its instruments in, the smallest changes of their prices, by the names its downloads give
/// them, for those checked against the downloads. A download does not record its tick, and writes its prices with six
/// decimals whatever it is, so the decimals of its prices do not give it: EURUSD's sixth decimal is always 0.
/// </summary>
internal static class HistDataTickSizes
{
	/// <summary>
	/// The tick of each instrument checked: EURUSD in ticks of <c>0.00001</c>, as every price of its downloads from 2016
	/// to 2026 is.
	/// </summary>
	private static readonly Dictionary<string, decimal> TickSizesByInstrument = new(StringComparer.Ordinal)
	{
		["EURUSD"] = 0.00001m
	};

	/// <summary>
	/// Finds the tick HistData quotes an instrument in.
	/// </summary>
	/// <param name="instrument">The instrument, as the names of the downloads write it, such as <c>EURUSD</c>.</param>
	/// <returns>The size of the tick, or <c>null</c> for an instrument whose tick is not known.</returns>
	public static decimal? Find(string instrument)
	{
		return TickSizesByInstrument.TryGetValue(instrument, out decimal tickSize)
			? tickSize
			: null;
	}
}