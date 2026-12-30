namespace DustInTheWind.BarHop.Formats.MetaTraderCsv;

/// <summary>
/// The names the messages and the headers give the fields of a MetaTrader export.
/// </summary>
internal static class MetaTraderFieldExtensions
{
	/// <summary>
	/// Gives the name MetaTrader 5's header gives the column of a field: <c>&lt;DATE&gt;</c>, <c>&lt;TICKVOL&gt;</c>.
	/// </summary>
	public static string GetHeaderName(this MetaTraderField field)
	{
		return field switch
		{
			MetaTraderField.Date => "<DATE>",
			MetaTraderField.Time => "<TIME>",
			MetaTraderField.Open => "<OPEN>",
			MetaTraderField.High => "<HIGH>",
			MetaTraderField.Low => "<LOW>",
			MetaTraderField.Close => "<CLOSE>",
			MetaTraderField.TickVolume => "<TICKVOL>",
			MetaTraderField.RealVolume => "<VOL>",
			MetaTraderField.Spread => "<SPREAD>",
			_ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
		};
	}

	/// <summary>
	/// Gives the name of a field, in words: <c>date</c>, <c>tick volume</c>.
	/// </summary>
	public static string GetName(this MetaTraderField field)
	{
		return field switch
		{
			MetaTraderField.Date => "date",
			MetaTraderField.Time => "time",
			MetaTraderField.Open => "open",
			MetaTraderField.High => "high",
			MetaTraderField.Low => "low",
			MetaTraderField.Close => "close",
			MetaTraderField.TickVolume => "tick volume",
			MetaTraderField.RealVolume => "real volume",
			MetaTraderField.Spread => "spread",
			_ => throw new ArgumentOutOfRangeException(nameof(field), field, null)
		};
	}
}