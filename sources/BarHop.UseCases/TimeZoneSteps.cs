using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;
using DustInTheWind.BarHop.Domain.Clocks;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Finding the time zone a user names, by its IANA id, as an offset from UTC, or as a known clock, shared by the use
/// cases that display times on a clock and those that read data written on one.
/// </summary>
internal static partial class TimeZoneSteps
{
	/// <summary>
	/// The greatest offset from UTC a time zone may have, east or west, as <see cref="TimeZoneInfo"/> allows it.
	/// </summary>
	private static readonly TimeSpan MaxUtcOffset = TimeSpan.FromHours(14);

	/// <summary>
	/// Finds the time zone of an id, ignoring case: <c>ny-close</c>, the New York close time many MetaTrader servers
	/// run on (<see cref="KnownClocks.NewYorkClose"/>), an offset from UTC, such as <c>UTC+2</c>, which gives a zone at
	/// that fixed offset, or the IANA id of a zone of the system's tz database, such as <c>Europe/London</c>.
	/// </summary>
	/// <param name="id">The id, as the user gave it.</param>
	/// <returns>The time zone, or, when no time zone has the id, the id.</returns>
	public static FindTimeZoneResult FindTimeZone(string id)
	{
		if (string.Equals(id, KnownClocks.NewYorkClose.Id, StringComparison.OrdinalIgnoreCase))
			return FindTimeZoneResult.Success(KnownClocks.NewYorkClose);

		// The offsets are read before the system's zones are looked for, so that every form of an offset gives the same
		// zone: a few forms, such as UTC-02, are also the ids of Windows zones, which the system finds, while others, such
		// as UTC-2, are not.
		if (TryCreateUtcOffsetTimeZone(id, out TimeZoneInfo? timeZone))
			return FindTimeZoneResult.Success(timeZone);

		if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out timeZone))
			return FindTimeZoneResult.Success(timeZone);

		// On Linux, a zone not read yet is found only by the exact case of its id, since it is read from a file named after
		// it, while a zone read already is found ignoring case. Among the system's zones, each one is found ignoring case.
		timeZone = TimeZoneInfo.GetSystemTimeZones()
			.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));

		return timeZone is null
			? FindTimeZoneResult.TimeZoneNotFound(id)
			: FindTimeZoneResult.Success(timeZone);
	}

	/// <summary>
	/// Creates a time zone at a fixed offset from UTC, without daylight saving time, from an id such as <c>UTC+2</c>,
	/// <c>UTC+02</c> or <c>UTC-05:30</c>, case ignored, up to <see cref="MaxUtcOffset"/>. The zone's id is written as
	/// <c>UTC+02:00</c>, whatever the form it was given in.
	/// </summary>
	private static bool TryCreateUtcOffsetTimeZone(string id, [NotNullWhen(true)] out TimeZoneInfo? timeZone)
	{
		Match match = UtcOffsetPattern().Match(id);

		if (!match.Success)
		{
			timeZone = null;
			return false;
		}

		int hours = int.Parse(match.Groups["hours"].Value, CultureInfo.InvariantCulture);
		int minutes = match.Groups["minutes"].Success
			? int.Parse(match.Groups["minutes"].Value, CultureInfo.InvariantCulture)
			: 0;
		TimeSpan offset = new(hours, minutes, 0);

		if (offset > MaxUtcOffset)
		{
			timeZone = null;
			return false;
		}

		if (match.Groups["sign"].Value == "-")
			offset = offset.Negate();

		// UTC-0 is written UTC+00:00, as the zone at no offset is.
		char sign = offset < TimeSpan.Zero ? '-' : '+';
		string name = $"UTC{sign}{offset.Duration():hh\\:mm}";

		timeZone = TimeZoneInfo.CreateCustomTimeZone(name, offset, name, name);
		return true;
	}

	[GeneratedRegex(@"^UTC(?<sign>[+-])(?<hours>[0-9]{1,2})(?::(?<minutes>[0-5][0-9]))?\z", RegexOptions.IgnoreCase)]
	private static partial Regex UtcOffsetPattern();
}