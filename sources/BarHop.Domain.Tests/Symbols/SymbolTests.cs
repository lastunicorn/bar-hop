using System.Globalization;
using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.Domain.Tests.Symbols;

/// <summary>
/// The tests of <see cref="Symbol"/>.
/// </summary>
public sealed class SymbolTests
{
	[Theory]
	[InlineData("0.00001", 5)]
	[InlineData("0.001", 3)]
	[InlineData("0.25", 2)]
	[InlineData("1", 0)]
	[InlineData("5", 0)]
	public void WritesItsPricesWithTheDecimalsOfItsTickSize(string tickSize, int expectedDecimals)
	{
		decimal tick = decimal.Parse(tickSize, CultureInfo.InvariantCulture);
		Symbol symbol = new("TEST", "Test", SymbolCategory.Index, tick * 10, tick);

		Assert.Equal(expectedDecimals, symbol.PriceDecimals);
	}

	[Fact]
	public void IgnoresTheTrailingZerosOfItsTickSize()
	{
		Symbol symbol = new("TEST", "Test", SymbolCategory.Forex, 0.000100m, 0.000010m);

		Assert.Equal(5, symbol.PriceDecimals);
	}

	[Fact]
	public void KeepsItsSpecification()
	{
		Symbol symbol = new("EURUSD", "Euro / U.S. Dollar", SymbolCategory.Forex, 0.0001m, 0.00001m);

		Assert.Equal("EURUSD", symbol.Name);
		Assert.Equal("Euro / U.S. Dollar", symbol.Description);
		Assert.Equal(SymbolCategory.Forex, symbol.Category);
		Assert.Equal(0.0001m, symbol.PipSize);
		Assert.Equal(0.00001m, symbol.TickSize);
	}

	[Theory]
	[InlineData("")]
	[InlineData("  ")]
	public void ThrowsForAnEmptyName(string name)
	{
		Assert.Throws<ArgumentException>(() => new Symbol(name, "Test", SymbolCategory.Forex, 0.0001m, 0.00001m));
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-0.0001")]
	public void ThrowsForAPipSizeThatIsNotPositive(string pipSize)
	{
		decimal pip = decimal.Parse(pipSize, CultureInfo.InvariantCulture);

		Assert.Throws<ArgumentException>(() => new Symbol("TEST", "Test", SymbolCategory.Forex, pip, 0.00001m));
	}

	[Theory]
	[InlineData("0")]
	[InlineData("-0.00001")]
	public void ThrowsForATickSizeThatIsNotPositive(string tickSize)
	{
		decimal tick = decimal.Parse(tickSize, CultureInfo.InvariantCulture);

		Assert.Throws<ArgumentException>(() => new Symbol("TEST", "Test", SymbolCategory.Forex, 0.0001m, tick));
	}

	[Fact]
	public void ThrowsForAPipSizeThatIsNotAWholeNumberOfTicks()
	{
		Assert.Throws<ArgumentException>(() => new Symbol("TEST", "Test", SymbolCategory.Index, 1m, 0.3m));
	}
}