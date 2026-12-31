using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Domain;
using DustInTheWind.BarHop.Domain.Strategies;
using DustInTheWind.BarHop.Domain.Symbols;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// Runs a backtest on historical data: the strategy asked for, created by its name, on the bars read with the <see
/// cref="IBarStore"/> of their format, as the data holds them or resampled to a timeframe, all of them or those of a
/// time interval.
/// </summary>
public sealed class RunBacktestUseCase(PluginFactory<IStrategy> strategyFactory, BarStoreCatalog barStoreCatalog)
{
	/// <summary>
	/// Runs the backtest of the strategy named in the input, on the bars of the historical data at the location given
	/// in the input, read with the bar store of the format named in the input, on the clock of the time zone named in
	/// the input, if any, resampled to the timeframe given in the input, if any, a whole multiple of the timeframe of the
	/// data the input gives, which overrides the one the data names, or, without one, of the one the data names, if
	/// any, whose time is within the interval the input bounds, taken to be of the symbol named in the input, if any,
	/// whatever the instrument the data names, and quoted in the tick given in the input, if any, whatever the one the
	/// data reports, or, without one, in the one the data reports, if any, whose decimals the prices are written with.
	/// When resampled, the bars run on are the resampled ones starting within the interval, each one made of all its
	/// bars, even those after the end time. The positions still open after the last of them are closed at its close. A
	/// bar reaching both the stop loss and the take profit of a position settles it as the input asks.
	/// </summary>
	/// <exception cref="ArgumentException">The ambiguity handling of the input is not a defined value.</exception>
	public RunBacktestResult Execute(RunBacktestInput input)
	{
		AmbiguityPolicy ambiguityPolicy = ToAmbiguityPolicy(input.Ambiguity);

		if (!CreateStrategy(input, out IStrategy? strategy, out RunBacktestResult? result))
			return result;

		if (!FindSymbol(input, out Symbol? symbol, out result))
			return result;

		if (!FindStore(input, out IBarStore? barStore, out result))
			return result;

		if (!FindConventions(input, out DataConventions? conventions, out result))
			return result;

		if (!ReadBars(input, barStore, conventions, out ReadBarsResult.SuccessResult? data, out result))
			return result;

		Backtest backtest = RunBacktest(strategy, ambiguityPolicy, data.Bars);
		List<PositionRow> positions = backtest.Positions
			.Select(ToPositionRow)
			.ToList();
		List<SkippedOpeningRow> skippedOpenings = backtest.SkippedOpenings
			.Select(ToSkippedOpeningRow)
			.ToList();
		InstrumentIdentification instrument = SymbolSteps.IdentifyInstrument(symbol, data.Instrument);
		int? priceDecimals = TickSizeSteps.GetPriceDecimals(data.TickSize);

		return RunBacktestResult.Success(instrument.Instrument, instrument.IsKnownSymbol, instrument.OverriddenInstrument,
			data.OverriddenDataTimeframe, priceDecimals, data.OverriddenTickSize, positions, skippedOpenings);
	}

	private static AmbiguityPolicy ToAmbiguityPolicy(AmbiguityHandling ambiguity)
	{
		return ambiguity switch
		{
			AmbiguityHandling.Exclude => AmbiguityPolicy.Exclude,
			AmbiguityHandling.AssumeStopLoss => AmbiguityPolicy.AssumeStopLoss,
			AmbiguityHandling.AssumeTakeProfit => AmbiguityPolicy.AssumeTakeProfit,
			_ => throw new ArgumentException($"Unknown ambiguity handling: {ambiguity}.", nameof(ambiguity))
		};
	}

	private bool CreateStrategy(RunBacktestInput input, [NotNullWhen(true)] out IStrategy? strategy,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		strategy = strategyFactory.Create(input.StrategyName);
		if (strategy is null)
		{
			result = RunBacktestResult.StrategyNotFound(strategyFactory.Names);
			return false;
		}

		result = null;
		return true;
	}

