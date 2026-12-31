using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Formats.MetaTraderCsv;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;

/// <summary>
/// The bars of MetaTrader's exports, the CSV files MetaTrader 4 and 5 export their bars to, and those other tools write
/// in their shape: those of one export, or those of every export under a folder, searched recursively. An export holds
/// one bar per line, in any of the shapes <see cref="MetaTraderCsvReader"/> reads, with or without a header, its values
/// separated by commas, tabs or semicolons: its date, its time, its four prices, then, when it has them, its tick
/// volume, its real volume and its spread, which it counts in points. A line of eight values without a header ends in
/// the spread.
/// </summary>
/// <remarks>
/// <para>
/// MetaTrader writes the times on the clock of the broker's server, which the export does not record, so the
/// conventions name it: the store reads and saves no export without a clock, and gives the times in UTC. A time the
/// clock skips or reads twice, when daylight saving time starts or ends, is malformed: the FX market is closed then.
/// MetaTrader counts the spreads in points, its name for the tick, the smallest change of the price at the broker,
/// which the export does not record either, so they are taken to the unit of the prices with the tick size of the
/// conventions, and an export with a column for the spread is not read without one. That tick is the one the prices
/// are quoted in, as the store gives it, the format knowing none of its own.
/// </para>
/// <para>
/// The location of the data is the path of the export or of the folder. A file is an export when its extension is
/// <c>.csv</c> and its first line that is not blank is a header naming the columns of the date, the time and the prices,
/// or the line of a bar: the other files of a folder are ignored, as are the files of other formats. The first line of
/// each export is read at once, while its other lines are read as the bars are enumerated, in file order, as stored: a
/// malformed one is not skipped, and the source's anomalies, such as duplicate or missing bars, reach the caller. The
/// exports of a folder are read one after the other, by name, which is calendar order for the names MetaTrader gives
/// them, and for those of the shape <c>EURUSD_2020_01.csv</c>. Every one is read, and the bars outside the interval are
/// left out, since the names do not always give a period.
/// </para>
/// <para>
/// The instrument of the data is the one the names of the exports give, when they begin with the symbol and the
/// timeframe, as MetaTrader names its exports, such as <c>EURUSD_M1_202001020000_202001312359.csv</c>, and a folder
/// whose exports name several is not read, whatever the interval. So is the timeframe of the data, the length of its
/// bars, <c>M1</c> being one minute, and a folder whose exports name several is not read either, while a timeframe
/// without a fixed length, such as <c>MN1</c>, gives none. The exports whose names give neither, such as
/// <c>EURUSD_2020_01.csv</c>, do not count, so that a folder holding them beside exports naming one gives the one those
/// name, which the caller is told of, and a folder of them only gives neither.
/// </para>
/// <para>
/// Bars are saved as an export of MetaTrader 5's shape, so that they are read back: a header naming its columns, then
/// one line per bar, its values separated by tabs and its lines ended as MetaTrader ends them, by a carriage return and
/// a line feed, with the times on the clock of the conventions, each one a time that clock reads once, and with the
/// volumes, a volume that is <c>null</c> being left blank. Its spreads are counted in points of the tick size the
/// conventions give, rounded to whole points, as MetaTrader counts them, so that a spread that is not a whole number of
/// points is read back rounded. Without a tick size, the export has no column for the spread, and bars with a spread
/// are not saved. The path must have the extension of an export, and, when its name gives a timeframe, the bars must be of
/// that timeframe, when it is given, which a name without a fixed length, such as <c>MN1</c>, never is. The period of
/// the name, if any, is not checked.
/// </para>
/// </remarks>
[Plugin("metatrader")]
public sealed class MetaTraderBarStore : IBarStore
{
	/// <summary>
	/// The field of the eighth column of an export of eight columns without a header: the spread, as in the broker
	/// exports the Python version reads, MetaTrader writing the tick volume and either the real volume or the spread.
	/// </summary>
	private const MetaTraderField EighthHeaderlessField = MetaTraderField.Spread;

