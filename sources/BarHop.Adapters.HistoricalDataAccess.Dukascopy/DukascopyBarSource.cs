using System.Globalization;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// The bars of Dukascopy exports, the CSV files dukascopy-node downloads: those of one export, whichever side it
/// holds, or those of every bid export under a folder, searched recursively, each bar with the spread the export of
/// the other side gives. An export holds the prices of one side, bid or ask, of one instrument over one period, one
/// row per bar: <c>timestamp,open,high,low,close</c>, plus <c>volume</c> when downloaded with volumes, which is
/// ignored, so the bars have no volumes. The timestamp is the time the bar starts, in epoch milliseconds, UTC.
/// </summary>
/// <remarks>
/// <para>
/// The location of the data is the path of the export or of the folder. The exports of a folder are read one after
/// the other, by instrument, timeframe and start, which is calendar order for the exports of one instrument. Their
/// names are checked at once, while their rows are read as the bars are enumerated, in file order, as stored: the
/// source's anomalies, such as missing days or flat filler bars, reach the caller.
/// </para>
/// <para>
/// The spread of a bar is the mean of the differences between the ask and the bid prices of its open, high, low and
/// close. They come from the export of the other side of the same period: the one in the same folder, of the same
/// instrument, timeframe and start, whatever its end. It is read whole when the first bar of the export is
/// enumerated, and its row of the bar's time gives the spread, the first one if several have that time. A bar has no
/// spread when that export has no row of its time, as on the days Dukascopy misses on one side, or when there is no
/// such export.
/// </para>
/// <para>
/// Only the bars whose time is within the interval asked for are given. An export whose period, as its name gives it,
/// does not overlap the interval is skipped, unread, and so is the export of its other side: an export holds the bars
/// of its period only. Those of the other exports are read whole, since nothing promises that their rows are in order.
/// </para>
/// </remarks>
public sealed class DukascopyBarSource : IBarSource
{
	/// <summary>
	/// The columns every export has, in the order <see cref="FindColumns"/> gives their positions.
	/// </summary>
	private static readonly string[] RequiredColumns = ["timestamp", "open", "high", "low", "close"];

	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval)
	{
		if (File.Exists(location))
			return GetFileBars(location, interval);

		if (Directory.Exists(location))
			return GetFolderBars(location, interval);

		return BarsResult.NotRead(BarsFailure.NotFound);
	}

	private static BarsResult GetFileBars(string path, TimeInterval interval)
	{
		DukascopyFile? file = DukascopyFile.Parse(path);
		if (file is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		IEnumerable<BarDto> bars = file.Overlaps(interval)
			? ReadExport(file, interval)
			: [];

		return BarsResult.Success(bars);
	}

	/// <summary>
	/// Reads the bars of an export whose time is within the interval, with their prices and the spreads the export of
	/// its other side gives.
	/// </summary>
	private static IEnumerable<BarDto> ReadExport(DukascopyFile file, TimeInterval interval)
	{
		DukascopyFile? otherSideFile = FindOtherSide(file);
		Dictionary<DateTime, DukascopyRow> otherSideRows = otherSideFile is null
			? []
			: ReadRowsByTime(otherSideFile.Path);

		foreach (DukascopyRow row in ReadFile(file.Path))
		{
			if (!interval.Contains(row.Time))
				continue;

			otherSideRows.TryGetValue(row.Time, out DukascopyRow? otherSideRow);

			decimal? spread = file.Side == PriceSide.Bid
				? CalculateSpread(row, otherSideRow)
				: CalculateSpread(otherSideRow, row);

			yield return new BarDto(row.Time, row.Open, row.High, row.Low, row.Close, null, null, spread);
		}
	}

	/// <summary>
	/// Finds the export of the other side of the same period as the given one, in the same folder.
	/// </summary>
	/// <returns>The export, or <c>null</c> if there is none.</returns>
	/// <exception cref="InvalidDataException">There are several, which leaves the spreads ambiguous.</exception>
	private static DukascopyFile? FindOtherSide(DukascopyFile file)
	{
		string folder = Path.GetDirectoryName(Path.GetFullPath(file.Path))!;

		List<DukascopyFile> otherSideFiles = Directory.EnumerateFiles(folder, "*.csv")
			.Select(DukascopyFile.Parse)
			.OfType<DukascopyFile>()
			.Where(file.IsOtherSideOf)
			.ToList();

		if (otherSideFiles.Count > 1)
		{
			throw new InvalidDataException($"{file.Path} has several exports of its other side, for one period: "
				+ $"{string.Join(", ", otherSideFiles.Select(x => x.Path))}.");
		}

		return otherSideFiles.SingleOrDefault();
	}

	/// <summary>
	/// Reads the rows of an export by their time, keeping the first one of a time that several have.
	/// </summary>
	private static Dictionary<DateTime, DukascopyRow> ReadRowsByTime(string path)
	{
		Dictionary<DateTime, DukascopyRow> rowsByTime = [];

		foreach (DukascopyRow row in ReadFile(path))
			rowsByTime.TryAdd(row.Time, row);

		return rowsByTime;
	}

	private static IEnumerable<DukascopyRow> ReadFile(string path)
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

			yield return ParseRow(path, lineNumber, header, columnIndexes, values);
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

	private static DukascopyRow ParseRow(string path, int lineNumber, string[] header, int[] columnIndexes, string[] values)
	{
		if (values.Length != header.Length)
			throw new InvalidDataException($"{path}, line {lineNumber}: {values.Length} values, for {header.Length} columns.");

		DateTime time = ParseTime(path, lineNumber, values[columnIndexes[0]]);
		decimal open = ParsePrice(path, lineNumber, values[columnIndexes[1]]);
		decimal high = ParsePrice(path, lineNumber, values[columnIndexes[2]]);
		decimal low = ParsePrice(path, lineNumber, values[columnIndexes[3]]);
		decimal close = ParsePrice(path, lineNumber, values[columnIndexes[4]]);

		return new DukascopyRow(time, open, high, low, close);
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

	/// <summary>
	/// Calculates the spread of a bar: the mean of the differences between the ask and the bid prices of its open,
	/// high, low and close.
	/// </summary>
	/// <returns>The spread, or <c>null</c> without the row of one of the sides.</returns>
	private static decimal? CalculateSpread(DukascopyRow? bidRow, DukascopyRow? askRow)
	{
		if (bidRow is null || askRow is null)
			return null;

		decimal differences = (askRow.Open - bidRow.Open)
			+ (askRow.High - bidRow.High)
			+ (askRow.Low - bidRow.Low)
			+ (askRow.Close - bidRow.Close);

		return differences / 4;
	}

	private static BarsResult GetFolderBars(string path, TimeInterval interval)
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

		IEnumerable<BarDto> bars = files
			.Where(x => x.Overlaps(interval))
			.SelectMany(x => ReadExport(x, interval));

		return BarsResult.Success(bars);
	}
}