using System.Diagnostics;
using System.Globalization;
using System.Text.RegularExpressions;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;

/// <summary>
/// A file that may be a MetaTrader export, as its path describes it: a CSV file, whose name gives the instrument and the
/// timeframe of its bars when it begins as MetaTrader names its exports, with the symbol and the timeframe, as
/// <c>EURUSD_M1_202001020000_202001312359.csv</c> does, or the shorter names given to them, such as
/// <c>EURUSD_M1_2026_07.csv</c> or <c>EURUSD_M5.csv</c>. A name of another shape, such as <c>EURUSD_2020_01.csv</c>,
/// names neither, since nothing tells its first part is a symbol. The content of an export records neither: only its
/// name may.
/// </summary>
/// <param name="Path">The path of the file.</param>
/// <param name="Instrument">The instrument, as the name writes it, such as <c>EURUSD</c>, or <c>null</c> if it names none.</param>
/// <param name="Timeframe">
/// The length of the bars, as the name writes it in MetaTrader's notation, such as <c>M1</c>, or <c>null</c> if it names
/// none.
/// </param>
internal sealed partial record MetaTraderFile(string Path, string? Instrument, string? Timeframe)
{
	/// <summary>
	/// The extension of the files MetaTrader exports its bars to.
	/// </summary>
	private const string Extension = ".csv";

	/// <summary>
	/// The length of the bars, as the timeframe of the name gives it in MetaTrader's notation, a unit followed by a
	/// number: <c>M</c> for minutes, <c>H</c> for hours, <c>D</c> for days and <c>W</c> for weeks, so that <c>M1</c> is
	/// one minute. It is <c>null</c> for a name naming no timeframe, or one without a fixed length, such as <c>MN1</c>,
	/// a month.
	/// </summary>
	public TimeSpan? TimeframeDuration => Timeframe is null ? null : ParseTimeframeDuration(Timeframe);

	private static TimeSpan? ParseTimeframeDuration(string timeframe)
	{
		Match match = TimeframePattern().Match(timeframe);
		int count = int.Parse(match.Groups["count"].Value, CultureInfo.InvariantCulture);

		return match.Groups["unit"].Value switch
		{
			"M" => TimeSpan.FromMinutes(count),
			"H" => TimeSpan.FromHours(count),
			"D" => TimeSpan.FromDays(count),
			"W" => TimeSpan.FromDays(7 * count),
			"MN" => null,
			_ => throw new UnreachableException()
		};
	}

	/// <summary>
	/// Reads what the path says of the file, without reading the file.
	/// </summary>
	/// <returns>The file, or <c>null</c> if its extension is not that of an export.</returns>
	public static MetaTraderFile? Parse(string path)
	{
		string fileName = System.IO.Path.GetFileName(path);

		if (!fileName.EndsWith(Extension, StringComparison.Ordinal))
			return null;

		Match match = NamePattern().Match(fileName);

		return match.Success
			? new MetaTraderFile(path, match.Groups["instrument"].Value, match.Groups["timeframe"].Value)
			: new MetaTraderFile(path, null, null);
	}

	[GeneratedRegex(@"^(?<instrument>[^_]+)_(?<timeframe>(?:MN|M|H|D|W)[1-9][0-9]{0,3})(?:_.*)?\.csv\z")]
	private static partial Regex NamePattern();

	[GeneratedRegex(@"^(?<unit>MN|M|H|D|W)(?<count>[0-9]+)\z")]
	private static partial Regex TimeframePattern();
}