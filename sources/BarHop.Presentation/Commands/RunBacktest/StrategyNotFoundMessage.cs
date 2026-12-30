namespace DustInTheWind.BarHop.Presentation.Commands.RunBacktest;

/// <summary>
/// The message telling the user that a strategy asked for is the name of no strategy.
/// </summary>
internal static class StrategyNotFoundMessage
{
	/// <summary>
	/// Creates the message, which lists the strategies there are.
	/// </summary>
	/// <param name="strategyName">The name of the strategy asked for, as it was given.</param>
	/// <param name="knownStrategyNames">The names of the strategies there are.</param>
	public static string Create(string strategyName, IReadOnlyList<string> knownStrategyNames)
	{
		string knownStrategies = knownStrategyNames.Count switch
		{
			0 => "No strategies are available.",
			1 => $"The only strategy is: {knownStrategyNames[0]}.",
			_ => $"The strategies are: {string.Join(", ", knownStrategyNames)}."
		};

		return $"There is no strategy named '{strategyName}'. {knownStrategies}";
	}
}