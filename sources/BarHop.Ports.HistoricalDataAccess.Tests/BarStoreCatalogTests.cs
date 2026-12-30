using DustInTheWind.BarHop.Testing.Fakes;

namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess.Tests;

/// <summary>
/// The tests of <see cref="BarStoreCatalog"/>, with fake bar stores.
/// </summary>
public sealed class BarStoreCatalogTests
{
	private readonly FakeBarStore histDataStore = new();
	private readonly FakeBarStore dukascopyStore = new();

	[Fact]
	public void FindsTheStoreOfAFormat()
	{
		BarStoreCatalog catalog = new([new("histdata", histDataStore), new("dukascopy", dukascopyStore)]);

		IBarStore? store = catalog.Find("dukascopy");

		Assert.Same(dukascopyStore, store);
	}

	[Fact]
	public void FindsTheStoreOfAFormatIgnoringCase()
	{
		BarStoreCatalog catalog = new([new("histdata", histDataStore), new("dukascopy", dukascopyStore)]);

		IBarStore? store = catalog.Find("HistData");

		Assert.Same(histDataStore, store);
	}

	[Fact]
	public void FindsNoStoreWhenNoStoreHasTheFormat()
	{
		BarStoreCatalog catalog = new([new("histdata", histDataStore)]);

		IBarStore? store = catalog.Find("metatrader");

		Assert.Null(store);
	}

	[Fact]
	public void ListsTheFormatsInTheOrderTheStoresWereGiven()
	{
		BarStoreCatalog catalog = new([new("histdata", histDataStore), new("dukascopy", dukascopyStore)]);

		Assert.Equal(["histdata", "dukascopy"], catalog.Formats);
	}

	[Fact]
	public void HoldsNoFormatWhenGivenNoStore()
	{
		BarStoreCatalog catalog = new([]);

		Assert.Empty(catalog.Formats);
	}

	[Fact]
	public void ThrowsWhenTwoStoresHaveTheSameFormatIgnoringCase()
	{
		KeyValuePair<string, IBarStore>[] stores = [new("histdata", histDataStore), new("HistData", dukascopyStore)];

		Assert.Throws<ArgumentException>(() => new BarStoreCatalog(stores));
	}

	[Fact]
	public void ThrowsWhenAFormatIsEmpty()
	{
		Assert.Throws<ArgumentException>(() => new BarStoreCatalog([new(" ", histDataStore)]));
	}
}