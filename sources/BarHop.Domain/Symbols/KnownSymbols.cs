namespace DustInTheWind.BarHop.Domain.Symbols;

/// <summary>
/// The symbols known by name: the forex pairs, the metals, then the index, those of the Python version's
/// <c>symbol.py</c>, by what does not depend on the feed their data comes from. A currency pair's pip is fixed by
/// convention, while a metal's or an index's is only a custom. Their ticks, the smallest changes of their prices, are
/// not here, since they are the feed's: Dukascopy quotes gold to three decimals, where MetaTrader's brokers commonly
/// quote two.
/// </summary>
public static class KnownSymbols
{
	/// <summary>
	/// The euro in U.S. dollars: a pip of 0.0001.
	/// </summary>
	public static Symbol EurUsd { get; } = new("EURUSD", "Euro / U.S. Dollar", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The British pound in U.S. dollars: a pip of 0.0001.
	/// </summary>
	public static Symbol GbpUsd { get; } = new("GBPUSD", "British Pound / U.S. Dollar", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The Australian dollar in U.S. dollars: a pip of 0.0001.
	/// </summary>
	public static Symbol AudUsd { get; } = new("AUDUSD", "Australian Dollar / U.S. Dollar", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The New Zealand dollar in U.S. dollars: a pip of 0.0001.
	/// </summary>
	public static Symbol NzdUsd { get; } = new("NZDUSD", "New Zealand Dollar / U.S. Dollar", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The U.S. dollar in Canadian dollars: a pip of 0.0001.
	/// </summary>
	public static Symbol UsdCad { get; } = new("USDCAD", "U.S. Dollar / Canadian Dollar", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The U.S. dollar in Swiss francs: a pip of 0.0001.
	/// </summary>
	public static Symbol UsdChf { get; } = new("USDCHF", "U.S. Dollar / Swiss Franc", SymbolCategory.Forex, 0.0001m);

	/// <summary>
	/// The U.S. dollar in Japanese yen: a pip of 0.01, the yen pairs being quoted with two decimals fewer than the
	/// others.
	/// </summary>
	public static Symbol UsdJpy { get; } = new("USDJPY", "U.S. Dollar / Japanese Yen", SymbolCategory.Forex, 0.01m);

	/// <summary>
	/// Gold, a troy ounce in U.S. dollars: a pip of 0.1, MetaTrader's common default.
	/// </summary>
	public static Symbol XauUsd { get; } = new("XAUUSD", "Gold / U.S. Dollar", SymbolCategory.Commodity, 0.1m);

	/// <summary>
	/// Silver, a troy ounce in U.S. dollars: a pip of 0.01, MetaTrader's common default, a decimal finer than gold's.
	/// </summary>
	public static Symbol XagUsd { get; } = new("XAGUSD", "Silver / U.S. Dollar", SymbolCategory.Commodity, 0.01m);

	/// <summary>
	/// The DAX, the index of Germany's 40 largest companies, in euros, under Dukascopy's ticker: a pip of 1, the index
	/// point, since an index has no pip.
	/// </summary>
	public static Symbol DeuIdxEur { get; } = new("DEUIDXEUR", "German 40 Index", SymbolCategory.Index, 1m);

	/// <summary>
	/// Every known symbol: the forex pairs, the metals, then the index.
	/// </summary>
	public static IReadOnlyList<Symbol> All { get; } = [EurUsd, GbpUsd, AudUsd, NzdUsd, UsdCad, UsdChf, UsdJpy, XauUsd, XagUsd, DeuIdxEur];

	/// <summary>
	/// Selects the known symbols by their names, ignoring case.
	/// </summary>
	/// <param name="names">The names of the symbols to select. A name may be given more than once.</param>
	/// <returns>The symbols having one of the names, and the names no known symbol has.</returns>
	public static SymbolSelection Select(IEnumerable<string> names)
	{
		List<string> distinctNames = names
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();

		List<Symbol> symbols = All
			.Where(x => distinctNames.Contains(x.Name, StringComparer.OrdinalIgnoreCase))
			.ToList();

		List<string> unknownNames = distinctNames
			.Where(x => !All.Any(symbol => string.Equals(symbol.Name, x, StringComparison.OrdinalIgnoreCase)))
			.ToList();

		return new SymbolSelection(symbols, unknownNames);
	}

	/// <summary>
	/// Finds the known symbol of a name, ignoring case, so that the name an instrument has in historical data, such as
	/// Dukascopy's <c>eurusd</c>, finds its symbol.
	/// </summary>
	/// <param name="name">The name of the symbol.</param>
	/// <returns>The symbol, or <c>null</c> if no known symbol has the name.</returns>
	public static Symbol? Find(string name)
	{
		return All.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
	}
}