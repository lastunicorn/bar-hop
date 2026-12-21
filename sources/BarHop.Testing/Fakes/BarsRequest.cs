using DustInTheWind.BarHop.Ports.HistoricalDataAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// What <see cref="FakeBarSource"/> was asked for: the bars of a location within an interval.
/// </summary>
/// <param name="Location">The location of the data.</param>
/// <param name="Interval">The interval the bars' times are to be within.</param>
public sealed record BarsRequest(string Location, TimeInterval Interval);