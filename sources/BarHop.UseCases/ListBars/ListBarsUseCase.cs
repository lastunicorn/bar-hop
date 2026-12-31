using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.ListBars;

/// <summary>
/// Lists the historical bars, the ones a backtest runs on, read with the <see cref="IBarStore"/> of their format, as
/// the data holds them or resampled to a timeframe, all of them or those of a time interval.
/// </summary>
public sealed class ListBarsUseCase(BarStoreCatalog barStoreCatalog)
{
	/// <summary>
	/// Lists the bars of the historical data at the location given in the input, read with the bar store of the format
	/// named in the input, on the clock of the time zone named in the input, if any, resampled to the timeframe given in
	/// the input, if any, a whole multiple of the timeframe of the data the input gives, which overrides the one the data
	/// names, or, without one, of the one the data names, if any, whose time is within the interval the input bounds,
	/// taken to be of the symbol named in the input, if any, whatever the instrument the data names, and quoted in the
	/// tick given in the input, if any, whatever the one the data reports, or, without one, in the one the data reports,
	/// if any, whose decimals the prices are written with. When resampled, the bars listed are the resampled ones
	/// starting within the interval, each one made of all its bars, even those after the end time.
	/// </summary>
	public ListBarsResult Execute(ListBarsInput input)
	{
		if (!FindSymbol(input, out Symbol? symbol, out ListBarsResult? result))
			return result;

		if (!FindStore(input, out IBarStore? barStore, out result))
			return result;

		if (!FindConventions(input, out DataConventions? conventions, out result))
			return result;

		switch (BarSteps.ReadBars(barStore, input.DataLocation, conventions, input.Timeframe, input.DataTimeframe,
			input.StartTime, input.EndTime))
		{
			case ReadBarsResult.SuccessResult success:
				List<BarRow> rows = success.Bars
					.Select(x => new BarRow(x.Time, x.Open, x.High, x.Low, x.Close, x.TickVolume, x.RealVolume, x.Spread))
					.ToList();

				InstrumentIdentification instrument = SymbolSteps.IdentifyInstrument(symbol, success.Instrument);
				int? priceDecimals = TickSizeSteps.GetPriceDecimals(success.TickSize);

				return ListBarsResult.Success(instrument.Instrument, instrument.IsKnownSymbol, instrument.OverriddenInstrument,
					success.OverriddenDataTimeframe, priceDecimals, success.OverriddenTickSize, rows);

			case ReadBarsResult.InvalidTimeframeResult:
				return ListBarsResult.InvalidTimeframe();

			case ReadBarsResult.InvalidDataTimeframeResult:
				return ListBarsResult.InvalidDataTimeframe();

			case ReadBarsResult.InvalidTimeIntervalResult:
				return ListBarsResult.InvalidTimeInterval();

			case ReadBarsResult.BarsNotReadResult barsNotRead:
				return ListBarsResult.BarsNotRead(barsNotRead.Reason);

			case ReadBarsResult.TimeframeNotMultipleOfDataResult timeframeNotMultipleOfData:
				return ListBarsResult.TimeframeNotMultipleOfData(timeframeNotMultipleOfData.DataTimeframe,
					timeframeNotMultipleOfData.OverriddenDataTimeframe, timeframeNotMultipleOfData.OverriddenTickSize);

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindSymbol(ListBarsInput input, out Symbol? symbol,
		[NotNullWhen(false)] out ListBarsResult? result)
	{
		switch (SymbolSteps.FindSymbol(input.SymbolName))
		{
			case FindSymbolResult.SuccessResult success:
				symbol = success.Symbol;
				result = null;
				return true;

			case FindSymbolResult.SymbolNotFoundResult symbolNotFound:
				symbol = null;
				result = ListBarsResult.SymbolNotFound(symbolNotFound.UnknownSymbolName, symbolNotFound.KnownSymbolNames);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private bool FindStore(ListBarsInput input, [NotNullWhen(true)] out IBarStore? barStore,
		[NotNullWhen(false)] out ListBarsResult? result)
	{
		switch (BarStoreSteps.FindStore(barStoreCatalog, input.DataFormat))
		{
			case FindStoreResult.SuccessResult success:
				barStore = success.BarStore;
				result = null;
				return true;

			case FindStoreResult.FormatNotFoundResult formatNotFound:
				barStore = null;
				result = ListBarsResult.FormatNotFound(formatNotFound.UnknownFormat, formatNotFound.KnownFormats);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindConventions(ListBarsInput input, [NotNullWhen(true)] out DataConventions? conventions,
		[NotNullWhen(false)] out ListBarsResult? result)
	{
		switch (ConventionsSteps.FindConventions(input.DataTimeZone, input.TickSize))
		{
			case FindConventionsResult.SuccessResult success:
				conventions = success.Conventions;
				result = null;
				return true;

			case FindConventionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				conventions = null;
				result = ListBarsResult.TimeZoneNotFound(timeZoneNotFound.TimeZone);
				return false;

			case FindConventionsResult.InvalidTickSizeResult:
				conventions = null;
				result = ListBarsResult.InvalidTickSize();
				return false;

			default:
				throw new UnreachableException();
		}
	}
}