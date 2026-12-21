using System.Globalization;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;

namespace DustInTheWind.TradingBacktest.Adapters.HistoricalDataAccess;

/// <summary>
/// The bars of Dukascopy exports, the CSV files dukascopy-node downloads: those of one export, whichever side it
/// holds, or those of every bid export under a folder, searched recursively. An export holds the prices of one side,
/// bid or ask, of one instrument over one period, one row per bar: <c>timestamp,open,high,low,close</c>, plus
/// <c>volume</c> when downloaded with volumes, which is ignored. The timestamp is the time the bar starts, in epoch
/// milliseconds, UTC.
/// </summary>
/// <remarks>
/// The location of the data is the path of the export or of the folder. The exports of a folder are read one after the other, by instrument, timeframe and start, which is calendar order
/// for the exports of one instrument. Their names are checked at once, while their rows are read as the bars are
/// enumerated, in file order, as stored: the source's anomalies, such as missing days or flat filler bars, reach the
/// caller.
/// </remarks>
public sealed class DukascopyBarSource : IBarSource
{
	/// <summary>
	/// The columns every export has, in the order <see cref="FindColumns"/> gives their positions.
	/// </summary>
	private static readonly string[] RequiredColumns = ["timestamp", "open", "high", "low", "close"];

	/// <inheritdoc/>
	public BarsResult GetBars(string location)
	{
		if (File.Exists(location))
			return GetFileBars(location);

		if (Directory.Exists(location))
			return GetFolderBars(location);

		return BarsResult.NotRead(BarsFailure.NotFound);
	}

	private static BarsResult GetFileBars(string path)
	{
		if (DukascopyFile.Parse(path) is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		return BarsResult.Success(ReadFile(path));
	}

	private static IEnumerable<BarDto> ReadFile(string path)
	{
		string[]? header = null;
		int[] columnIndexes = [];
		int lineNumber = 0;

		foreach (string line in File.ReadLines(path))
		{
			lineNumber++;

			if (string.IsNullOrWhiteSpace(line))
				continue;

			string[] values = line.Split(',');

			if (header is null)
			{
				header = values;
				columnIndexes = FindColumns(path, header);
				continue;
			}

			yield return ParseBar(path, lineNumber, header, columnIndexes, values);
		}

		if (header is null)
			throw new InvalidDataException($"{path} is empty: a Dukascopy export has the columns {string.Join(", ", RequiredColumns)}.");
	}

	/// <summary>
	/// Finds the position of each of the <see cref="RequiredColumns"/> in the header.
	/// </summary>
	private static int[] FindColumns(string path, string[] header)
	{
		int[] columnIndexes = RequiredColumns
			.Select(x => Array.IndexOf(header, x))
			.ToArray();

		string[] missingColumns = RequiredColumns
			.Where((column, index) => columnIndexes[index] < 0)
			.ToArray();

		if (missingColumns.Length > 0)
		{
			throw new InvalidDataException($"{path} is missing the column(s) {string.Join(", ", missingColumns)}: "
				+ $"a Dukascopy export has the columns {string.Join(", ", RequiredColumns)}.");
		}

		return columnIndexes;
	}

	private static BarDto ParseBar(string path, int lineNumber, string[] header, int[] columnIndexes, string[] values)
	{
		if (values.Length != header.Length)
			throw new InvalidDataException($"{path}, line {lineNumber}: {values.Length} values, for {header.Length} columns.");

		DateTime time = ParseTime(path, lineNumber, values[columnIndexes[0]]);
		decimal open = ParsePrice(path, lineNumber, values[columnIndexes[1]]);
		decimal high = ParsePrice(path, lineNumber, values[columnIndexes[2]]);
		decimal low = ParsePrice(path, lineNumber, values[columnIndexes[3]]);
		decimal close = ParsePrice(path, lineNumber, values[columnIndexes[4]]);

		return new BarDto(time, open, high, low, close);
	}

	private static DateTime ParseTime(string path, int lineNumber, string value)
	{
		if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long milliseconds))
			throw new InvalidDataException($"{path}, line {lineNumber}: the timestamp '{value}' is not in epoch milliseconds.");

		return DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).UtcDateTime;
	}

	private static decimal ParsePrice(string path, int lineNumber, string value)
	{
		if (!decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal price))
			throw new InvalidDataException($"{path}, line {lineNumber}: the price '{value}' is not a number.");

		return price;
	}

	private static BarsResult GetFolderBars(string path)
	{
		EnumerationOptions options = new() { RecurseSubdirectories = true };

		List<DukascopyFile> files = Directory.EnumerateFiles(path, "*.csv", options)
			.Select(DukascopyFile.Parse)
			.OfType<DukascopyFile>()
			.Where(x => x.Side == PriceSide.Bid)
			.OrderBy(x => x.Instrument, StringComparer.Ordinal)
			.ThenBy(x => x.Timeframe, StringComparer.Ordinal)
			.ThenBy(x => x.Start)
			.ThenBy(x => x.Path, StringComparer.Ordinal)
			.ToList();

		if (files.Count == 0)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		IEnumerable<BarDto> bars = files.SelectMany(x => ReadFile(x.Path));
		return BarsResult.Success(bars);
	}
}