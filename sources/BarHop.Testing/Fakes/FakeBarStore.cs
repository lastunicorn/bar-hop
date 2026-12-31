using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// An in-memory <see cref="IBarStore"/>, which records what bars it was asked for, and keeps those it saves. The
/// contract tests of the port keep it honest.
/// </summary>
public sealed class FakeBarStore : IBarStore
{
	/// <summary>
	/// What <see cref="GetBars"/> returns for each location kept.
	/// </summary>
	private readonly Dictionary<string, BarsResult> resultsByLocation = [];

	/// <summary>
	/// What <see cref="SaveBars"/> returns for each location it refuses to save at.
	/// </summary>
	private readonly Dictionary<string, SaveBarsFailure> saveFailuresByLocation = [];

	/// <summary>
	/// The timeframe each location names, as a file named after the length of its bars does.
	/// </summary>
	private readonly Dictionary<string, TimeSpan> timeframesByLocation = [];

	/// <summary>
	/// The locations read and saved on the format's own clock only, through <see cref="RefuseClocks"/>.
	/// </summary>
	private readonly HashSet<string> ownClockLocations = [];

	/// <summary>
	/// The locations read and saved on a clock given only, through <see cref="RequireClock"/>.
	/// </summary>
	private readonly HashSet<string> clockRequiredLocations = [];

	/// <summary>
	/// The locations whose spreads are read and saved with a tick size only, through <see cref="RequireTickSize"/>.
	/// </summary>
	private readonly HashSet<string> tickSizeRequiredLocations = [];

	/// <summary>
	/// The locations, the intervals and the conventions the bars were asked for, in the order they were asked.
	/// </summary>
	public List<BarsRequest> Requests { get; } = [];

	/// <summary>
	/// Keeps historical data holding the bars, in the given order, at a location.
	/// </summary>
	/// <param name="location">The location of the data.</param>
	/// <param name="bars">The bars of the data.</param>
	/// <param name="instrument">The instrument the data is of, as it names it, or <c>null</c> for data naming none.</param>
	/// <param name="timeframe">
	/// The length of the bars, as the data names it, or <c>null</c> for data naming none. Nothing checks that the bars are
	/// that long, as a real store does not.
	/// </param>
	/// <param name="tickSize">
	/// The size of the tick the prices are quoted in, as the store knows it of the data, or <c>null</c> for data whose
	/// tick it does not know, which is then given the one of the conventions. Nothing checks that the prices are whole
	/// numbers of ticks, as a real store does not.
	/// </param>
	public void Store(string location, IEnumerable<BarDto> bars, string? instrument = null, TimeSpan? timeframe = null,
		decimal? tickSize = null)
	{
		resultsByLocation[location] = BarsResult.Success(instrument, timeframe, tickSize, bars.ToList());
	}

	/// <summary>
	/// Keeps data in a format the store does not read at a location.
	/// </summary>
	public void StoreUnknownFormat(string location)
	{
		resultsByLocation[location] = BarsResult.NotRead(BarsFailure.UnknownFormat);
	}

	/// <summary>
	/// Keeps the data of several instruments at a location, which is not read.
	/// </summary>
	public void StoreSeveralInstruments(string location)
	{
		resultsByLocation[location] = BarsResult.NotRead(BarsFailure.SeveralInstruments);
	}

	/// <summary>
	/// Keeps the data of several timeframes at a location, which is not read.
	/// </summary>
	public void StoreSeveralTimeframes(string location)
	{
		resultsByLocation[location] = BarsResult.NotRead(BarsFailure.SeveralTimeframes);
	}

	/// <summary>
	/// Keeps malformed data at a location: enumerating its bars gives those before the malformed part, then throws
	/// <see cref="InvalidDataException"/>.
	/// </summary>
	/// <param name="location">The location of the data.</param>
	/// <param name="barsBeforeTheError">The bars given before the exception is thrown.</param>
	public void StoreMalformed(string location, IEnumerable<BarDto> barsBeforeTheError)
	{
		IEnumerable<BarDto> bars = EnumerateMalformedData(location, barsBeforeTheError.ToList());
		resultsByLocation[location] = BarsResult.Success(null, null, bars);
	}

	private static IEnumerable<BarDto> EnumerateMalformedData(string location, IReadOnlyList<BarDto> barsBeforeTheError)
	{
		foreach (BarDto bar in barsBeforeTheError)
			yield return bar;

		throw new InvalidDataException($"The data at {location} is malformed.");
	}

	/// <summary>
	/// Makes saving bars at a location fail, as a real store fails at a location it does not save at, or that cannot
	/// hold the bars.
	/// </summary>
	/// <param name="location">The location.</param>
	/// <param name="reason">The failure <see cref="SaveBars"/> returns there.</param>
	public void RefuseSaving(string location, SaveBarsFailure reason)
	{
		saveFailuresByLocation[location] = reason;
	}

