namespace DustInTheWind.BarHop.Domain.Symbols;

/// <summary>
/// A tradeable instrument's fixed specification: what it is, the size of its pip, the unit a move of its price is counted
/// in, and the size of its tick, the smallest change of its price, which gives the decimals its prices are written with.
/// It knows nothing of bars or of the prices observed.
/// </summary>
public sealed class Symbol
{
	/// <summary>
	/// Creates a symbol.
	/// </summary>
	/// <exception cref="ArgumentException">
	/// The name is empty, or only spaces, a size is not positive, or the pip size is not a whole number of ticks.
	/// </exception>
	public Symbol(string name, string description, SymbolCategory category, decimal pipSize, decimal tickSize)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("A symbol has a name.", nameof(name));

		if (pipSize <= 0)
			throw new ArgumentException($"The pip size ({pipSize}) is not positive.", nameof(pipSize));

		if (tickSize <= 0)
			throw new ArgumentException($"The tick size ({tickSize}) is not positive.", nameof(tickSize));

		if (pipSize % tickSize != 0)
			throw new ArgumentException($"The pip size ({pipSize}) is not a whole number of ticks ({tickSize}).", nameof(pipSize));

		Name = name;
		Description = description;
		Category = category;
		PipSize = pipSize;
		TickSize = tickSize;
		PriceDecimals = CountDecimals(tickSize);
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
	/// 0.0001 for EURUSD. A whole number of ticks.
	/// </summary>
	public decimal PipSize { get; }

	/// <summary>
	/// The size of a tick, in the unit of the prices: the smallest change of the price, as the data quotes it, such as
	/// 0.00001 for EURUSD.
	/// </summary>
	public decimal TickSize { get; }

	/// <summary>
	/// The number of decimals a price is written with: those of the tick size, its trailing zeros ignored, such as 5 for
	/// EURUSD, or 0 for a tick that is a whole number.
	/// </summary>
	public int PriceDecimals { get; }

	private static int CountDecimals(decimal value)
	{
		int decimals = 0;

		while (value != decimal.Truncate(value))
		{
			value *= 10;
			decimals++;
		}

		return decimals;
	}
}