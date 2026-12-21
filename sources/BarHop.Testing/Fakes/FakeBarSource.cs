using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// An in-memory <see cref="IBarSource"/>, which records what it was asked for. The contract tests of the port keep it
/// honest.
/// </summary>
public sealed class FakeBarSource : IBarSource
{
	/// <summary>
	/// What <see cref="GetBars"/> returns for each location kept.
	/// </summary>
	private readonly Dictionary<string, BarsResult> resultsByLocation = [];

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
}