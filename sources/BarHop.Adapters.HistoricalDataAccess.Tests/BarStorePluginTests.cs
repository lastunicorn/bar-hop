using DustInTheWind.Switchboard;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.MetaTrader;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Tests;

/// <summary>
/// Checks that the bar stores the Cli loads from bar-stores/ are plug-ins, named after their formats, the names the
/// Cli and the users choose them by.
/// </summary>
public sealed class BarStorePluginTests
{
	[Fact]
	public void NamesEachBarStoreAfterItsFormat()
	{
		PluginFactory<IBarStore> barStoreFactory = new([typeof(DukascopyBarStore), typeof(HistDataBarStore), typeof(MetaTraderBarStore)]);

		Assert.Equal(["dukascopy", "histdata", "metatrader"], barStoreFactory.Names);
	}

	[Fact]
	public void CreatesTheBarStoreOfAFormatByItsName()
	{
		PluginFactory<IBarStore> barStoreFactory = new([typeof(DukascopyBarStore), typeof(HistDataBarStore), typeof(MetaTraderBarStore)]);

		IBarStore? barStore = barStoreFactory.Create("HistData");

		Assert.IsType<HistDataBarStore>(barStore);
	}
}