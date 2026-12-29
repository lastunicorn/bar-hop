namespace DustInTheWind.BarHop.Domain.Symbols;

/// <summary>
/// What kind of instrument a <see cref="Symbol"/> is: only the kinds of the known symbols so far.
/// </summary>
public enum SymbolCategory
{
	/// <summary>
	/// A currency pair, the price of a currency in another, such as EURUSD.
	/// </summary>
	Forex,

	/// <summary>
	/// A commodity priced in a currency, such as gold in U.S. dollars.
	/// </summary>
	Commodity,

	/// <summary>
	/// A stock index, such as the DAX.
	/// </summary>
	Index
}