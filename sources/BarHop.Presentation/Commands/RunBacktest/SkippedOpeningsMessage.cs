using System.Diagnostics;
using DustInTheWind.BarHop.UseCases.RunBacktest;

namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The message telling the user which positions the strategy asked for were not opened, since the open of the bar they
/// were to be filled at was past their stop loss or their take profit, written after the table of the positions.
/// </summary>
internal static class SkippedOpeningsMessage
{
	private const string TimeFormat = "yyyy-MM-dd HH:mm";

	/// <summary>
	/// Creates the message, which names each position by its side and the time of the bar it was to be opened on.
	/// </summary>
	/// <param name="skippedOpenings">The positions not opened, one at least.</param>
	public static string Create(IReadOnlyList<SkippedOpeningRow> skippedOpenings)
	{
		IEnumerable<string> names = skippedOpenings
			.Select(x => $"{FormatSide(x.Side)} at {x.Time.ToString(TimeFormat)}");

		string positions = skippedOpenings.Count == 1
			? "1 position was not opened, the open of its bar being past its stop loss or its take profit"
			: $"{skippedOpenings.Count} positions were not opened, the open of their bar being past their stop loss or their take profit";

		return $"{positions}: {string.Join(", ", names)}.";
	}

	private static string FormatSide(PositionSide side)
	{
		return side switch
		{
			PositionSide.Long => "long",
			PositionSide.Short => "short",
			_ => throw new UnreachableException()
		};
	}
}