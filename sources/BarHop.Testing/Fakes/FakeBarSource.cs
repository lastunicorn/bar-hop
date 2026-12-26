using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// An in-memory <see cref="IBarSource"/>, which records what bars it was asked for, and keeps those it saves. The
/// contract tests of the port keep it honest.
/// </summary>
public sealed class FakeBarSource : IBarSource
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
	public void Store(string location, IEnumerable<BarDto> bars)
	{
		resultsByLocation[location] = BarsResult.Success(bars.ToList());
	}

	/// <summary>
	/// Keeps data in a format the source does not read at a location.
	/// </summary>
	public void StoreUnknownFormat(string location)
	{
		resultsByLocation[location] = BarsResult.NotRead(BarsFailure.UnknownFormat);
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
		resultsByLocation[location] = BarsResult.Success(bars);
	}

	private static IEnumerable<BarDto> EnumerateMalformedData(string location, IReadOnlyList<BarDto> barsBeforeTheError)
	{
		foreach (BarDto bar in barsBeforeTheError)
			yield return bar;

		throw new InvalidDataException($"The data at {location} is malformed.");
	}

	/// <summary>
	/// Makes saving bars at a location fail, as a real source fails at a location it does not save at, or that cannot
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

		return BarsResult.Success(bars);
	}

	/// <summary>
	/// Keeps the bars at the location, with their volumes and their spreads, so that <see cref="GetBars"/> gives them
	/// back, unless the location was refused, through <see cref="RefuseSaving"/>, or holds data already.
	/// </summary>
	public SaveBarsResult SaveBars(string location, IEnumerable<BarDto> bars)
	{
		if (saveFailuresByLocation.TryGetValue(location, out SaveBarsFailure failure))
			return SaveBarsResult.NotSaved(failure);

		if (resultsByLocation.ContainsKey(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		List<BarDto> savedBars = bars.ToList();
		resultsByLocation[location] = BarsResult.Success(savedBars);

		return SaveBarsResult.Success(savedBars.Count);
	}
}