using System.Globalization;
using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.Domain.Tests.Symbols;

/// <summary>
/// The tests of <see cref="Symbol"/>.
/// </summary>
public sealed class SymbolTests
{
	[Fact]
	public void KeepsItsSpecification()
	{
		Symbol symbol = new("EURUSD", "Euro / U.S. Dollar", SymbolCategory.Forex, 0.0001m);

		Assert.Equal("EURUSD", symbol.Name);
		Assert.Equal("Euro / U.S. Dollar", symbol.Description);
		Assert.Equal(SymbolCategory.Forex, symbol.Category);
		Assert.Equal(0.0001m, symbol.PipSize);
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void ThrowsForAnEmptyName(string name)
	{
		Assert.Throws<ArgumentException>(() => new Symbol(name, "Test", SymbolCategory.Forex, 0.0001m));
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-0.0001")]
	public void ThrowsForAPipSizeThatIsNotPositive(string pipSize)
	{
		decimal pip = decimal.Parse(pipSize, CultureInfo.InvariantCulture);

		Assert.Throws<ArgumentException>(() => new Symbol("TEST", "Test", SymbolCategory.Forex, pip));
	}
}