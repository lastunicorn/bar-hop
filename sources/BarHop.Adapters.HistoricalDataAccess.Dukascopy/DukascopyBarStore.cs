using System.Globalization;
using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;

/// <summary>
/// The bars of Dukascopy exports, the CSV files dukascopy-node downloads: those of one export, whichever side it holds,
/// or those of every bid export under a folder, searched recursively, each bar with the spread the export of the other
/// side gives. An export holds the prices of one side, bid or ask, of one instrument over one period, one row per bar:
/// <c>timestamp,open,high,low,close</c>, plus <c>volume</c> when downloaded with volumes, which is ignored, so the bars
/// have no volumes. The timestamp is the time the bar starts, in epoch milliseconds, UTC, so the exports are read and
/// saved on no other clock: one whose time is not UTC's all year is refused. The tick the prices are quoted in is
/// Dukascopy's tick of the instrument, which <see cref="DukascopyTickSizes"/> holds, whatever the tick size of the
/// conventions, which is given for an instrument whose tick it does not hold.
/// </summary>
/// <remarks>
/// <para>
/// The location of the data is the path of the export or of the folder. The instrument of the data is the one the
/// names of the exports read give, such as <c>eurusd</c>, and a folder holding the bid exports of several instruments
/// is not read, whatever the interval. So is the timeframe of the data, the length of its bars, <c>m1</c> being one
/// minute, and a folder holding the bid exports of several timeframes is not read either, while a timeframe without a
/// fixed length, such as <c>mn1</c>, gives none. The exports of a folder are read one after the other, by timeframe and
/// start, which is calendar order. Their names are checked at once, while their rows are read as the bars are enumerated, in
/// file order, as stored: the source's anomalies, such as missing days or flat filler bars, reach the caller.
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
/// <para>
/// Bars are saved as an export, at a path named as dukascopy-node names its exports, so that they are read back, with
/// the prices of the side its name gives, and without their volumes. Their spreads are saved as the export of the
/// other side, beside it, its prices those of the bars plus the spread, for an ask export, or minus it, for a bid one,
/// a bar without a spread having no row there. Without spreads, there is no such export. The timeframe of the name
/// must be that of the bars, when it is given, which a name without a fixed length, such as <c>mn1</c>, never is. Each
/// bar must start within the period the name gives. Nothing is saved where the folder holds an export of the same period already, of either
/// side, which the export saved would be read with.
/// </para>
/// </remarks>
[Plugin("dukascopy")]
public sealed class DukascopyBarStore : IBarStore
{
	/// <summary>
	/// The columns every export has, in the order <see cref="FindColumns"/> gives their positions.
	/// </summary>
	private static readonly string[] RequiredColumns = ["timestamp", "open", "high", "low", "close"];

	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions)
	{
		if (!IsUtc(conventions.Clock))
			return BarsResult.NotRead(BarsFailure.UnsupportedClock);

		if (File.Exists(location))
			return GetFileBars(location, interval, conventions.TickSize);

		if (Directory.Exists(location))
			return GetFolderBars(location, interval, conventions.TickSize);

		return BarsResult.NotRead(BarsFailure.NotFound);
	}

	/// <summary>
	/// Tells whether a clock is the exports' own, UTC: no clock, or one at no offset from UTC, without daylight saving
	/// time.
	/// </summary>
	private static bool IsUtc(TimeZoneInfo? clock)
	{
		return clock is null || (clock.BaseUtcOffset == TimeSpan.Zero && !clock.SupportsDaylightSavingTime);
	}

	private static BarsResult GetFileBars(string path, TimeInterval interval, decimal? statedTickSize)
	{
		DukascopyFile? file = DukascopyFile.Parse(path);
		if (file is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		IEnumerable<BarDto> bars = file.Overlaps(interval)
			? ReadExport(file, interval)
			: [];

		decimal? tickSize = DukascopyTickSizes.Find(file.Instrument) ?? statedTickSize;

		return BarsResult.Success(file.Instrument, file.TimeframeDuration, tickSize, bars);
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

	private static BarsResult GetFolderBars(string path, TimeInterval interval, decimal? statedTickSize)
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

		List<string> instruments = files
			.Select(x => x.Instrument)
			.Distinct(StringComparer.Ordinal)
			.ToList();

		if (instruments.Count > 1)
			return BarsResult.NotRead(BarsFailure.SeveralInstruments);

		List<string> timeframes = files
			.Select(x => x.Timeframe)
			.Distinct(StringComparer.Ordinal)
			.ToList();

		if (timeframes.Count > 1)
			return BarsResult.NotRead(BarsFailure.SeveralTimeframes);

		IEnumerable<BarDto> bars = files
			.Where(x => x.Overlaps(interval))
			.SelectMany(x => ReadExport(x, interval));

		decimal? tickSize = DukascopyTickSizes.Find(instruments[0]) ?? statedTickSize;

		return BarsResult.Success(instruments[0], files[0].TimeframeDuration, tickSize, bars);
	}

	/// <inheritdoc/>
	public SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars,
		DataConventions conventions)
	{
		if (!IsUtc(conventions.Clock))
			return SaveBarsResult.NotSaved(SaveBarsFailure.UnsupportedClock);

		DukascopyFile? file = DukascopyFile.Parse(location);
		if (file is null)
			return SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat);

		if (timeframe is not null && timeframe != file.TimeframeDuration)
			return SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch);

		if (Directory.Exists(location) || HasExportOfPeriodOf(file))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(location))!);

		DukascopyFile otherSideFile = file.ToOtherSide();
		List<string> createdPaths = [];
		bool isSaved = false;

		try
		{
			using StreamWriter writer = CreateExport(file.Path, createdPaths);
			using StreamWriter otherSideWriter = CreateExport(otherSideFile.Path, createdPaths);

			(SaveBarsResult result, bool hasSpreads) = WriteExports(writer, otherSideWriter, file, bars);
			writer.Dispose();
			otherSideWriter.Dispose();

			if (result is SaveBarsResult.SuccessResult && !hasSpreads)
				File.Delete(otherSideFile.Path);

			isSaved = result is SaveBarsResult.SuccessResult;
			return result;
		}
		finally
		{
			if (!isSaved)
			{
				foreach (string path in createdPaths)
					File.Delete(path);
			}
		}
	}

	/// <summary>
	/// Tells whether the folder of an export holds an export of the same period, of either side, as
	/// <see cref="DukascopyFile.IsOfPeriodOf"/> tells it, including the export itself.
	/// </summary>
	private static bool HasExportOfPeriodOf(DukascopyFile file)
	{
		string folder = Path.GetDirectoryName(Path.GetFullPath(file.Path))!;

		if (!Directory.Exists(folder))
			return false;

		return Directory.EnumerateFiles(folder, "*.csv")
			.Select(DukascopyFile.Parse)
			.OfType<DukascopyFile>()
			.Any(file.IsOfPeriodOf);
	}

	/// <summary>
	/// Creates an export that does not exist yet, its lines ended by a line feed, as dukascopy-node ends them, and adds
	/// its path to those created, so that the export deleted when the bars are not saved is one created here.
	/// </summary>
	private static StreamWriter CreateExport(string path, List<string> createdPaths)
	{
		StreamWriter writer = new(path, new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write })
		{
			NewLine = "\n"
		};
		createdPaths.Add(path);

		return writer;
	}

	/// <summary>
	/// Writes the rows of the export of the bars' side, and those of the other side's, for the bars with a spread.
	/// </summary>
	/// <returns>The outcome, and whether some bar had a spread.</returns>
	private static (SaveBarsResult Result, bool HasSpreads) WriteExports(TextWriter writer, TextWriter otherSideWriter,
		DukascopyFile file, IEnumerable<BarDto> bars)
	{
		string header = string.Join(',', RequiredColumns);
		writer.WriteLine(header);
		otherSideWriter.WriteLine(header);

		// The spread is the ask minus the bid, so the other side of a bid export is above it, and that of an ask one below.
		decimal otherSideSign = file.Side == PriceSide.Bid ? 1 : -1;
		int barCount = 0;
		bool hasSpreads = false;

		foreach (BarDto bar in bars)
		{
			if (!file.IsWithinPeriod(bar.Time))
				return (SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod), hasSpreads);

			writer.WriteLine(FormatRow(new DukascopyRow(bar.Time, bar.Open, bar.High, bar.Low, bar.Close)));

			if (bar.Spread is { } spread)
			{
				decimal difference = otherSideSign * spread;
				DukascopyRow otherSideRow = new(bar.Time, bar.Open + difference, bar.High + difference, bar.Low + difference, bar.Close + difference);
				otherSideWriter.WriteLine(FormatRow(otherSideRow));
				hasSpreads = true;
			}

			barCount++;
		}

		return (SaveBarsResult.Success(barCount), hasSpreads);
	}

	/// <summary>
	/// Writes a row of an export, its time in epoch milliseconds, as dukascopy-node writes it.
	/// </summary>
	private static string FormatRow(DukascopyRow row)
	{
		DateTime time = DateTime.SpecifyKind(row.Time, DateTimeKind.Utc);
		long milliseconds = new DateTimeOffset(time).ToUnixTimeMilliseconds();

		return string.Create(CultureInfo.InvariantCulture, $"{milliseconds},{row.Open},{row.High},{row.Low},{row.Close}");
	}
}