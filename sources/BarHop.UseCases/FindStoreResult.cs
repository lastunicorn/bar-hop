using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="BarStoreSteps.FindStore"/> returns: one of the records nested in it, which each use case turns into
/// its own outcome.
/// </summary>
internal abstract record FindStoreResult
{
	private FindStoreResult()
	{
	}

	/// <summary>
	/// The bar store of the format was found.
	/// </summary>
	/// <param name="BarStore">The bar store of the format asked for.</param>
	public sealed record SuccessResult(IBarStore BarStore) : FindStoreResult;

	/// <summary>
	/// Creates the outcome of a bar store that was found: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="barStore">The bar store of the format asked for.</param>
	public static FindStoreResult Success(IBarStore barStore)
	{
		return new SuccessResult(barStore);
	}

	/// <summary>
	/// The format asked for is the format of no bar store.
	/// </summary>
	/// <param name="UnknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="KnownFormats">The names of the formats of the bar stores.</param>
	public sealed record FormatNotFoundResult(string UnknownFormat, IReadOnlyList<string> KnownFormats)
		: FindStoreResult;

	/// <summary>
	/// Creates the outcome of a format that no bar store has: a <see cref="FormatNotFoundResult"/>.
	/// </summary>
	/// <param name="unknownFormat">The name of the format asked for, as it was given.</param>
	/// <param name="knownFormats">The names of the formats of the bar stores.</param>
	public static FindStoreResult FormatNotFound(string unknownFormat, IReadOnlyList<string> knownFormats)
	{
		return new FormatNotFoundResult(unknownFormat, knownFormats);
	}
}