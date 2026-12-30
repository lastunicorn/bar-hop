using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="ConventionsSteps.FindConventions"/> returns: one of the records nested in it, which each use case
/// turns into its own outcome.
/// </summary>
internal abstract record FindConventionsResult
{
	private FindConventionsResult()
	{
	}

	/// <summary>
	/// The conventions were found.
	/// </summary>
	/// <param name="Conventions">The conventions, to give the bar store.</param>
	public sealed record SuccessResult(DataConventions Conventions) : FindConventionsResult;

	/// <summary>
	/// Creates the outcome of conventions that were found: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="conventions">The conventions, to give the bar store.</param>
	public static FindConventionsResult Success(DataConventions conventions)
	{
		return new SuccessResult(conventions);
	}

	/// <summary>
	/// The id of the time zone asked for, the clock of the data, is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : FindConventionsResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static FindConventionsResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}

	/// <summary>
	/// The point size asked for is not positive, so that it is the size of no point.
	/// </summary>
	public sealed record InvalidPointSizeResult : FindConventionsResult;

	/// <summary>
	/// Creates the outcome of a point size that is not positive: an <see cref="InvalidPointSizeResult"/>.
	/// </summary>
	public static FindConventionsResult InvalidPointSize()
	{
		return new InvalidPointSizeResult();
	}
}