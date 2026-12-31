namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// How the prices of historical data are written: with the decimals of the tick they are quoted in, such as
/// <c>1.03508</c> for EURUSD in ticks of <c>0.00001</c>, whatever the decimals the data writes them with, or, without
/// decimals, when the tick is not known, as the data writes them. A profit, the difference of two prices, is written the
/// same way, but not a spread, a mean of differences, which has more decimals than the prices: Dukascopy's EURUSD
/// spreads, such as <c>0.000025</c>, are means of four differences of a tick of <c>0.00001</c>.
/// </summary>
/// <param name="decimals">The decimals of the tick of the data, or <c>null</c> if it is not known.</param>
internal sealed class PriceFormat(int? decimals)
{
	/// <summary>
	/// The format of a fixed number of decimals, or <c>null</c> for the general one, which keeps those of the price.
	/// </summary>
	private readonly string? format = decimals is null ? null : $"F{decimals}";

	/// <summary>
	/// Writes a price, rounded to the decimals of the tick, if any.
	/// </summary>
	public string Format(decimal price)
	{
		return price.ToString(format);
	}
}