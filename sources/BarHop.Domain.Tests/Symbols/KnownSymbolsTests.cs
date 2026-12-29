using System.Globalization;
using DustInTheWind.BarHop.Domain.Symbols;

namespace DustInTheWind.BarHop.Domain.Tests.Symbols;

/// <summary>
/// The tests of <see cref="KnownSymbols"/>.
/// </summary>
public sealed class KnownSymbolsTests
{
	[Fact]
	public void HoldsEveryKnownSymbol()
	{
		Symbol[] expectedSymbols =
		[
			KnownSymbols.EurUsd,
			KnownSymbols.GbpUsd,
			KnownSymbols.AudUsd,
			KnownSymbols.NzdUsd,
			KnownSymbols.UsdCad,
			KnownSymbols.UsdChf,
			KnownSymbols.UsdJpy,
			KnownSymbols.XauUsd,
			KnownSymbols.XagUsd,
			KnownSymbols.DeuIdxEur
		];

		Assert.Equal(expectedSymbols, KnownSymbols.All);
	}

	[Fact]
	public void NamesTheSymbols()
	{
		IEnumerable<string> names = KnownSymbols.All.Select(x => x.Name);

		Assert.Equal(["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"], names);
	}

	[Fact]
	public void GivesEachSymbolANameNoOtherHasIgnoringCase()
	{
		IEnumerable<string> names = KnownSymbols.All.Select(x => x.Name);

		Assert.Equal(KnownSymbols.All.Count, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
	}

	[Theory]
	[InlineData("EURUSD", "0.0001", "0.00001", 5)]
	[InlineData("USDJPY", "0.01", "0.001", 3)]
	[InlineData("XAUUSD", "0.1", "0.001", 3)]
	[InlineData("XAGUSD", "0.01", "0.001", 3)]
	[InlineData("DEUIDXEUR", "1", "0.001", 3)]
	public void HasThePipAndTheTickOfItsData(string name, string pipSize, string tickSize, int priceDecimals)
	{
		Symbol symbol = KnownSymbols.All.Single(x => x.Name == name);

		Assert.Equal(decimal.Parse(pipSize, CultureInfo.InvariantCulture), symbol.PipSize);
		Assert.Equal(decimal.Parse(tickSize, CultureInfo.InvariantCulture), symbol.TickSize);
		Assert.Equal(priceDecimals, symbol.PriceDecimals);
	}

	[Fact]
	public void SelectsTheSymbolsHavingTheNames()
	{
		SymbolSelection selection = KnownSymbols.Select(["EURUSD", "XAUUSD"]);

		Assert.Equal([KnownSymbols.EurUsd, KnownSymbols.XauUsd], selection.Symbols);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void IgnoresTheCaseOfTheNames()
	{
		SymbolSelection selection = KnownSymbols.Select(["deuidxeur"]);

		Assert.Equal([KnownSymbols.DeuIdxEur], selection.Symbols);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void SelectsTheSymbolsInTheOrderOfAll()
	{
		SymbolSelection selection = KnownSymbols.Select(["XAUUSD", "EURUSD"]);

		Assert.Equal([KnownSymbols.EurUsd, KnownSymbols.XauUsd], selection.Symbols);
	}

	[Fact]
	public void SelectsASymbolOnceWhenItsNameIsGivenTwice()
	{
		SymbolSelection selection = KnownSymbols.Select(["EURUSD", "eurusd"]);

		Assert.Equal([KnownSymbols.EurUsd], selection.Symbols);
	}

	[Fact]
	public void SelectsNothingFromNoNames()
	{
		SymbolSelection selection = KnownSymbols.Select([]);

		Assert.Empty(selection.Symbols);
		Assert.Empty(selection.UnknownNames);
	}

	[Fact]
	public void ReturnsTheNamesNoKnownSymbolHasInTheOrderTheyWereGiven()
	{
		SymbolSelection selection = KnownSymbols.Select(["GBPJPY", "EURUSD", "BTCUSD"]);

		Assert.Equal([KnownSymbols.EurUsd], selection.Symbols);
		Assert.Equal(["GBPJPY", "BTCUSD"], selection.UnknownNames);
	}

	[Fact]
	public void ReturnsAnUnknownNameOnceWhenItIsGivenTwice()
	{
		SymbolSelection selection = KnownSymbols.Select(["GBPJPY", "gbpjpy"]);

		Assert.Equal(["GBPJPY"], selection.UnknownNames);
	}

	[Fact]
	public void FindsTheSymbolOfAName()
	{
		Symbol? symbol = KnownSymbols.Find("XAUUSD");

		Assert.Same(KnownSymbols.XauUsd, symbol);
	}

	[Theory]
	[InlineData("eurusd")]
	[InlineData("EurUsd")]
	public void FindsTheSymbolOfANameIgnoringCase(string name)
	{
		Symbol? symbol = KnownSymbols.Find(name);

		Assert.Same(KnownSymbols.EurUsd, symbol);
	}

	[Theory]
	[InlineData("GBPJPY")]
	[InlineData("EURUSDm")]
	[InlineData("")]
	public void FindsNoSymbolForANameNoKnownSymbolHas(string name)
	{
		Symbol? symbol = KnownSymbols.Find(name);

		Assert.Null(symbol);
	}
}