namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// The outcome of <see cref="ListSessionBarsUseCase"/>: one of the records nested in it.
/// </summary>
public abstract record ListSessionBarsResult
{
	private ListSessionBarsResult()
	{
	}

	/// <summary>
	/// The session bars were listed.
	/// </summary>
	/// <param name="Instrument">
	/// The instrument the bars are of: the name of the symbol named in the input, or, without one, that of the known
	/// symbol of the instrument the data names, such as EURUSD, or, when no known symbol has it, the name the data gives
	/// it, or <c>null</c> if the data does not name it.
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
	/// <param name="PriceDecimals">
	/// The number of decimals the prices are written with, those of the tick they are quoted in: the tick size given in
	/// the input, or, without one, the one the data reports, or <c>null</c> when neither gives one.
	/// </param>
	/// <param name="OverriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when the
	/// input gives none, or the data reports none, or reports that one.
	/// </param>
	/// <param name="SessionNames">
	/// The names of the sessions selected, in the order of the known sessions, whether or not they have bars.
	/// </param>
	/// <param name="SessionBars">
	/// The sessions starting within the time interval asked for that have bars, in the order they start, then end.
	/// </param>
	public sealed record SuccessResult(string? Instrument, bool IsKnownSymbol, string? OverriddenInstrument,
		int? PriceDecimals, decimal? OverriddenTickSize, IReadOnlyList<string> SessionNames,
		IReadOnlyList<SessionBarRow> SessionBars) : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of session bars that were listed: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="instrument">
	/// The instrument the bars are of: the name of the symbol named in the input, or, without one, that of the known
	/// symbol of the instrument the data names, such as EURUSD, or, when no known symbol has it, the name the data gives
	/// it, or <c>null</c> if the data does not name it.
	/// </param>
	/// <param name="isKnownSymbol">
	/// Whether the instrument is a known symbol, rather than a name no known symbol has, or no instrument.
	/// </param>
	/// <param name="overriddenInstrument">
	/// The instrument the data names, which the symbol named in the input overrides, or <c>null</c> when it overrides none.
	/// </param>
	/// <param name="priceDecimals">
	/// The number of decimals the prices are written with, those of the tick they are quoted in, or <c>null</c> when it
	/// is not known.
	/// </param>
	/// <param name="overriddenTickSize">
	/// The size of the tick the data reports, which the tick size given in the input overrides, or <c>null</c> when it
	/// overrides none.
	/// </param>
	/// <param name="sessionNames">
	/// The names of the sessions selected, in the order of the known sessions, whether or not they have bars.
	/// </param>
	/// <param name="sessionBars">
	/// The sessions starting within the time interval asked for that have bars, in the order they start, then end.
	/// </param>
	public static ListSessionBarsResult Success(string? instrument, bool isKnownSymbol, string? overriddenInstrument,
		int? priceDecimals, decimal? overriddenTickSize, IReadOnlyList<string> sessionNames,
		IReadOnlyList<SessionBarRow> sessionBars)
	{
		return new SuccessResult(instrument, isKnownSymbol, overriddenInstrument, priceDecimals, overriddenTickSize,
			sessionNames, sessionBars);
	}

	/// <summary>
	/// Some of the names asked for are the names of no known session.
	/// </summary>
	/// <param name="UnknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="KnownSessionNames">The names of the known sessions.</param>
	public sealed record SessionNotFoundResult(IReadOnlyList<string> UnknownSessionNames, IReadOnlyList<string> KnownSessionNames)
		: ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of names that no known session has: a <see cref="SessionNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSessionNames">The names no known session has, in the order they were asked for.</param>
	/// <param name="knownSessionNames">The names of the known sessions.</param>
	public static ListSessionBarsResult SessionNotFound(IReadOnlyList<string> unknownSessionNames, IReadOnlyList<string> knownSessionNames)
	{
		return new SessionNotFoundResult(unknownSessionNames, knownSessionNames);
	}

	/// <summary>
	/// The name of the symbol asked for is the name of no known symbol.
	/// </summary>
	/// <param name="UnknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="KnownSymbolNames">The names of the known symbols.</param>
	public sealed record SymbolNotFoundResult(string UnknownSymbolName, IReadOnlyList<string> KnownSymbolNames)
		: ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of a symbol name that no known symbol has: a <see cref="SymbolNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownSymbolName">The name asked for, as it was given.</param>
	/// <param name="knownSymbolNames">The names of the known symbols.</param>
	public static ListSessionBarsResult SymbolNotFound(string unknownSymbolName, IReadOnlyList<string> knownSymbolNames)
	{
		return new SymbolNotFoundResult(unknownSymbolName, knownSymbolNames);
	}

	/// <summary>
	/// The format asked for is the format of no bar store.
	/// </summary>
	/// <param name="UnknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="KnownFormats">The names of the formats of the bar stores.</param>
	public sealed record FormatNotFoundResult(string UnknownFormat, IReadOnlyList<string> KnownFormats)
		: ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of a format that no bar store has: a <see cref="FormatNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static ListSessionBarsResult FormatNotFound(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		return new FormatNotFoundResult(unknownFormat, knownFormats);
	}

	/// <summary>
	/// The id of the time zone asked for, the clock of the data, is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static ListSessionBarsResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}

	/// <summary>
	/// The tick size asked for, the size of the tick the data is quoted in, is not positive.
	/// </summary>
	public sealed record InvalidTickSizeResult : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of a tick size that is not positive: an <see cref="InvalidTickSizeResult"/>.
	/// </summary>
	public static ListSessionBarsResult InvalidTickSize()
	{
		return new InvalidTickSizeResult();
	}

	/// <summary>
	/// The end time asked for is not after the start time, so that no time is within the interval they bound.
	/// </summary>
	public sealed record InvalidTimeIntervalResult : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of an end time that is not after the start time: an <see cref="InvalidTimeIntervalResult"/>.
	/// </summary>
	public static ListSessionBarsResult InvalidTimeInterval()
	{
		return new InvalidTimeIntervalResult();
	}

	/// <summary>
	/// The bars of the historical data could not be read.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record BarsNotReadResult(BarsNotReadReason Reason) : ListSessionBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be read: a <see cref="BarsNotReadResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static ListSessionBarsResult BarsNotRead(BarsNotReadReason reason)
	{
		return new BarsNotReadResult(reason);
	}
}