	/// <summary>
	/// Makes a location name a timeframe, as a file named after the length of its bars does, so that
	/// <see cref="SaveBars"/> refuses bars of another timeframe there, and gives back with it the bars saved there
	/// without one.
	/// </summary>
	/// <param name="location">The location.</param>
	/// <param name="timeframe">The length of the bars it names.</param>
	public void NameTimeframe(string location, TimeSpan timeframe)
	{
		timeframesByLocation[location] = timeframe;
	}

	/// <summary>
	/// Makes a location read and saved on the format's own clock only, as Dukascopy's exports are, so that
	/// <see cref="GetBars"/> and <see cref="SaveBars"/> refuse any clock there with <c>UnsupportedClock</c>.
	/// </summary>
	/// <param name="location">The location.</param>
	public void RefuseClocks(string location)
	{
		ownClockLocations.Add(location);
	}

	/// <summary>
	/// Makes a location read and saved on a clock given only, as MetaTrader's exports are, so that <see cref="GetBars"/>
	/// and <see cref="SaveBars"/> refuse it without one with <c>ClockRequired</c>.
	/// </summary>
	/// <param name="location">The location.</param>
	public void RequireClock(string location)
	{
		clockRequiredLocations.Add(location);
	}

	/// <summary>
	/// Makes a location count its spreads in points, as MetaTrader's exports do, so that <see cref="GetBars"/> refuses it
	/// without a tick size with <c>TickSizeRequired</c>, and <see cref="SaveBars"/> refuses bars with a spread there
	/// without one. The spreads are kept in the unit of the prices, so that the tick size changes nothing else.
	/// </summary>
	/// <param name="location">The location.</param>
	public void RequireTickSize(string location)
	{
		tickSizeRequiredLocations.Add(location);
	}

	/// <summary>
	/// Gives the bars kept at the location within the interval, recording what was asked, with the tick kept with them,
	/// or, without one, the one of the conventions. Their times are kept in UTC, so that the clock of the conventions
	/// changes nothing, but at a location refused through <see cref="RefuseClocks"/>, or through
	/// <see cref="RequireClock"/>, and so are their spreads, so that the tick size changes nothing else, but at a location
	/// refused through <see cref="RequireTickSize"/>.
	/// </summary>
	public BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions)
	{
		Requests.Add(new BarsRequest(location, interval, conventions));

		if (conventions.Clock is not null && ownClockLocations.Contains(location))
			return BarsResult.NotRead(BarsFailure.UnsupportedClock);

		if (conventions.Clock is null && clockRequiredLocations.Contains(location))
			return BarsResult.NotRead(BarsFailure.ClockRequired);

		if (!resultsByLocation.TryGetValue(location, out BarsResult? result))
			return BarsResult.NotRead(BarsFailure.NotFound);

		if (conventions.TickSize is null && tickSizeRequiredLocations.Contains(location))
			return BarsResult.NotRead(BarsFailure.TickSizeRequired);

		if (result is not BarsResult.SuccessResult success)
			return result;

		IEnumerable<BarDto> bars = success.Bars
			.Where(x => interval.Contains(x.Time));

		return BarsResult.Success(success.Instrument, success.Timeframe, success.TickSize ?? conventions.TickSize, bars);
	}

	/// <summary>
	/// Keeps the bars at the location, with their volumes and their spreads, so that <see cref="GetBars"/> gives them
	/// back, naming no instrument, and with their timeframe, the one given, or the one the location names, through
	/// <see cref="NameTimeframe"/>, whatever the conventions, and without a tick of their own. It refuses a clock at a
	/// location refused through <see cref="RefuseClocks"/>, no clock at one refused through <see cref="RequireClock"/>, a
	/// location refused through <see cref="RefuseSaving"/>, one naming another timeframe than the one given, one that
	/// holds data already, and bars with a spread without a tick size at one refused through
	/// <see cref="RequireTickSize"/>.
	/// </summary>
	public SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars,
		DataConventions conventions)
	{
		if (conventions.Clock is not null && ownClockLocations.Contains(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.UnsupportedClock);

		if (conventions.Clock is null && clockRequiredLocations.Contains(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.ClockRequired);

		if (saveFailuresByLocation.TryGetValue(location, out SaveBarsFailure failure))
			return SaveBarsResult.NotSaved(failure);

		TimeSpan? locationTimeframe = timeframesByLocation.TryGetValue(location, out TimeSpan namedTimeframe)
			? namedTimeframe
			: null;

		if (timeframe is not null && locationTimeframe is not null && timeframe != locationTimeframe)
			return SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch);

		if (resultsByLocation.ContainsKey(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		List<BarDto> savedBars = bars.ToList();

		if (conventions.TickSize is null && tickSizeRequiredLocations.Contains(location) && savedBars.Any(x => x.Spread is not null))
			return SaveBarsResult.NotSaved(SaveBarsFailure.TickSizeRequired);

		resultsByLocation[location] = BarsResult.Success(null, timeframe ?? locationTimeframe, savedBars);

		return SaveBarsResult.Success(savedBars.Count);
	}
}