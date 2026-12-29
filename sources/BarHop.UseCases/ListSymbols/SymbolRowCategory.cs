namespace DustInTheWind.BarHop.UseCases.ListSymbols;

/// <summary>
/// What kind of instrument a symbol is, in a <see cref="SymbolRow"/>.
/// </summary>
public enum SymbolRowCategory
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