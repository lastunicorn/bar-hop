using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListSymbols;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSymbols;

/// <summary>
/// Displays the symbols as a table, one row per symbol, with what it is and the size of its pip, written as it is, or, on
/// stderr, the names that no known symbol has. A symbol has no tick, which is the feed's.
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
		DataGrid dataGrid = new(new SymbolsTitle());
		dataGrid.Columns.Add(new Column("Symbol"));
		dataGrid.Columns.Add(new Column("Description"));
		dataGrid.Columns.Add(new Column("Category"));
		dataGrid.Columns.Add(new Column("Pip size", HorizontalAlignment.Right));

		foreach (SymbolRow symbol in symbols)
		{
			dataGrid.Rows.Add(
				symbol.Name,
				symbol.Description,
				FormatCategory(symbol.Category),
				symbol.PipSize.ToString());
		}

		dataGrid.Display();
	}

	private static string FormatCategory(SymbolRowCategory category)
	{
		return category switch
		{
			SymbolRowCategory.Forex => "Forex",
			SymbolRowCategory.Commodity => "Commodity",
			SymbolRowCategory.Index => "Index",
			_ => throw new UnreachableException()
		};
	}
}