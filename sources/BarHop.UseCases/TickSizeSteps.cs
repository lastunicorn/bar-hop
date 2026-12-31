namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// Deciding which tick historical data is quoted in, the one stated of it, if any, whatever the one the data reports,
/// or the one the data reports, and the decimals its prices are written with, shared by the use cases that read
/// historical data.
/// </summary>
internal static class TickSizeSteps
{
	/// <summary>
	/// Identifies the tick the bars are quoted in: the one stated of the data, if any, even when the data reports another,
	/// which is then given as overridden, or, without one, the one the data reports, if any.
	/// </summary>
	/// <param name="statedTickSize">The size of the tick stated of the data, or <c>null</c> when none is stated.</param>
	/// <param name="dataTickSize">The size of the tick the data reports, or <c>null</c> when it reports none.</param>
	public static TickSizeIdentification IdentifyTickSize(decimal? statedTickSize, decimal? dataTickSize)
	{
		if (statedTickSize is null)
			return new TickSizeIdentification(dataTickSize, null);

		decimal? overriddenTickSize = dataTickSize == statedTickSize ? null : dataTickSize;

		return new TickSizeIdentification(statedTickSize, overriddenTickSize);
	}

	/// <summary>
	/// Gives the number of decimals the prices quoted in a tick are written with: those of the tick, its trailing zeros
	/// ignored, such as 5 for <c>0.00001</c> or <c>0.000010</c>, or 0 for a tick that is a whole number.
	/// </summary>
	/// <param name="tickSize">The size of the tick, positive, or <c>null</c> when it is not known.</param>
	/// <returns>The number of decimals, or <c>null</c> without a tick.</returns>
	public static int? GetPriceDecimals(decimal? tickSize)
	{
		if (tickSize is not decimal value)
			return null;

		int decimals = 0;

		while (value != decimal.Truncate(value))
		{
			value *= 10;
			decimals++;
		}

		return decimals;
	}
}