using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Finding the bar store of the format the historical data is in, by the name the request gives it, shared by the use
/// cases that read historical data.
/// </summary>
internal static class BarStoreSteps
{
	/// <summary>
	/// Finds the bar store of the format asked for, ignoring case, before the data is read.
	/// </summary>
	/// <param name="barStoreCatalog">The bar stores, by the names of their formats.</param>
	/// <param name="format">The name of the format.</param>
	/// <returns>
	/// The store, or, when no store has the name, the name with the names of the formats, in the order of the catalog.
	/// </returns>
	public static FindStoreResult FindStore(BarStoreCatalog barStoreCatalog, string format)
	{
		IBarStore? barStore = barStoreCatalog.Find(format);

		return barStore is null
			? FindStoreResult.FormatNotFound(format, barStoreCatalog.Formats)
			: FindStoreResult.Success(barStore);
	}
}