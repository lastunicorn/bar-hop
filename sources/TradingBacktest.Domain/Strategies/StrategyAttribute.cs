namespace DustInTheWind.TradingBacktest.Domain.Strategies;

/// <summary>
/// Names a strategy, so that it can be created by its name. Every class implementing <see cref="IStrategy"/> has one.
/// </summary>
/// <param name="name">The strategy's name, unique among the strategies, ignoring case.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class StrategyAttribute(string name) : Attribute
{
	/// <summary>
	/// The strategy's name.
	/// </summary>
	public string Name { get; } = name;
}