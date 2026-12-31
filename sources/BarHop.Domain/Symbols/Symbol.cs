namespace DustInTheWind.BarHop.Domain.Symbols;

/// <summary>
/// A tradeable instrument's fixed specification, what does not depend on the price feed its data comes from: what it is,
/// and the size of its pip, the unit a move of its price is counted in. The size of its tick, the smallest change of its
/// price, which gives the decimals its prices are written with, is the feed's, a broker's or a vendor's, so it is not
/// here. It knows nothing of bars or of the prices observed.
/// </summary>
public sealed class Symbol
{
	/// <summary>
	/// Creates a symbol.
	/// </summary>
	/// <exception cref="ArgumentException">The name is empty, or only spaces, or the pip size is not positive.</exception>
	public Symbol(string name, string description, SymbolCategory category, decimal pipSize)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("A symbol has a name.", nameof(name));

		if (pipSize <= 0)
			throw new ArgumentException($"The pip size ({pipSize}) is not positive.", nameof(pipSize));

		Name = name;
		Description = description;
		Category = category;
		PipSize = pipSize;
	}

	/// <summary>
	/// The name the symbol is known by, its ticker, such as EURUSD.
	/// </summary>
	public string Name { get; }

	/// <summary>
	/// What the instrument is, such as Euro / U.S. Dollar.
	/// </summary>
	public string Description { get; }

	/// <summary>
	/// What kind of instrument it is.
	/// </summary>
	public SymbolCategory Category { get; }

	/// <summary>
	/// The size of a pip, in the unit of the prices: the unit a move of the price is counted in, by convention, such as
	/// 0.0001 for EURUSD, whatever the feed quoting it.
	/// </summary>
	public decimal PipSize { get; }
}