using System.Diagnostics;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.TradingBacktest.UseCases.ListBars;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.ListBars;

/// <summary>
/// Displays the historical data bars as a table, one row per bar, or why they could not be read.
/// </summary>
internal sealed class ListBarsView : IView<ListBarsViewModel>
{
	private const string TimeFormat = "yyyy-MM-dd HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public void Display(ListBarsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListBarsResult.SuccessResult success:
				DisplayBars(success.Bars);
				break;

			case ListBarsResult.BarsNotReadResult barsNotRead:
				CustomConsole.WriteLineError(BarsNotReadMessage.Create(viewModel.DataLocation, barsNotRead.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplayBars(IReadOnlyList<BarRow> bars)
	{
		if (bars.Count == 0)
		{
			Console.WriteLine("There are no bars.");
			return;
		}

		DataGrid dataGrid = new("Bars");
		dataGrid.Columns.Add(new Column("Time"));
		dataGrid.Columns.Add(new Column("Open", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("High", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Low", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Close", HorizontalAlignment.Right));

		foreach (BarRow bar in bars)
		{
			dataGrid.Rows.Add(
				bar.Time.ToString(TimeFormat),
				bar.Open.ToString(),
				bar.High.ToString(),
				bar.Low.ToString(),
				bar.Close.ToString());
		}

		dataGrid.Display();
	}
}