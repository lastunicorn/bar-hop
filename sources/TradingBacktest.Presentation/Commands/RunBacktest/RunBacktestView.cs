using System.Diagnostics;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.TradingBacktest.Domain;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;

namespace DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;

/// <summary>
/// Displays the positions opened by the backtest as a table, one row per position,
/// or why the backtest could not be run.
/// </summary>
internal sealed class RunBacktestView : IView<RunBacktestViewModel>
{
	private const string TimeFormat = "yyyy-MM-dd HH:mm";
	private const string Missing = "-";

	/// <summary>
	/// Displays the outcome of the backtest.
	/// </summary>
	public void Display(RunBacktestViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case RunBacktestResult.SuccessResult success:
				DisplayPositions(success.Positions);
				break;

			case RunBacktestResult.StrategyNotFoundResult strategyNotFound:
				DisplayStrategyNotFound(viewModel.StrategyName, strategyNotFound.KnownStrategyNames);
				break;

			case RunBacktestResult.BarsNotReadResult barsNotRead:
				CustomConsole.WriteLineError(BarsNotReadMessage.Create(viewModel.DataLocation, barsNotRead.Reason));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private static void DisplayPositions(IReadOnlyList<PositionRow> positions)
	{
		if (positions.Count == 0)
		{
			Console.WriteLine("The backtest opened no positions.");
			return;
		}

		DataGrid dataGrid = new("Positions");
		dataGrid.Columns.Add(new Column("Side"));
		dataGrid.Columns.Add(new Column("Open Time"));
		dataGrid.Columns.Add(new Column("Open Price", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Close Time"));
		dataGrid.Columns.Add(new Column("Close Price", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Profit", HorizontalAlignment.Right));

		foreach (PositionRow position in positions)
		{
			dataGrid.Rows.Add(
				FormatSide(position.Side),
				position.OpenTime.ToString(TimeFormat),
				position.OpenPrice.ToString(),
				position.CloseTime?.ToString(TimeFormat) ?? Missing,
				position.ClosePrice?.ToString() ?? Missing,
				position.Profit?.ToString() ?? Missing);
		}

		dataGrid.Display();
	}

	private static string FormatSide(Side side)
	{
		return side switch
		{
			Side.Long => "Long",
			Side.Short => "Short",
			_ => throw new UnreachableException()
		};
	}

	private static void DisplayStrategyNotFound(string strategyName, IReadOnlyList<string> knownStrategyNames)
	{
		string knownStrategies = knownStrategyNames.Count switch
		{
			0 => "No strategies are available.",
			1 => $"The only strategy is: {knownStrategyNames[0]}.",
			_ => $"The strategies are: {string.Join(", ", knownStrategyNames)}."
		};

		CustomConsole.WriteLineError($"There is no strategy named '{strategyName}'. {knownStrategies}");
	}
}