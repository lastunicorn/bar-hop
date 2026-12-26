namespace DustInTheWind.BarHop.Ports.HistoricalDataAccess;

/// <summary>
/// What <see cref="IBarSource.SaveBars"/> returns: one of the records nested in it.
/// </summary>
public abstract record SaveBarsResult
{
	private SaveBarsResult()
	{
	}

	/// <summary>
	/// The bars were saved.
	/// </summary>
	/// <param name="BarCount">The number of bars saved.</param>
	public sealed record SuccessResult(int BarCount) : SaveBarsResult;

	/// <summary>
	/// Creates the outcome of bars that were saved: a <see cref="SuccessResult"/>.
	/// </summary>
	/// <param name="barCount">The number of bars saved.</param>
	public static SaveBarsResult Success(int barCount)
	{
		return new SuccessResult(barCount);
	}

	/// <summary>
	/// The bars could not be saved, and nothing was left at the location.
	/// </summary>
	/// <param name="Reason">Why.</param>
	public sealed record NotSavedResult(SaveBarsFailure Reason) : SaveBarsResult;

	/// <summary>
	/// Creates the outcome of bars that could not be saved: a <see cref="NotSavedResult"/>.
	/// </summary>
	/// <param name="reason">Why.</param>
	public static SaveBarsResult NotSaved(SaveBarsFailure reason)
	{
		return new NotSavedResult(reason);
	}
}