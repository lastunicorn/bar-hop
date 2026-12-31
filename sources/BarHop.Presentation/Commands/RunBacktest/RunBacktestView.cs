using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// Displays the positions opened by the backtest as a table, one row per position, with how each one ended, and the
/// columns of the stop loss and of the take profit only when some position has one, then a line naming the positions
/// not opened, if any, or, on stderr, why the backtest could not be run. The title names the instrument of the data,
/// when it does, with a warning on stderr when it is no known symbol, and the prices, the levels and the profits are
/// written with the decimals of the tick of the data, or, with a warning on stderr, as the backtest gives them, when it
/// is not known. When the symbol given overrides another instrument the data names, a warning on stderr names both,
/// even when no positions were opened, and so does one when the timeframe or the tick size given of the data overrides
/// another the data names or reports, even when the backtest could not be run on it.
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
				DisplayPositions(success.Instrument, success.PriceDecimals, success.Positions);
				DisplaySkippedOpenings(success.SkippedOpenings);
				WarnOfUnknownSymbol(success.Instrument, success.IsKnownSymbol);
				WarnOfOverriddenInstrument(success.Instrument, success.OverriddenInstrument);
				WarnOfOverriddenDataTimeframe(success.OverriddenDataTimeframe, viewModel.DataTimeframe);
				WarnOfOverriddenTickSize(success.OverriddenTickSize, viewModel.TickSize);
				break;

			case RunBacktestResult.StrategyNotFoundResult strategyNotFound:
				WriteError(StrategyNotFoundMessage.Create(viewModel.StrategyName, strategyNotFound.KnownStrategyNames));
				break;

			case RunBacktestResult.SymbolNotFoundResult symbolNotFound:
				WriteError(SymbolNotFoundMessage.Create([symbolNotFound.UnknownSymbolName], symbolNotFound.KnownSymbolNames));
				break;

			case RunBacktestResult.FormatNotFoundResult formatNotFound:
				WriteError(FormatNotFoundMessage.Create(formatNotFound.UnknownFormat, formatNotFound.KnownFormats));
				break;

			case RunBacktestResult.TimeZoneNotFoundResult timeZoneNotFound:
				WriteError(TimeZoneNotFoundMessage.Create(timeZoneNotFound.TimeZone));
				break;

			case RunBacktestResult.InvalidTickSizeResult:
				WriteError(InvalidTickSizeMessage.Create(viewModel.TickSize));
				break;

			case RunBacktestResult.InvalidTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.Timeframe));
				break;

			case RunBacktestResult.InvalidDataTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.DataTimeframe));
				break;

			case RunBacktestResult.InvalidTimeIntervalResult:
				WriteError(InvalidTimeIntervalMessage.Create("The backtest runs on the bars"));
				break;

			case RunBacktestResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, viewModel.DataFormat, viewModel.DataTimeZone,
					barsNotRead.Reason));
				break;

			case RunBacktestResult.TimeframeNotMultipleOfDataResult notMultiple:
				WarnOfOverriddenDataTimeframe(notMultiple.OverriddenDataTimeframe, viewModel.DataTimeframe);
				WarnOfOverriddenTickSize(notMultiple.OverriddenTickSize, viewModel.TickSize);
				WriteError(TimeframeNotMultipleOfDataMessage.Create(viewModel.Timeframe, notMultiple.DataTimeframe));
				break;

			default:
				throw new UnreachableException();
		}
	}

	private void DisplayPositions(string? instrument, int? priceDecimals, IReadOnlyList<PositionRow> positions)
	{
		if (positions.Count == 0)
		{
			Console.WriteLine(NoPositionsMessage.Create());
			return;
		}

		PriceFormat priceFormat = new(priceDecimals);
		bool hasStopLosses = positions.Any(x => x.StopLoss is not null);
		bool hasTakeProfits = positions.Any(x => x.TakeProfit is not null);

		DataGrid dataGrid = new(new PositionsTitle(instrument));
		dataGrid.Columns.Add(new Column("Side"));
		dataGrid.Columns.Add(new Column("Open Time"));
		dataGrid.Columns.Add(new Column("Open Price", HorizontalAlignment.Right));

		if (hasStopLosses)
			dataGrid.Columns.Add(new Column("Stop Loss", HorizontalAlignment.Right));

		if (hasTakeProfits)
			dataGrid.Columns.Add(new Column("Take Profit", HorizontalAlignment.Right));

		dataGrid.Columns.Add(new Column("Close Time"));
		dataGrid.Columns.Add(new Column("Close Price", HorizontalAlignment.Right));
		dataGrid.Columns.Add(new Column("Outcome"));
		dataGrid.Columns.Add(new Column("Profit", HorizontalAlignment.Right));

		foreach (PositionRow position in positions)
		{
			List<string> cells =
			[
				FormatSide(position.Side),
				position.OpenTime.ToString(TimeFormat),
				priceFormat.Format(position.OpenPrice)
			];

			if (hasStopLosses)
				cells.Add(FormatPrice(priceFormat, position.StopLoss));

			if (hasTakeProfits)
				cells.Add(FormatPrice(priceFormat, position.TakeProfit));

			cells.Add(position.CloseTime?.ToString(TimeFormat) ?? Missing);
			cells.Add(FormatPrice(priceFormat, position.ClosePrice));
			cells.Add(FormatOutcome(position.Outcome));
			cells.Add(FormatPrice(priceFormat, position.Profit));

			dataGrid.Rows.Add(cells.ToArray());
		}

		dataGrid.Display();
		WarnOfUnknownTickSize(priceDecimals);
	}

	private static string FormatSide(PositionSide side)
	{
		return side switch
		{
			PositionSide.Long => "Long",
			PositionSide.Short => "Short",
			_ => throw new UnreachableException()
		};
	}

	private static string FormatPrice(PriceFormat priceFormat, decimal? price)
	{
		return price is null
			? Missing
			: priceFormat.Format(price.Value);
	}

	private static string FormatOutcome(PositionRowOutcome? outcome)
	{
		return outcome switch
		{
			null => Missing,
			PositionRowOutcome.StopLossHit => "Stop loss hit",
			PositionRowOutcome.TakeProfitHit => "Take profit hit",
			PositionRowOutcome.ClosedByStrategy => "Closed by strategy",
			PositionRowOutcome.TimeLimitReached => "Time limit reached",
			PositionRowOutcome.EndOfData => "End of data",
			PositionRowOutcome.Ambiguous => "Ambiguous",
			_ => throw new UnreachableException()
		};
	}

	private void WarnOfUnknownTickSize(int? priceDecimals)
	{
		if (priceDecimals is null)
			WriteWarning(UnknownTickSizeMessage.Create());
	}

	private static void DisplaySkippedOpenings(IReadOnlyList<SkippedOpeningRow> skippedOpenings)
	{
		if (skippedOpenings.Count > 0)
			Console.WriteLine(SkippedOpeningsMessage.Create(skippedOpenings));
	}

	private void WarnOfUnknownSymbol(string? instrument, bool isKnownSymbol)
	{
		if (instrument is not null && !isKnownSymbol)
			WriteWarning(UnknownSymbolMessage.Create(instrument));
	}

	private void WarnOfOverriddenInstrument(string? instrument, string? overriddenInstrument)
	{
		if (instrument is not null && overriddenInstrument is not null)
			WriteWarning(OverriddenInstrumentMessage.Create(overriddenInstrument, instrument));
	}

	private void WarnOfOverriddenDataTimeframe(TimeSpan? overriddenDataTimeframe, string? dataTimeframe)
	{
		if (overriddenDataTimeframe is not null && dataTimeframe is not null)
			WriteWarning(OverriddenDataTimeframeMessage.Create(overriddenDataTimeframe.Value, dataTimeframe));
	}

	private void WarnOfOverriddenTickSize(decimal? overriddenTickSize, decimal? tickSize)
	{
		if (overriddenTickSize is not null && tickSize is not null)
			WriteWarning(OverriddenTickSizeMessage.Create(overriddenTickSize.Value, tickSize.Value));
	}
}