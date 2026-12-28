namespace DustInTheWind.BarHop.Ports.ClockAccess;

/// <summary>
/// The current time, which the application reads through this port only, so that its tests choose it.
/// </summary>
public interface IClock
{
	/// <summary>
	/// The current instant, in UTC: its <see cref="DateTime.Kind"/> is <see cref="DateTimeKind.Utc"/>, so that it says
	/// nothing of the machine's time zone. It is read synchronously, at each call, and never fails.
	/// </summary>
	DateTime UtcNow { get; }
}