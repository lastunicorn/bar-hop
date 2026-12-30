using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// What <see cref="FakeBarStore"/> was asked for: the bars of a location within an interval, read with conventions.
/// </summary>
/// <param name="Location">The location of the data.</param>
/// <param name="Interval">The interval the bars' times are to be within.</param>
/// <param name="Conventions">How the data writes what its format does not record, such as the clock of its times.</param>
public sealed record BarsRequest(string Location, TimeInterval Interval, DataConventions Conventions)
{
	/// <summary>
	/// Creates the request of the bars of a location within an interval, read with the format's own conventions.
	/// </summary>
	/// <param name="location">The location of the data.</param>
	/// <param name="interval">The interval the bars' times are to be within.</param>
	public BarsRequest(string location, TimeInterval interval)
		: this(location, interval, DataConventions.None)
	{
	}
}