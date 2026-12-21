namespace DustInTheWind.TradingBacktest.Domain.Sessions;

/// <summary>
/// The trading sessions known by name, of two kinds. A city's session is the opening and closing bell times of its stock
/// exchange (<see cref="Tokyo"/>, <see cref="London"/>, <see cref="NewYork"/>). A region's session is the informal FX
/// session, the hours the region's dealers make the market, which no exchange defines (<see cref="Asia"/>,
/// <see cref="Europe"/>, <see cref="America"/>). The FX sessions overlap, Europe and America being the most liquid part
/// of the day, and leave uncovered the hours of Sydney and Wellington, between America's close and Asia's open.
/// </summary>
public static class KnownTradingSessions
{
	private static readonly TimeZoneInfo TokyoTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tokyo");

	private static readonly TimeZoneInfo LondonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/London");

	private static readonly TimeZoneInfo NewYorkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("America/New_York");

	/// <summary>
	/// 09:00-15:30 in Tokyo, which has no daylight saving time: the bell times of the Tokyo Stock Exchange, whose close
	/// moved from 15:00 to 15:30 in November 2024. The exchange halts for lunch, from 11:30 to 12:30, which the session
	/// spans: it is the outer bounds of the trading day.
	/// </summary>
	public static TradingSession Tokyo { get; } = Create("Tokyo", 9, 0, TokyoTimeZone, 15, 30, TokyoTimeZone);

	/// <summary>
	/// 09:00-18:00 in Tokyo, 00:00-09:00 UTC all year: the FX Asia session, wider than <see cref="Tokyo"/>.
	/// </summary>
	public static TradingSession Asia { get; } = Create("Asia", 9, 0, TokyoTimeZone, 18, 0, TokyoTimeZone);

	/// <summary>
	/// 08:00-16:30 in London: the bell times of the London Stock Exchange's cash market.
	/// </summary>
	public static TradingSession London { get; } = Create("London", 8, 0, LondonTimeZone, 16, 30, LondonTimeZone);

	/// <summary>
	/// 08:00-17:00 in London, 08:00-17:00 UTC under GMT and 07:00-16:00 UTC under BST: the FX Europe session, led by
	/// London's dealers. Some start it an hour earlier, at Frankfurt's open.
	/// </summary>
	public static TradingSession Europe { get; } = Create("Europe", 8, 0, LondonTimeZone, 17, 0, LondonTimeZone);

	/// <summary>
	/// 09:30-16:00 in New York, 14:30-21:00 UTC under EST and 13:30-20:00 UTC under EDT: the bell times of the New York
	/// Stock Exchange's cash market.
	/// </summary>
	public static TradingSession NewYork { get; } = Create("New York", 9, 30, NewYorkTimeZone, 16, 0, NewYorkTimeZone);

	/// <summary>
	/// 08:00-17:00 in New York, 13:00-22:00 UTC under EST and 12:00-21:00 UTC under EDT: the FX America session. It opens
	/// ahead of the US data released at 08:30, and closes at 17:00, when the FX day rolls over.
	/// </summary>
	public static TradingSession America { get; } = Create("America", 8, 0, NewYorkTimeZone, 17, 0, NewYorkTimeZone);

	/// <summary>
	/// Every known session: the Asian ones, the European ones, then the American ones, each city's before its region's.
	/// </summary>
	public static IReadOnlyList<TradingSession> All { get; } = [Tokyo, Asia, London, Europe, NewYork, America];

	private static TradingSession Create(string name, int startHour, int startMinute, TimeZoneInfo startTimeZone,
		int endHour, int endMinute, TimeZoneInfo endTimeZone)
	{
		ZonedTime start = new(new TimeOnly(startHour, startMinute), startTimeZone);
		ZonedTime end = new(new TimeOnly(endHour, endMinute), endTimeZone);

		return new TradingSession(name, start, end);
	}

	/// <summary>
	/// Selects the known sessions by their names, ignoring case.
	/// </summary>
	/// <param name="names">The names of the sessions to select. A name may be given more than once.</param>
	/// <returns>The sessions having one of the names, and the names no known session has.</returns>
	public static TradingSessionSelection Select(IEnumerable<string> names)
	{
		List<string> distinctNames = names
			.Distinct(StringComparer.OrdinalIgnoreCase)
			.ToList();

		List<TradingSession> sessions = All
			.Where(x => distinctNames.Contains(x.Name, StringComparer.OrdinalIgnoreCase))
			.ToList();

		List<string> unknownNames = distinctNames
			.Where(x => !All.Any(session => string.Equals(session.Name, x, StringComparison.OrdinalIgnoreCase)))
			.ToList();

		return new TradingSessionSelection(sessions, unknownNames);
	}
}