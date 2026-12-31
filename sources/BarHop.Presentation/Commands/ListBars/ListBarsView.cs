using System.Diagnostics;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Controls;
using DustInTheWind.ConsoleTools.Controls.Tables;
using DustInTheWind.BarHop.UseCases.ListBars;

namespace DustInTheWind.BarHop.Presentation.Commands.ListBars;

/// <summary>
/// Displays the historical data bars as a table, one row per bar, or, on stderr, why they could not be listed. The
/// columns of the volumes and of the spread are displayed only when some bar has a value for them. The title names the
/// instrument of the data, when it does, with a warning on stderr when it is no known symbol, and the prices are written
/// with the decimals of the tick of the data, or, with a warning on stderr, as the data writes them, when it is not
/// known. When the symbol given overrides another instrument the data names, a warning on stderr names both, even when
/// there are no bars, and so does one when the timeframe or the tick size given of the data overrides another the data
/// names or reports, even when the bars could not be listed.
/// </summary>
internal sealed class ListBarsView : ViewBase<ListBarsViewModel>
{
	private const string TimeFormat = "yyyy-MM-dd HH:mm";

	/// <summary>
	/// Displays the outcome of the listing.
	/// </summary>
	public override void Display(ListBarsViewModel viewModel)
	{
		switch (viewModel.Result)
		{
			case ListBarsResult.SuccessResult success:
				DisplayBars(success.Instrument, success.PriceDecimals, success.Bars);
				WarnOfUnknownSymbol(success.Instrument, success.IsKnownSymbol);
				WarnOfOverriddenInstrument(success.Instrument, success.OverriddenInstrument);
				WarnOfOverriddenDataTimeframe(success.OverriddenDataTimeframe, viewModel.DataTimeframe);
				WarnOfOverriddenTickSize(success.OverriddenTickSize, viewModel.TickSize);
				break;

			case ListBarsResult.SymbolNotFoundResult symbolNotFound:
				WriteError(SymbolNotFoundMessage.Create([symbolNotFound.UnknownSymbolName], symbolNotFound.KnownSymbolNames));
				break;

			case ListBarsResult.FormatNotFoundResult formatNotFound:
				WriteError(FormatNotFoundMessage.Create(formatNotFound.UnknownFormat, formatNotFound.KnownFormats));
				break;

			case ListBarsResult.TimeZoneNotFoundResult timeZoneNotFound:
				WriteError(TimeZoneNotFoundMessage.Create(timeZoneNotFound.TimeZone));
				break;

			case ListBarsResult.InvalidTickSizeResult:
				WriteError(InvalidTickSizeMessage.Create(viewModel.TickSize));
				break;

			case ListBarsResult.InvalidTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.Timeframe));
				break;

			case ListBarsResult.InvalidDataTimeframeResult:
				WriteError(InvalidTimeframeMessage.Create(viewModel.DataTimeframe));
				break;

			case ListBarsResult.InvalidTimeIntervalResult:
				WriteError(InvalidTimeIntervalMessage.Create("The bars displayed are those"));
				break;

			case ListBarsResult.BarsNotReadResult barsNotRead:
				WriteError(BarsNotReadMessage.Create(viewModel.DataLocation, viewModel.DataFormat, viewModel.DataTimeZone,
					barsNotRead.Reason));
				break;

			case ListBarsResult.TimeframeNotMultipleOfDataResult notMultiple:
				WarnOfOverriddenDataTimeframe(notMultiple.OverriddenDataTimeframe, viewModel.DataTimeframe);
				WarnOfOverriddenTickSize(notMultiple.OverriddenTickSize, viewModel.TickSize);
				WriteError(TimeframeNotMultipleOfDataMessage.Create(viewModel.Timeframe, notMultiple.DataTimeframe));
				break;


			default:
				throw new UnreachableException();
		}
	}

	private void DisplayBars(string? instrument, int? priceDecimals, IReadOnlyList<BarRow> bars)
	{
		if (bars.Count == 0)
		{
			Console.WriteLine(NoBarsMessage.Create());
			return;
		}

		PriceFormat priceFormat = new(priceDecimals);
		bool hasTickVolumes = bars.Any(x => x.TickVolume is not null);
		bool hasRealVolumes = bars.Any(x => x.RealVolume is not null);
		bool hasSpreads = bars.Any(x => x.Spread is not null);

		DataGrid dataGrid = new(new BarsTitle(instrument));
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
				priceFormat.Format(bar.Open),
				priceFormat.Format(bar.High),
				priceFormat.Format(bar.Low),
				priceFormat.Format(bar.Close)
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
		WarnOfUnknownTickSize(priceDecimals);
	}

	private void WarnOfUnknownTickSize(int? priceDecimals)
	{
		if (priceDecimals is null)
			WriteWarning(UnknownTickSizeMessage.Create());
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