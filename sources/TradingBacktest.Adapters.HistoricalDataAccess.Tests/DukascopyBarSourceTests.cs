using System.Globalization;
using DustInTheWind.TradingBacktest.Ports.HistoricalDataAccess;
using DustInTheWind.TradingBacktest.Testing.Contracts;

namespace DustInTheWind.TradingBacktest.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Runs the contract of the port against <see cref="DukascopyBarSource"/>, with real exports in a temporary directory.
/// </summary>
public sealed class DukascopyBarSourceTests : BarSourceContract, IDisposable
{
	/// <summary>
	/// The name dukascopy-node gives a bid export of one month.
	/// </summary>
	private const string ExportName = "eurusd-m1-bid-2026-01-01-2026-02-01.csv";

	/// <summary>
	/// The header dukascopy-node writes, without volumes.
	/// </summary>
	private const string Header = "timestamp,open,high,low,close";

	private readonly DirectoryInfo directory = Directory.CreateTempSubdirectory("trading-backtest-tests-");

	protected override string MissingLocation => Path.Combine(directory.FullName, "missing");

	protected override IBarSource CreateBarSource()
	{
		return new DukascopyBarSource();
	}

	protected override string Store(IReadOnlyList<BarDto> bars)
	{
		IEnumerable<string> rows = bars.Select(FormatRow);
		return WriteFile(ExportName, [Header, .. rows]);
	}

	private static string FormatRow(BarDto bar)
	{
		long milliseconds = new DateTimeOffset(bar.Time, TimeSpan.Zero).ToUnixTimeMilliseconds();

		return string.Create(CultureInfo.InvariantCulture, $"{milliseconds},{bar.Open},{bar.High},{bar.Low},{bar.Close}");
	}

	private string WriteFile(string fileName, IEnumerable<string> lines)
	{
		string path = Path.Combine(directory.FullName, fileName);
		File.WriteAllLines(path, lines);

		return path;
	}

	protected override string StoreUnknownFormat()
	{
		return WriteFile("notes.txt", ["Not a Dukascopy export."]);
	}

	protected override string StoreMalformed()
	{
		return WriteFile(ExportName, [Header, "2026-01-05 00:00,1.1,1.1,1.1,1.1"]);
	}

	/// <summary>
	/// Deletes the temporary directory and the exports in it.
	/// </summary>
	public void Dispose()
	{
		directory.Delete(true);
	}
}