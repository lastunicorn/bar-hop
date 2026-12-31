using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Formats.MetaTraderCsv;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The bars of HistData's downloads in MetaTrader's format: those of one download, or those of every download under a
/// folder, searched recursively. A download holds the one-minute bars of one instrument over a year or a month, one per
/// line, in the format of MetaTrader's exports, without a header:
/// <c>2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0</c>. Its last column, a volume, is always 0, so it is
/// ignored, and there is no spread: the bars have no volumes and no spread. The tick the prices are quoted in is
/// HistData's tick of the instrument, which <see cref="HistDataTickSizes"/> holds, not the one their six decimals
/// suggest, whatever the tick size of the conventions, which is given for an instrument whose tick it does not hold.
/// </summary>
/// <remarks>
/// <para>
/// The times of the bars are given in UTC. A download writes them on HistData's clock, which it does not record: New
/// York's until 2019, and London's minus 5 hours from then on, which is New York's in most weeks, but an hour behind it
/// in those where the American and the European dates of daylight saving time disagree. Data written on another clock,
/// as a broker's exports in HistData's format are, is read and saved on the clock its conventions name instead, any
/// time zone, the period of each download being on that clock too. A time the clock skips or reads twice, when daylight
/// saving time starts or ends, is malformed: the FX market is closed then.
/// </para>
/// <para>
/// The location of the data is the path of the download or of the folder. The instrument of the data is the one the
/// names of the downloads give, such as <c>EURUSD</c>, and a folder holding the downloads of several instruments is not
/// read, whatever the interval. So is the timeframe of the data, the length of its bars, <c>M1</c> being one minute,
/// and a folder holding the downloads of several timeframes is not read either, while a timeframe without a fixed
/// length, such as <c>MN1</c>, gives none. The downloads of a folder are read one after the other, by timeframe and
/// start, which is calendar order. Their names are checked at once, while their lines are read as the bars are enumerated, in file
/// order, as stored: the source's anomalies, such as missing hours, reach the caller. The report of the gaps of a
/// download, beside it, is not read.
/// </para>
/// <para>
/// Only the bars whose time is within the interval asked for are given. A download whose period, as its name gives it on
/// HistData's clock, does not overlap the interval is skipped, unread: a download holds the bars of its period only.
/// Those of the other downloads are read whole, since nothing promises that their lines are in order.
/// </para>
/// <para>
/// Bars are saved as a download, at a path named as HistData names its downloads, so that they are read back, its
/// lines written through <see cref="MetaTraderCsvWriter"/>, with their times on the clock of the data and a volume of 0,
/// without their volumes and their spreads. The timeframe of the name must be that of the bars, when it is given, which
/// a name without a fixed length, such as <c>MN1</c>, never is. Each bar must start within the period the name gives,
/// and at a time the clock reads once, which a bar starting at midnight UTC on the last Sunday of October, from 2019,
/// does not.
/// </para>
/// </remarks>
[Plugin("histdata")]
public sealed class HistDataBarStore : IBarStore
{
	/// <inheritdoc/>
	public BarsResult GetBars(string location, TimeInterval interval, DataConventions conventions)
	{
		IDownloadClock clock = CreateClock(conventions);

		if (File.Exists(location))
			return GetFileBars(location, interval, clock, conventions.TickSize);

		if (Directory.Exists(location))
			return GetFolderBars(location, interval, clock, conventions.TickSize);

		return BarsResult.NotRead(BarsFailure.NotFound);
	}

	/// <summary>
	/// The clock the conventions name, or HistData's own without one.
	/// </summary>
	private static IDownloadClock CreateClock(DataConventions conventions)
	{
		return conventions.Clock is null
			? HistDataClock.Instance
			: new TimeZoneClock(conventions.Clock);
	}

	private static BarsResult GetFileBars(string path, TimeInterval interval, IDownloadClock clock, decimal? statedTickSize)
	{
		HistDataFile? file = HistDataFile.Parse(path);
		if (file is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		IEnumerable<BarDto> bars = file.Overlaps(interval, clock)
			? ReadDownload(file, interval, clock)
			: [];

		decimal? tickSize = HistDataTickSizes.Find(file.Instrument) ?? statedTickSize;

		return BarsResult.Success(file.Instrument, file.TimeframeDuration, tickSize, bars);
	}

	/// <summary>
	/// Reads the bars of a download whose time is within the interval, with their times in UTC, and without the volume
	/// of its last column.
	/// </summary>
	private static IEnumerable<BarDto> ReadDownload(HistDataFile file, TimeInterval interval, IDownloadClock clock)
	{
		using StreamReader reader = File.OpenText(file.Path);

		foreach (MetaTraderRecord record in MetaTraderCsvReader.ReadRecords(reader, file.Path))
		{
			DateTime time = clock.ToUtc(record.Time, file.Path);

			if (!interval.Contains(time))
				continue;

			yield return new BarDto(time, record.Open, record.High, record.Low, record.Close, null, null, null);
		}
	}

	private static BarsResult GetFolderBars(string path, TimeInterval interval, IDownloadClock clock, decimal? statedTickSize)
	{
		EnumerationOptions options = new() { RecurseSubdirectories = true };

		List<HistDataFile> files = Directory.EnumerateFiles(path, "*.csv", options)
			.Select(HistDataFile.Parse)
			.OfType<HistDataFile>()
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
			.Where(x => x.Overlaps(interval, clock))
			.SelectMany(x => ReadDownload(x, interval, clock));

		decimal? tickSize = HistDataTickSizes.Find(instruments[0]) ?? statedTickSize;

		return BarsResult.Success(instruments[0], files[0].TimeframeDuration, tickSize, bars);
	}

	/// <inheritdoc/>
	public SaveBarsResult SaveBars(string location, TimeSpan? timeframe, IEnumerable<BarDto> bars,
		DataConventions conventions)
	{
		HistDataFile? file = HistDataFile.Parse(location);
		if (file is null)
			return SaveBarsResult.NotSaved(SaveBarsFailure.UnknownFormat);

		if (timeframe is not null && timeframe != file.TimeframeDuration)
			return SaveBarsResult.NotSaved(SaveBarsFailure.TimeframeMismatch);

		if (File.Exists(location) || Directory.Exists(location))
			return SaveBarsResult.NotSaved(SaveBarsFailure.AlreadyExists);

		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(location))!);

		// Created new, so that the file deleted when the bars are not saved is the one written here.
		StreamWriter writer = new(location, new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write })
		{
			NewLine = "\n"
		};
		bool isSaved = false;

		try
		{
			SaveBarsResult result = WriteDownload(writer, file, bars, CreateClock(conventions));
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
	/// Writes the lines of a download, with the times of the bars on the clock of the data, the volume of its last column
	/// at 0 and its lines ended by a line feed, as HistData's downloads have them.
	/// </summary>
	private static SaveBarsResult WriteDownload(TextWriter writer, HistDataFile file, IEnumerable<BarDto> bars,
		IDownloadClock clock)
	{
		int barCount = 0;

		foreach (BarDto bar in bars)
		{
			DateTime time = clock.FromUtc(bar.Time);

			if (!file.IsWithinPeriod(time))
				return SaveBarsResult.NotSaved(SaveBarsFailure.BarOutsidePeriod);

			if (clock.ReadsTwice(time))
				return SaveBarsResult.NotSaved(SaveBarsFailure.AmbiguousTime);

			MetaTraderRecord record = new(time, bar.Open, bar.High, bar.Low, bar.Close, 0, null, null);
			MetaTraderCsvWriter.WriteRecord(writer, record);
			barCount++;
		}

		return SaveBarsResult.Success(barCount);
	}
}