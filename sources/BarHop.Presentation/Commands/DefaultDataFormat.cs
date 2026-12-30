namespace DustInTheWind.BarHop.Presentation.Commands;

/// <summary>
/// The format the commands read historical data in when the user names none: HistData's, the only one they read before
/// the format could be named, so that the command lines written then still work.
/// </summary>
internal static class DefaultDataFormat
{
	/// <summary>
	/// The name of the format, that of the bar store reading it.
	/// </summary>
	public const string Name = "histdata";
}