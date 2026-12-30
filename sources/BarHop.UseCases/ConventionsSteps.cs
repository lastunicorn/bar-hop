using System.Diagnostics;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Finding how historical data writes what its format does not record, from what the request tells of it: the clock of
/// its times and the size of the points of its spreads, shared by the use cases that read or save historical data.
/// </summary>
internal static class ConventionsSteps
{
	/// <summary>
	/// Finds the conventions of the data, before it is read or saved: the time zone of an id, through
	/// <see cref="TimeZoneSteps.FindTimeZone"/>, and a point size, which must be positive.
	/// </summary>
	/// <param name="timeZone">
	/// The id of the time zone the data writes its times on, as the user gave it, or <c>null</c> for the format's own
	/// clock.
	/// </param>
	/// <param name="pointSize">
	/// The size of the points the data counts its spreads in, in the unit of the prices, or <c>null</c> when it is not
	/// known.
	/// </param>
	/// <returns>
	/// The conventions, or, when no time zone has the id, the id, or a point size that is not positive.
	/// </returns>
	public static FindConventionsResult FindConventions(string? timeZone, decimal? pointSize)
	{
		TimeZoneInfo? clock = null;

		if (timeZone is not null)
		{
			switch (TimeZoneSteps.FindTimeZone(timeZone))
			{
				case FindTimeZoneResult.SuccessResult success:
					clock = success.TimeZone;
					break;

				case FindTimeZoneResult.TimeZoneNotFoundResult timeZoneNotFound:
					return FindConventionsResult.TimeZoneNotFound(timeZoneNotFound.TimeZone);

				default:
					throw new UnreachableException();
			}
		}

		if (pointSize <= 0)
			return FindConventionsResult.InvalidPointSize();

		return FindConventionsResult.Success(new DataConventions(clock) { PointSize = pointSize });
	}
}