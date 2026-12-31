namespace DustInTheWind.BarHop.UseCases;

/// <summary>
/// What <see cref="TickSizeSteps.IdentifyTickSize"/> returns: the tick the bars are taken to be quoted in, which each use
/// case puts in its own outcome.
/// </summary>
/// <param name="TickSize">
/// The size of the tick the bars are quoted in: the one stated of the data, or, without one, the one the data reports,
/// or <c>null</c> when it reports none.
/// </param>
/// <param name="OverriddenTickSize">
/// The size of the tick the data reports, which the one stated of it overrides, or <c>null</c> when none is stated, or
/// the data reports none, or reports that one.
/// </param>
internal sealed record TickSizeIdentification(decimal? TickSize, decimal? OverriddenTickSize);