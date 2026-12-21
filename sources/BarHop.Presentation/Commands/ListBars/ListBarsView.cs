using System.Diagnostics;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// Displays the historical data bars as a table, one row per bar, or why they could not be listed. The columns of the
/// volumes and of the spread are displayed only when some bar has a value for them.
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

			case ListBarsResult.InvalidTimeframeResult:
				CustomConsole.WriteLineError($"'{viewModel.Timeframe}' is not a timeframe. A timeframe is a whole number of minutes (m), "
					+ "hours (h) or days (d) that divides a day, such as 5m, 15m, 1h, 4h or 1d.");
				break;

			case ListBarsResult.InvalidTimeIntervalResult:
				CustomConsole.WriteLineError("The end time is not after the start time. The bars displayed are those starting from the "
					+ "start time, included, to the end time, excluded.");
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

		bool hasTickVolumes = bars.Any(x => x.TickVolume is not null);
		bool hasRealVolumes = bars.Any(x => x.RealVolume is not null);
		bool hasSpreads = bars.Any(x => x.Spread is not null);

		DataGrid dataGrid = new("Bars");
		dataGrid.Columns.Add(new Column("Time"));
		dataGrid.Columns.Add(new Column("Open", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("High", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Low", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Close", HorizontalAlignment.Right));

		if (hasTickVolumes)
			dataGrid.Columns.Add(new Column("Tick volume", HorizontalAlignment.Right));

		if (hasRealVolumes)
			dataGrid.Columns.Add(new Column("Real volume", HorizontalAlignment.Right));

		if (hasSpreads)
			dataGrid.Columns.Add(new Column("Spread", HorizontalAlignment.Right));

		foreach (BarRow bar in bars)
		{
			List<string> cells =
			[
				bar.Time.ToString(TimeFormat),
				bar.Open.ToString(),
				bar.High.ToString(),
				bar.Low.ToString(),
				bar.Close.ToString()
			];

			if (hasTickVolumes)
				cells.Add(bar.TickVolume?.ToString() ?? string.Empty);

			if (hasRealVolumes)
				cells.Add(bar.RealVolume?.ToString() ?? string.Empty);

			if (hasSpreads)
				cells.Add(bar.Spread?.ToString() ?? string.Empty);

			dataGrid.Rows.Add(cells.ToArray());
		}

		dataGrid.Display();
	}
}