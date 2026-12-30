namespace DustInTheWind.BarHop.Presentation.Commands.ExportBars;

/// <summary>
/// The message telling the user how many bars were saved, and where.
/// </summary>
internal static class BarsSavedMessage
{
	/// <summary>
	/// Creates the message, which names the location the bars were saved at.
	/// </summary>
	/// <param name="barCount">The number of bars saved.</param>
	/// <param name="outputLocation">Where the bars were saved, as the user gave it.</param>
	public static string Create(int barCount, string outputLocation)
	{
		return barCount == 1
			? $"1 bar saved to '{outputLocation}'."
			: $"{barCount} bars saved to '{outputLocation}'.";
	}
}