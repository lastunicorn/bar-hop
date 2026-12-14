namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// Creates strategies by their names. Each strategy is registered with it first, under its name, which is then
/// matched ignoring case.
/// </summary>
public sealed class StrategyFactory
{
	private readonly Dictionary<string, Func<IStrategy>> creators = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// The names of the strategies registered, in alphabetical order.
	/// </summary>
	public IReadOnlyList<string> Names => creators.Keys.Order(StringComparer.OrdinalIgnoreCase).ToList();

	/// <summary>
	/// Registers a strategy under its name.
	/// </summary>
	/// <param name="name">The strategy's name.</param>
	/// <param name="create">Creates a new instance of the strategy, at each call.</param>
	/// <exception cref="ArgumentException">The name is empty, or another strategy is registered under it.</exception>
	public void Register(string name, Func<IStrategy> create)
	{
		if (string.IsNullOrWhiteSpace(name))
			throw new ArgumentException("The strategy's name is empty.", nameof(name));

		if (!creators.TryAdd(name, create))
			throw new ArgumentException($"Another strategy is registered as '{name}'.", nameof(name));
	}

	/// <summary>
	/// Creates a new instance of the strategy registered under the name.
	/// </summary>
	/// <returns>The strategy, or <c>null</c> when none is registered under the name.</returns>
	public IStrategy? Create(string name)
	{
		return creators.TryGetValue(name, out Func<IStrategy>? create)
			? create()
			: null;
	}
}