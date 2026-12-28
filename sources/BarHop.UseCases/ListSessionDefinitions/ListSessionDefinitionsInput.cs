namespace DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

/// <summary>
/// The input of <see cref="ListSessionDefinitionsUseCase"/>.
/// </summary>
/// <param name="SessionNames">
/// The names of the sessions to list, case ignored, or none for every known session.
/// </param>
public sealed record ListSessionDefinitionsInput(IReadOnlyList<string> SessionNames);