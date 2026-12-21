namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// A field of a MetaTrader export, the value one of its columns holds. MetaTrader writes them in the order they are
/// declared in, and an export without a header has the first ones, as many as it has columns.
/// </summary>
public enum MetaTraderField
{
	/// <summary>
	/// The day the bar starts on, as <c>yyyy.MM.dd</c>: <c>&lt;DATE&gt;</c>.
	/// </summary>
	Date,

	/// <summary>
	/// The time of day the bar starts at, as <c>HH:mm</c> or <c>HH:mm:ss</c>: <c>&lt;TIME&gt;</c>.
	/// </summary>
	Time,

	/// <summary>
	/// The first price of the bar: <c>&lt;OPEN&gt;</c>.
	/// </summary>
	Open,

	/// <summary>
	/// The highest price of the bar: <c>&lt;HIGH&gt;</c>.
	/// </summary>
	High,

	/// <summary>
	/// The lowest price of the bar: <c>&lt;LOW&gt;</c>.
	/// </summary>
	Low,

	/// <summary>
	/// The last price of the bar: <c>&lt;CLOSE&gt;</c>.
	/// </summary>
	Close,

	/// <summary>
	/// The number of ticks of the bar, each one a change of the price: <c>&lt;TICKVOL&gt;</c>.
	/// </summary>
	TickVolume,

	/// <summary>
	/// The volume traded over the bar, MetaTrader's real volume: <c>&lt;VOL&gt;</c>.
	/// </summary>
	RealVolume,

	/// <summary>
	/// The spread of the bar, in points, the smallest price change of the instrument: <c>&lt;SPREAD&gt;</c>.
	/// </summary>
	Spread
}