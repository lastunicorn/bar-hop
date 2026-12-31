namespace DustInTheWind.BarHop.UseCases.RunBacktest;

/// <summary>
/// The outcome of <see cref="RunBacktestUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record RunBacktestResult
{
	private RunBacktestResult()
	{
	}

	/// <summary>
	/// The strategy was backtested.
	/// </summary>
	/// <param name="Instrument">
	/// The instrument of the bars the positions are on: the name of the symbol named in the input, or, without one, that of
	/// the known symbol of the instrument the data names, such as EURUSD, or, when no known symbol has it, the name the
	/// data gives it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="IsKnownSymbol">
	/// Whether the instrument is a known symbol, the one named in the input or the one of the instrument the data names,
	/// rather than a name no known symbol has, or no instrument.
	/// </param>
	/// <param name="OverriddenInstrument">
	/// The instrument the data names, which the symbol named in the input overrides: the name of its known symbol, or,
	/// when no known symbol has it, the name the data gives it, or <c>null</c> when the input names no symbol, or the data
	/// names no instrument, or names that symbol.
	/// </param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when the input gives none, or the data names none, or names that one.
	/// </param>
	/// <param name="PriceDecimals">
	/// The number of decimals the prices and the profits are written with, those of the tick they are quoted in: the tick size given in
	/// the input, or, without one, the one the data reports, or <c>null</c> when neither gives one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	/// <param name="Positions">The positions opened, in the order they were opened.</param>
	/// <param name="SkippedOpenings">
	/// The positions the strategy asked for that were not opened, since the open of the bar they were to be filled at
	/// was not strictly between their stop loss and their take profit, in the order they were to be opened.
	/// </param>
	public sealed record SuccessResult(string? Instrument, bool IsKnownSymbol, string? OverriddenInstrument,
		TimeSpan? OverriddenDataTimeframe, int? PriceDecimals, decimal? OverriddenTickSize,
		IReadOnlyList<PositionRow> Positions, IReadOnlyList<SkippedOpeningRow> SkippedOpenings) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a strategy that was backtested: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">
	/// The instrument of the bars the positions are on: the name of the symbol named in the input, or, without one, that of
	/// the known symbol of the instrument the data names, such as EURUSD, or, when no known symbol has it, the name the
	/// data gives it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="isKnownSymbol">
	/// Whether the instrument is a known symbol, rather than a name no known symbol has, or no instrument.
	/// </param>
	/// <param name="overriddenInstrument">
	/// The instrument the data names, which the symbol named in the input overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when it overrides none.
	/// </param>
	/// <param name="priceDecimals">
	/// The number of decimals the prices and the profits are written with, those of the tick they are quoted in, or <c>null</c> when it
	/// is not known.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	/// <param name="positions">The positions opened, in the order they were opened.</param>
	/// <param name="skippedOpenings">
	/// The positions the strategy asked for that were not opened, in the order they were to be opened.
	/// </param>
	public static RunBacktestResult Success(string? instrument, bool isKnownSymbol, string? overriddenInstrument,
		TimeSpan? overriddenDataTimeframe, int? priceDecimals, decimal? overriddenTickSize,
		IReadOnlyList<PositionRow> positions, IReadOnlyList<SkippedOpeningRow> skippedOpenings)
	{
		return new SuccessResult(instrument, isKnownSymbol, overriddenInstrument, overriddenDataTimeframe, priceDecimals,
			overriddenTickSize, positions, skippedOpenings);
	}

	/// <summary>
	/// No strategy has the name asked for.
	/// </summary>
	/// <param name="KnownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public sealed record StrategyNotFoundResult(IReadOnlyList<string> KnownStrategyNames) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a name that no strategy has: a <see cref="StrategyNotFoundResult"/>.
	/// </summary>
	/// <param name="knownStrategyNames">The names of the strategies there are, in alphabetical order.</param>
	public static RunBacktestResult StrategyNotFound(IReadOnlyList<string> knownStrategyNames)
	{
		return new StrategyNotFoundResult(knownStrategyNames);
	}

	/// <summary>
	/// The name of the symbol asked for is the name of no known symbol.
	/// </summary>
	/// <param name="UnknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="KnownSymbolNames">The names of the known symbols.</param>
	public sealed record SymbolNotFoundResult(string UnknownSymbolName, IReadOnlyList<string> KnownSymbolNames)
		: RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a symbol name that no known symbol has: a <see cref="SymbolNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="knownSymbolNames">The names of the known symbols.</param>
	public static RunBacktestResult SymbolNotFound(string unknownSymbolName, IReadOnlyList<string> knownSymbolNames)
	{
		return new SymbolNotFoundResult(unknownSymbolName, knownSymbolNames);
	}

	/// <summary>
	/// The format asked for is the format of no bar store.
	/// </summary>
	/// <param name="UnknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="KnownFormats">The names of the formats of the bar stores.</param>
	public sealed record FormatNotFoundResult(string UnknownFormat, IReadOnlyList<string> KnownFormats)
		: RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a format that no bar store has: a <see cref="FormatNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static RunBacktestResult FormatNotFound(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		return new FormatNotFoundResult(unknownFormat, knownFormats);
	}

	/// <summary>
	/// The id of the time zone asked for, the clock of the data, is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static RunBacktestResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}

	/// <summary>
	/// The tick size asked for, the size of the tick the data is quoted in, is not positive.
	/// </summary>
	public sealed record InvalidTickSizeResult : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a tick size that is not positive: an <see cref="InvalidTickSizeResult"/>.
	/// </summary>
	public static RunBacktestResult InvalidTickSize()
	{
		return new InvalidTickSizeResult();
	}

	/// <summary>
	/// The timeframe asked for is not one: not a whole number of minutes, hours or days followed by its unit, or not a
	/// duration that divides a day.
	/// </summary>
	public sealed record InvalidTimeframeResult : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not one: an <see cref="InvalidTimeframeResult"/>.
	/// </summary>
	public static RunBacktestResult InvalidTimeframe()
	{
		return new InvalidTimeframeResult();
	}

	/// <summary>
	/// The timeframe asked for of the data, the length of its bars, is not one: not a whole number of minutes, hours or
	/// days followed by its unit, or not a duration that divides a day.
	/// </summary>
	public sealed record InvalidDataTimeframeResult : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a timeframe of the data that is not one: an <see cref="InvalidDataTimeframeResult"/>.
	/// </summary>
	public static RunBacktestResult InvalidDataTimeframe()
	{
		return new InvalidDataTimeframeResult();
	}

	/// <summary>
	/// The end time asked for is not after the start time, so that no time is within the interval they bound.
	/// </summary>
	public sealed record InvalidTimeIntervalResult : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of an end time that is not after the start time: an <see cref="InvalidTimeIntervalResult"/>.
	/// </summary>
	public static RunBacktestResult InvalidTimeInterval()
	{
		return new InvalidTimeIntervalResult();
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsNotReadReason Reason) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static RunBacktestResult BarsNotRead(BarsNotReadReason reason)
	{
		return new BarsNotReadResult(reason);
	}

	/// <summary>
	/// The timeframe asked for is not a whole multiple of the timeframe of the data, the length of its bars, so that
	/// they cannot be resampled to it, as five-minute bars cannot be resampled to one minute.
	/// </summary>
	/// <param name="DataTimeframe">
	/// The length of the bars, as the input gives it, or, without one, as the data names it.
	/// </param>
	/// <param name="OverriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when the input gives none, or the data names none, or names that one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	public sealed record TimeframeNotMultipleOfDataResult(TimeSpan DataTimeframe, TimeSpan? OverriddenDataTimeframe,
		decimal? OverriddenTickSize) : RunBacktestResult;

	/// <summary>
	/// Creates the outcome of a timeframe that is not a whole multiple of the data's: a
	/// <see cref="TimeframeNotMultipleOfDataResult"/>.
	/// </summary>
	/// <param name="dataTimeframe">
	/// The length of the bars, as the input gives it, or, without one, as the data names it.
	/// </param>
	/// <param name="overriddenDataTimeframe">
	/// The length of the bars as the data names it, which the timeframe of the data given in the input overrides, or
	/// <c>null</c> when it overrides none.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	public static RunBacktestResult TimeframeNotMultipleOfData(TimeSpan dataTimeframe, TimeSpan? overriddenDataTimeframe,
		decimal? overriddenTickSize)
	{
		return new TimeframeNotMultipleOfDataResult(dataTimeframe, overriddenDataTimeframe, overriddenTickSize);
	}
}