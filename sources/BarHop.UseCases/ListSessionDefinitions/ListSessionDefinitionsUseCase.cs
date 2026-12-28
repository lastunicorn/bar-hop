using System.Diagnostics;
using DustInTheWind.BarHop.Domain.Sessions;

namespace DustInTheWind.BarHop.UseCases.ListSessionDefinitions;

/// <summary>
/// Lists the known trading sessions by the hours they are defined by: the time of day each one starts and ends at, on
/// the clock of its own time zone, whatever the day.
/// </summary>
public sealed class ListSessionDefinitionsUseCase
{
	/// <summary>
	/// Lists the sessions named in the input, or every known session when it names none, in the order the known sessions
	/// are kept in: the Asian ones, the European ones, then the American ones.
	/// </summary>
	public ListSessionDefinitionsResult Execute(ListSessionDefinitionsInput input)
	{
		switch (SessionSteps.SelectSessions(input.SessionNames))
		{
			case SelectSessionsResult.SuccessResult success:
				List<SessionDefinitionRow> rows = success.Sessions
					.Select(ToSessionDefinitionRow)
					.ToList();

				return ListSessionDefinitionsResult.Success(rows);

			case SelectSessionsResult.SessionNotFoundResult sessionNotFound:
				return ListSessionDefinitionsResult.SessionNotFound(sessionNotFound.UnknownSessionNames,
					sessionNotFound.KnownSessionNames);

			default:
				throw new UnreachableException();
		}
	}

	private static SessionDefinitionRow ToSessionDefinitionRow(TradingSession session)
	{
		return new SessionDefinitionRow(session.Name, session.Start.Time, session.Start.TimeZone.Id, session.End.Time,
			session.End.TimeZone.Id);
	}
}