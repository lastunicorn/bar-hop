namespace DustInTheWind.BarHop.Domain.Tests.BacktestTests;

/// <summary>
/// Creates the one-minute bars of the tests, without volumes or spread, on the morning of 2026-01-05, each one named by
/// the minute it starts at.
/// </summary>
internal static class TestBar
{
	/// <summary>
	/// The time of the bar at minute 0.
	/// </summary>
	private static readonly DateTime Start = new(2026, 1, 5, 0, 0, 0);

	/// <summary>
	/// Creates the bar starting at a minute.
	/// </summary>
	public static Bar At(int minute, decimal open, decimal high, decimal low, decimal close)
	{
		return new Bar(Time(minute), open, high, low, close, null, null, null);
	}

	/// <summary>
	/// The time of the bar starting at a minute.
	/// </summary>
	public static DateTime Time(int minute)
	{
		return Start.AddMinutes(minute);
	}
}