using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// Displays the positions opened by the backtest as a table, one row per position,
/// or, on stderr, why the backtest could not be run.
/// </summary>
internal sealed class RunBacktestView : ViewBase<RunBacktestViewModel>
{
	private const string TimeFormat = "yyyy-MM-dd HH:mm";
	private const string Missing = "-";

	/// <summary>
	/// Displays the outcome of the backtest.
	/// </summary>
	public override void Display(RunBacktestViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case RunBacktestResult.SuccessResult success:
				DisplayPositions(success.Positions);
				break;

			case RunBacktestResult.StrategyNotFoundResult strategyNotFound:
				DisplayStrategyNotFound(viewModel.StrategyName, strategyNotFound.KnownStrategyNames);
				break;

			case RunBacktestResult.InvalidTimeIntervalResult:
				WriteError("The end time is not after the start time. The backtest runs on the bars starting from the "
					+ "start time, included, to the end time, excluded.");
				break;

			case RunBacktestResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, barsNotRead.Reason));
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

	private void DisplayStrategyNotFound(string strategyName, IReadOnlyList<string> knownStrategyNames)
	{
		string knownStrategies = knownStrategyNames.Count switch
		{
			0 => "No strategies are available.",
			1 => $"The only strategy is: {knownStrategyNames[0]}.",
			_ => $"The strategies are: {string.Join(", ", knownStrategyNames)}."
		};

		WriteError($"There is no strategy named '{strategyName}'. {knownStrategies}");
	}
}