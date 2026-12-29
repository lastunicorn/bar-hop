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
	/// The locations and the intervals the bars were asked for, in the order they were asked.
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
	public void Store(string location, IEnumerable<BarDto> bars, string? instrument = null, TimeSpan? timeframe = null)
	{
		resultsByLocation[location] = BarsResult.Success(instrument, timeframe, bars.ToList());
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

	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval)
	{
		Requests.Add(new BarsRequest(location, interval));

		if (!resultsByLocation.TryGetValue(location, out BarsResult? result))
			return BarsResult.NotRead(BarsFailure.NotFound);

		if (result is not BarsResult.SuccessResult success)
			return result;

		IEnumerable<BarDto> bars = success.Bars
			.Where(x => interval.Contains(x.Time));

		return BarsResult.Success(success.Instrument, success.Timeframe, bars);
	}

	/// <summary>
	/// Keeps the bars at the location, with their volumes and their spreads, so that <see cref="GetBars"/> gives them
	/// back, naming no instrument and no timeframe, unless the location was refused, through <see cref="RefuseSaving"/>,
	/// or holds data already.
	/// </summary>
	public SaveBarsResult SaveBars(string location, IEnumerable<BarDto> bars)
	{
		if (saveFailuresByLocation.TryGetValue(location, out SaveBarsFailure failure))
			return SaveBarsResult.NotSaved(failure);

		if (resultsByLocation.ContainsKey(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		List<BarDto> savedBars = bars.ToList();
		resultsByLocation[location] = BarsResult.Success(null, null, savedBars);

		return SaveBarsResult.Success(savedBars.Count);
	}
}