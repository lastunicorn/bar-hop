using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.UseCases.ListSymbols;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSymbols;

/// <summary>
/// Displays the symbols as a table, one row per symbol, with what it is, the size of its pip and of its tick, written
/// with its own decimals, and the number of those decimals, or, on stderr, the names that no known symbol has.
/// </summary>
internal sealed class ListSymbolsView : ViewBase<ListSymbolsViewModel>
{
	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public override void Display(ListSymbolsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListSymbolsResult.SuccessResult success:
				DisplaySymbols(success.Symbols);
				break;

			case ListSymbolsResult.SymbolNotFoundResult symbolNotFound:
				WriteError(SymbolNotFoundMessage.Create(symbolNotFound.UnknownSymbolNames, symbolNotFound.KnownSymbolNames));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplaySymbols(IReadOnlyList<SymbolRow> symbols)
	{
		DataGrid dataGrid = new("Symbols");
		dataGrid.Columns.Add(new Column("Symbol"));
		dataGrid.Columns.Add(new Column("Description"));
		dataGrid.Columns.Add(new Column("Category"));
		dataGrid.Columns.Add(new Column("Pip size", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Tick size", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Decimals", HorizontalAlignment.Right));

		foreach (SymbolRow symbol in symbols)
		{
			string sizeFormat = $"F{symbol.PriceDecimals}";

			dataGrid.Rows.Add(
				symbol.Name,
				symbol.Description,
				FormatCategory(symbol.Category),
				symbol.PipSize.ToString(sizeFormat),
				symbol.TickSize.ToString(sizeFormat),
				symbol.PriceDecimals.ToString());
		}

		dataGrid.Display();
	}

	private static string FormatCategory(SymbolCategory category)
	{
		return category switch
		{
			SymbolCategory.Forex => "Forex",
			SymbolCategory.Commodity => "Commodity",
			SymbolCategory.Index => "Index",
			_ => throw new UnreachableException()
		};
	}
}