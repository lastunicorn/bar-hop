using DustInTheWind.BarHop.Formats.MetaTraderCsv;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;

/// <summary>
/// The bars of HistData's downloads in MetaTrader's format: those of one download, or those of every download under a
/// folder, searched recursively. A download holds the one-minute bars of one instrument over a year or a month, one per
/// line, in the format of MetaTrader's exports, without a header:
/// <c>2025.01.01,17:00,1.035030,1.035140,1.035030,1.035140,0</c>. Its last column, a volume, is always 0, so it is
/// ignored, and there is no spread: the bars have no volumes and no spread.
/// </summary>
/// <remarks>
/// <para>
/// The times of the bars are given in UTC. A download writes them on HistData's clock, which it does not record: New
/// York's until 2019, and London's minus 5 hours from then on, which is New York's in most weeks, but an hour behind it
/// in those where the American and the European dates of daylight saving time disagree. A time the clock skips or reads
/// twice, when daylight saving time starts or ends, is malformed: the FX market is closed then.
/// </para>
/// <para>
/// The location of the data is the path of the download or of the folder. The downloads of a folder are read one after
/// the other, by instrument, timeframe and start, which is calendar order for the downloads of one instrument. Their
/// names are checked at once, while their lines are read as the bars are enumerated, in file order, as stored: the
/// source's anomalies, such as missing hours, reach the caller. The report of the gaps of a download, beside it, is not
/// read.
/// </para>
/// <para>
/// Only the bars whose time is within the interval asked for are given. A download whose period, as its name gives it on
/// HistData's clock, does not overlap the interval is skipped, unread: a download holds the bars of its period only.
/// Those of the other downloads are read whole, since nothing promises that their lines are in order.
/// </para>
/// </remarks>
public sealed class HistDataBarSource : IBarSource
{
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
		HistDataFile? file = HistDataFile.Parse(path);
		if (file is null)
			return BarsResult.NotRead(BarsFailure.UnknownFormat);

		IEnumerable<BarDto> bars = file.Overlaps(interval)
			? ReadDownload(file, interval)
			: [];

		return BarsResult.Success(bars);
	}

	/// <summary>
	/// Reads the bars of a download whose time is within the interval, with their times in UTC, and without the volume
	/// of its last column.
	/// </summary>
	private static IEnumerable<BarDto> ReadDownload(HistDataFile file, TimeInterval interval)
	{
		using StreamReader reader = File.OpenText(file.Path);

		foreach (MetaTraderRecord record in MetaTraderCsvReader.ReadRecords(reader, file.Path))
		{
			DateTime time = HistDataClock.ToUtc(record.Time, file.Path);

			if (!interval.Contains(time))
				continue;

			yield return new BarDto(time, record.Open, record.High, record.Low, record.Close, null, null, null);
		}
	}

	private static BarsResult GetFolderBars(string path, TimeInterval interval)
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

		IEnumerable<BarDto> bars = files
			.Where(x => x.Overlaps(interval))
			.SelectMany(x => ReadDownload(x, interval));

		return BarsResult.Success(bars);
	}
}