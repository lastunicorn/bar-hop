using DustInTheWind.BarHop.Ports.ClockAccess;

namespace DustInTheWind.BarHop.Testing.Fakes;

/// <summary>
/// A stopped <see cref="IClock"/>, which gives the time it is created with at each read. The contract tests of the port
/// keep it honest.
/// </summary>
/// <param name="utcNow">The time the clock gives, in UTC.</param>
/// <exception cref="ArgumentException">The time is not in UTC.</exception>
public sealed class FakeClock(DateTime utcNow) : IClock
{
	/// <inheritdoc/>
	public DateTime UtcNow { get; } = utcNow.Kind == DateTimeKind.Utc
		? utcNow
		: throw new ArgumentException("The time of the clock must be in UTC.", nameof(utcNow));
}