using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.UseCases.ListSymbols;

namespace DustInTheWind.BarHop.UseCases.Tests.ListSymbols;

/// <summary>
/// The tests of <see cref="ListSymbolsUseCase"/>, on the known symbols of the domain.
/// </summary>
public sealed class ListSymbolsUseCaseTests
{
	private readonly ListSymbolsUseCase useCase = new();

	[Fact]
	public void ListsEveryKnownSymbolInTheOrderTheyAreKnownWhenTheInputNamesNone()
	{
		ListSymbolsResult result = useCase.Execute(new ListSymbolsInput([]));

		ListSymbolsResult.SuccessResult success = Assert.IsType<ListSymbolsResult.SuccessResult>(result);
		Assert.Equal(
			["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"],
			success.Symbols.Select(x => x.Name));
	}

	[Fact]
	public void ListsEachSymbolBySpecification()
	{
		ListSymbolsResult result = useCase.Execute(new ListSymbolsInput(["EURUSD", "XAUUSD"]));

		ListSymbolsResult.SuccessResult success = Assert.IsType<ListSymbolsResult.SuccessResult>(result);
		SymbolRow[] expectedSymbols =
		[
			new("EURUSD", "Euro / U.S. Dollar", SymbolCategory.Forex, 0.0001m, 0.00001m, 5),
			new("XAUUSD", "Gold / U.S. Dollar", SymbolCategory.Commodity, 0.1m, 0.001m, 3)
		];
		Assert.Equal(expectedSymbols, success.Symbols);
	}

	[Fact]
	public void ListsTheSymbolsNamedInTheInputIgnoringCaseInTheOrderTheyAreKnown()
	{
		ListSymbolsResult result = useCase.Execute(new ListSymbolsInput(["deuidxeur", "usdjpy"]));

		ListSymbolsResult.SuccessResult success = Assert.IsType<ListSymbolsResult.SuccessResult>(result);
		Assert.Equal(["USDJPY", "DEUIDXEUR"], success.Symbols.Select(x => x.Name));
	}

	[Fact]
	public void ReturnsSymbolNotFoundWithTheUnknownAndTheKnownNamesWhenANameIsTheNameOfNoKnownSymbol()
	{
		ListSymbolsResult result = useCase.Execute(new ListSymbolsInput(["GBPJPY", "EURUSD", "BTCUSD"]));

		ListSymbolsResult.SymbolNotFoundResult symbolNotFound = Assert.IsType<ListSymbolsResult.SymbolNotFoundResult>(result);
		Assert.Equal(["GBPJPY", "BTCUSD"], symbolNotFound.UnknownSymbolNames);
		Assert.Equal(
			["EURUSD", "GBPUSD", "AUDUSD", "NZDUSD", "USDCAD", "USDCHF", "USDJPY", "XAUUSD", "XAGUSD", "DEUIDXEUR"],
			symbolNotFound.KnownSymbolNames);
	}
}