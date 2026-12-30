namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// The bar stores the application holds, each one by the name of its format, such as <c>histdata</c>, so that a use
/// case reads the data of each request with the store of the format the request names. The names are those the
/// composition root gives, and are matched ignoring case. The catalog does no I/O: it finds a store among those it is
/// given.
/// </summary>
public sealed class BarStoreCatalog
{
	private readonly Dictionary<string, IBarStore> storesByFormat = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// Builds the catalog of the stores given, each one with the name of its format.
	/// </summary>
	/// <param name="stores">The stores, each with the name of its format, in the order the formats are listed.</param>
	/// <exception cref="ArgumentException">A name is empty, or two stores have one name, ignoring case.</exception>
	public BarStoreCatalog(IEnumerable<KeyValuePair<string, IBarStore>> stores)
	{
		ArgumentNullException.ThrowIfNull(stores);

		List<string> formats = [];

		foreach ((string format, IBarStore store) in stores)
		{
			if (string.IsNullOrWhiteSpace(format))
				throw new ArgumentException("A bar store has an empty format name.", nameof(stores));

			ArgumentNullException.ThrowIfNull(store);

			if (!storesByFormat.TryAdd(format, store))
				throw new ArgumentException($"Several bar stores have the format name {format}.", nameof(stores));

			formats.Add(format);
		}

		Formats = formats;
	}

	/// <summary>
	/// The names of the formats, in the order the stores were given.
	/// </summary>
	public IReadOnlyList<string> Formats { get; }

	/// <summary>
	/// Finds the store of a format.
	/// </summary>
	/// <param name="format">The name of the format, matched ignoring case.</param>
	/// <returns>The store, or <c>null</c> when no store has the name.</returns>
	public IBarStore? Find(string format)
	{
		ArgumentNullException.ThrowIfNull(format);

		return storesByFormat.GetValueOrDefault(format);
	}
}