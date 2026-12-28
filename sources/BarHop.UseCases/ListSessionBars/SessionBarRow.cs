namespace DustInTheWind.BarHop.UseCases.ListSessionBars;

/// <summary>
/// One trading session on one day, with the prices of the bars of historical data within it: a read model, one row of
/// the session bars list.
/// </summary>
/// <param name="SessionName">The name the session is known by.</param>
/// <param name="Start">When the session starts that day, in UTC.</param>
/// <param name="End">When the session ends, in UTC: the first instant after it.</param>
/// <param name="Open">The open of the first bar of the session.</param>
/// <param name="High">The highest price of the session.</param>
/// <param name="Low">The lowest price of the session.</param>
/// <param name="Close">The close of the last bar of the session.</param>
/// <param name="BarCount">The number of bars starting within the session.</param>
public sealed record SessionBarRow(
	string SessionName,
	DateTime Start,
	DateTime End,
	decimal Open,
	decimal High,
	decimal Low,
	decimal Close,
	int BarCount);