	/// <summary>
	/// The fields of the exports saved with a tick size: those MetaTrader 5 writes.
	/// </summary>
	private static readonly MetaTraderField[] FieldsWithSpread =
	[
		MetaTraderField.Date,
		MetaTraderField.Time,
		MetaTraderField.Open,
		MetaTraderField.High,
		MetaTraderField.Low,
		MetaTraderField.Close,
		MetaTraderField.TickVolume,
		MetaTraderField.RealVolume,
		MetaTraderField.Spread
	];

	/// <summary>
	/// The fields of the exports saved without a tick size, which have no column for the spread.
	/// </summary>
	private static readonly MetaTraderField[] FieldsWithoutSpread = FieldsWithSpread[..^1];

	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions)
	{
		if (conventions.Clock is null)
			return BarsResult.NotRead(BarsFailure.ClockRequired);

		ServerClock clock = new(conventions.Clock);

		if (File.Exists(location))
			return GetFileBars(location, interval, clock, conventions.TickSize);

		if (Directory.Exists(location))
			return GetFolderBars(location, interval, clock, conventions.TickSize);

		return BarsResult.NotRead(BarsFailure.NotFound);
	}

	private static BarsResult GetFileBars(string path, TimeInterval interval, ServerClock clock, decimal? tickSize)
	{
		MetaTraderExport? export = FindExport(path);
		if (export is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		if (export.HasSpreadColumn && tickSize is null)
			return BarsResult.NotRead(BarsFailure.TickSizeRequired);

		MetaTraderFile file = export.File;
		IEnumerable<BarDto> bars = ReadExport(file, interval, clock, tickSize);

		return BarsResult.Success(file.Instrument, file.TimeframeDuration, tickSize, bars);
	}

	/// <summary>
	/// Tells whether the file at a path is an export, by its extension and its first line that is not blank, reading only
	/// that line.
	/// </summary>
	/// <returns>The export, or <c>null</c> if the file is not one.</returns>
	private static MetaTraderExport? FindExport(string path)
	{
		MetaTraderFile? file = MetaTraderFile.Parse(path);
		if (file is null)
			return null;

		using StreamReader reader = File.OpenText(path);
		IReadOnlyList<MetaTraderField>? fields = MetaTraderCsvReader.ReadFields(reader, EighthHeaderlessField);

		return fields is null
			? null
			: new MetaTraderExport(file, fields.Contains(MetaTraderField.Spread));
	}

	/// <summary>
	/// Reads the bars of an export whose time is within the interval, with their times in UTC, and their spreads in the
	/// unit of the prices, from points of the tick size.
	/// </summary>
	private static IEnumerable<BarDto> ReadExport(MetaTraderFile file, TimeInterval interval, ServerClock clock, decimal? tickSize)
	{
		using StreamReader reader = File.OpenText(file.Path);

		foreach (MetaTraderRecord record in MetaTraderCsvReader.ReadRecords(reader, file.Path, EighthHeaderlessField))
		{
			DateTime time = clock.ToUtc(record.Time, file.Path);

			if (!interval.Contains(time))
				continue;

			decimal? spread = record.Spread * tickSize;

			yield return new BarDto(time, record.Open, record.High, record.Low, record.Close, record.TickVolume, record.RealVolume, spread);
		}
	}

	private static BarsResult GetFolderBars(string path, TimeInterval interval, ServerClock clock, decimal? tickSize)
	{
		EnumerationOptions options = new() { RecurseSubdirectories = true };

		List<MetaTraderExport> exports = Directory.EnumerateFiles(path, "*.csv", options)
			.OrderBy(x => Path.GetFileName(x), StringComparer.Ordinal)
			.ThenBy(x => x, StringComparer.Ordinal)
			.Select(FindExport)
			.OfType<MetaTraderExport>()
			.ToList();

		if (exports.Count == 0)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		if (!FindCommonName(exports.Select(x => x.File.Instrument), out string? instrument))
			return BarsResult.NotRead(BarsFailure.SeveralInstruments);

		if (!FindCommonName(exports.Select(x => x.File.Timeframe), out string? timeframe))
			return BarsResult.NotRead(BarsFailure.SeveralTimeframes);

		if (exports.Any(x => x.HasSpreadColumn) && tickSize is null)
			return BarsResult.NotRead(BarsFailure.TickSizeRequired);

		IEnumerable<BarDto> bars = exports
			.SelectMany(x => ReadExport(x.File, interval, clock, tickSize));

		TimeSpan? timeframeDuration = timeframe is null
			? null
			: exports.First(x => x.File.Timeframe == timeframe).File.TimeframeDuration;

		return BarsResult.Success(instrument, timeframeDuration, tickSize, bars);
	}

	/// <summary>
	/// Finds what the names of the exports give alike, such as their instrument: the one the names giving one give, the
	/// names giving none not counting, or none when no name gives one.
	/// </summary>
	/// <param name="names">What the name of each export gives, or <c>null</c> for one giving nothing.</param>
	/// <param name="commonName">The one the names giving one give, or <c>null</c> if no name gives one.</param>
	/// <returns>Whether the names give at most one, rather than several.</returns>
	private static bool FindCommonName(IEnumerable<string?> names, out string? commonName)
	{
		List<string> distinctNames = names
			.OfType<string>()
			.Distinct(StringComparer.Ordinal)
			.ToList();

		commonName = distinctNames.Count == 1 ? distinctNames[0] : null;

		return distinctNames.Count <= 1;
	}

	/// <inheritdoc/>
	public SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars,
		DataConventions conventions)
	{
		if (conventions.Clock is null)
			return SaveBarsResult.NotSaved(SaveBarsFailure.ClockRequired);

		MetaTraderFile? file = MetaTraderFile.Parse(location);
		if (file is null)
			return SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat);

		if (timeframe is not null && file.Timeframe is not null && timeframe != file.TimeframeDuration)
			return SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch);

		if (File.Exists(location) || Directory.Exists(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(location))!);

		// Created new, so that the file deleted when the bars are not saved is the one written here.
		StreamWriter writer = new(location, new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write })
		{
			NewLine = "\r\n"
		};
		bool isSaved = false;

		try
		{
			SaveBarsResult result = WriteExport(writer, bars, new ServerClock(conventions.Clock), conventions.TickSize);
			writer.Dispose();

			isSaved = result is SaveBarsResult.SuccessResult;
			return result;
		}
		finally
		{
			writer.Dispose();

			if (!isSaved)
				File.Delete(location);
		}
	}

	/// <summary>
	/// Writes the header and the lines of an export of MetaTrader 5's shape, with the times of the bars on the clock of
	/// the server and their spreads in whole points of the tick size, or without a column for the spread when no tick
	/// size is given.
	/// </summary>
	private static SaveBarsResult WriteExport(TextWriter writer, IEnumerable<BarDto> bars, ServerClock clock, decimal? tickSize)
	{
		MetaTraderField[] fields = tickSize is null ? FieldsWithoutSpread : FieldsWithSpread;
		MetaTraderCsvWriter.WriteHeader(writer, fields);

		int barCount = 0;

		foreach (BarDto bar in bars)
		{
			DateTime time = clock.FromUtc(bar.Time);

			if (clock.ReadsTwice(time))
				return SaveBarsResult.NotSaved(SaveBarsFailure.AmbiguousTime);

			if (bar.Spread is not null && tickSize is null)
				return SaveBarsResult.NotSaved(SaveBarsFailure.TickSizeRequired);

			long? spread = ToWholePoints(bar.Spread / tickSize);

			MetaTraderRecord record = new(time, bar.Open, bar.High, bar.Low, bar.Close, bar.TickVolume, bar.RealVolume, spread);
			MetaTraderCsvWriter.WriteRecord(writer, record, fields);
			barCount++;
		}

		return SaveBarsResult.Success(barCount);
	}

	/// <summary>
	/// Rounds a number of points to whole points, as MetaTrader counts a spread, a half point being rounded away from
	/// zero.
	/// </summary>
	private static long? ToWholePoints(decimal? points)
	{
		return points is null
			? null
			: (long)decimal.Round(points.Value, MidpointRounding.AwayFromZero);
	}
}