namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="TimeZoneSteps.FindTimeZone"/> returns: one of the records nested in it, which each use case turns
/// into its own outcome.
/// </summary>
internal abstract record FindTimeZoneResult
{
	private FindTimeZoneResult()
	{
	}

	/// <summary>
	/// The time zone was found.
	/// </summary>
	/// <param name="TimeZone">The time zone of the id asked for.</param>
	public sealed record SuccessResult(TimeZoneInfo TimeZone) : FindTimeZoneResult;

	/// <summary>
	/// Creates the outcome of a time zone that was found: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="timeZone">The time zone of the id asked for.</param>
	public static FindTimeZoneResult Success(TimeZoneInfo timeZone)
	{
		return new SuccessResult(timeZone);
	}

	/// <summary>
	/// The id asked for is the id of no time zone.
	/// </summary>
	/// <param name="TimeZone">The id asked for, as it was given.</param>
	public sealed record TimeZoneNotFoundResult(string TimeZone) : FindTimeZoneResult;

	/// <summary>
	/// Creates the outcome of an id that no time zone has: a <see cref="TimeZoneNotFoundResult"/>.
	/// </summary>
	/// <param name="timeZone">The id asked for, as it was given.</param>
	public static FindTimeZoneResult TimeZoneNotFound(string timeZone)
	{
		return new TimeZoneNotFoundResult(timeZone);
	}
}