	private static bool FindSymbol(RunBacktestInput input, out Symbol? symbol,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		switch (SymbolSteps.FindSymbol(input.SymbolName))
		{
			case FindSymbolResult.SuccessResult success:
				symbol = success.Symbol;
				result = null;
				return true;

			case FindSymbolResult.SymbolNotFoundResult symbolNotFound:
				symbol = null;
				result = RunBacktestResult.SymbolNotFound(symbolNotFound.UnknownSymbolName, symbolNotFound.KnownSymbolNames);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private bool FindStore(RunBacktestInput input, [NotNullWhen(true)] out IBarStore? barStore,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		switch (BarStoreSteps.FindStore(barStoreCatalog, input.DataFormat))
		{
			case FindStoreResult.SuccessResult success:
				barStore = success.BarStore;
				result = null;
				return true;

			case FindStoreResult.FormatNotFoundResult formatNotFound:
				barStore = null;
				result = RunBacktestResult.FormatNotFound(formatNotFound.UnknownFormat, formatNotFound.KnownFormats);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static bool FindConventions(RunBacktestInput input, [NotNullWhen(true)] out DataConventions? conventions,
		[NotNullWhen(false)] out RunBacktestResult? result)
	{
		switch (ConventionsSteps.FindConventions(input.DataTimeZone, input.TickSize))
		{
			case FindConventionsResult.SuccessResult success:
				conventions = success.Conventions;
				result = null;
				return true;

			case FindConventionsResult.TimeZoneNotFoundResult timeZoneNotFound:
				conventions = null;
				result = RunBacktestResult.TimeZoneNotFound(timeZoneNotFound.TimeZone);
				return false;

			case FindConventionsResult.InvalidTickSizeResult:
				conventions = null;
				result = RunBacktestResult.InvalidTickSize();
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static bool ReadBars(RunBacktestInput input, IBarStore barStore, DataConventions conventions,
		[NotNullWhen(true)] out ReadBarsResult.SuccessResult? data, [NotNullWhen(false)] out RunBacktestResult? result)
	{
		switch (BarSteps.ReadBars(barStore, input.DataLocation, conventions, input.Timeframe, input.DataTimeframe,
			input.StartTime, input.EndTime))
		{
			case ReadBarsResult.SuccessResult success:
				data = success;
				result = null;
				return true;

			case ReadBarsResult.InvalidTimeframeResult:
				data = null;
				result = RunBacktestResult.InvalidTimeframe();
				return false;

			case ReadBarsResult.InvalidDataTimeframeResult:
				data = null;
				result = RunBacktestResult.InvalidDataTimeframe();
				return false;

			case ReadBarsResult.InvalidTimeIntervalResult:
				data = null;
				result = RunBacktestResult.InvalidTimeInterval();
				return false;

			case ReadBarsResult.BarsNotReadResult barsNotRead:
				data = null;
				result = RunBacktestResult.BarsNotRead(barsNotRead.Reason);
				return false;

			case ReadBarsResult.TimeframeNotMultipleOfDataResult timeframeNotMultipleOfData:
				data = null;
				result = RunBacktestResult.TimeframeNotMultipleOfData(timeframeNotMultipleOfData.DataTimeframe,
					timeframeNotMultipleOfData.OverriddenDataTimeframe, timeframeNotMultipleOfData.OverriddenTickSize);
				return false;

			default:
				throw new UnreachableException();
		}
	}

	private static Backtest RunBacktest(IStrategy strategy, AmbiguityPolicy ambiguityPolicy, IEnumerable<Bar> bars)
	{
		Backtest backtest = new(strategy, ambiguityPolicy);
		backtest.Process(bars);
		backtest.CloseAllPositions();

		return backtest;
	}

	private static PositionRow ToPositionRow(Position position)
	{
		PositionRowOutcome? outcome = position.Outcome is PositionOutcome positionOutcome
			? ToPositionRowOutcome(positionOutcome)
			: null;

		return new PositionRow(ToPositionSide(position.Side), position.OpenTime, position.OpenPrice, position.StopLoss,
			position.TakeProfit, position.CloseTime, position.ClosePrice, outcome, position.Profit);
	}

	private static PositionSide ToPositionSide(Side side)
	{
		return side switch
		{
			Side.Long => PositionSide.Long,
			Side.Short => PositionSide.Short,
			_ => throw new UnreachableException()
		};
	}

	private static PositionRowOutcome ToPositionRowOutcome(PositionOutcome outcome)
	{
		return outcome switch
		{
			PositionOutcome.StopLossHit => PositionRowOutcome.StopLossHit,
			PositionOutcome.TakeProfitHit => PositionRowOutcome.TakeProfitHit,
			PositionOutcome.ClosedByStrategy => PositionRowOutcome.ClosedByStrategy,
			PositionOutcome.TimeLimitReached => PositionRowOutcome.TimeLimitReached,
			PositionOutcome.EndOfData => PositionRowOutcome.EndOfData,
			PositionOutcome.Ambiguous => PositionRowOutcome.Ambiguous,
			_ => throw new UnreachableException()
		};
	}

	private static SkippedOpeningRow ToSkippedOpeningRow(SkippedOpening skippedOpening)
	{
		PositionOpening opening = skippedOpening.Opening;

		return new SkippedOpeningRow(ToPositionSide(opening.Side), skippedOpening.Time, skippedOpening.Price,
			opening.StopLoss, opening.TakeProfit);
	}
}