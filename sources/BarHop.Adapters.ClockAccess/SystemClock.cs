using DustInTheWind.BarHop.Ports.ClockAccess;

namespace DustInTheWind.BarHop.Adapters.ClockAccess;

/// <summary>
/// The time of the system clock.
/// </summary>
public sealed class SystemClock : IClock
{
	/// <inheritdoc/>
	public DateTime UtcNow => DateTime.UtcNow;
}