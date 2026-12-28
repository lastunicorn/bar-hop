using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The <c>sessions</c> command: displays the trading sessions by the hours they are defined by, or, given a day, those
/// starting on that day, with the instants they start and end at, on the clock of a time zone.
/// </summary>
[NamedCommand(Name, Description = "Displays the trading sessions, or those starting on a day.")]
public sealed class ListSessionsCommand(ListSessionsUseCase listSessions, ListSessionDefinitionsUseCase listSessionDefinitions)
	: IConsoleCommand<IHasExitCode>
{
	private const string Name = "sessions";

	/// <summary>
	/// The day the sessions start on, or <c>null</c> to display them by the hours they are defined by.
	/// </summary>
	[NamedParameter("date", ShortName = 'd', IsMandatory = false,
		Description = "The day the sessions start on, as yyyy-MM-dd, on the clock of each session. Without it, the sessions are displayed by the hours they are defined by, on the clock of their own time zones.")]
	public DateOnly? Date { get; set; }

	/// <summary>
	/// The names of the sessions to display, or none for every known session.
	/// </summary>
	[NamedParameter("sessions", ShortName = 's', IsMandatory = false,
		Description = "The names of the sessions, separated by commas, such as \"London,New York\". All of them by default.")]
	public List<string> SessionNames { get; set; } = [];

	/// <summary>
	/// The id of the time zone to display the instants on the clock of, or <c>null</c> for UTC.
	/// </summary>
	[NamedParameter("timezone", ShortName = 't', IsMandatory = false,
		Description = "The time zone to display the start and the end of the sessions in, on the day given by --date, which it needs, case ignored: by its IANA id, such as Europe/Bucharest or America/New_York, or as a fixed offset from UTC, such as UTC+2 or UTC-05:30, which does not follow daylight saving time. UTC by default.")]
	public string? TimeZone { get; set; }

	/// <summary>
	/// Lists the sessions on the day given, or by the hours they are defined by when no day is.
	/// </summary>
	/// <returns>
	/// A <see cref="ListSessionsViewModel"/> or a <see cref="ListSessionDefinitionsViewModel"/>, each displayed by its own
	/// view, since Commando picks the views by the type of the view model returned.
	/// </returns>
	/// <exception cref="OptionNeedsOptionException">A time zone is given without a day.</exception>
	public Task<IHasExitCode> Execute()
	{
		// The hours a session is defined by are on the clock of its own time zone. On the clock of another, they depend on
		// the day, through daylight saving time.
		if (Date is null && TimeZone is not null)
			throw new OptionNeedsOptionException(Name, "--timezone", "--date");

		IHasExitCode viewModel = Date is null
			? ListSessionDefinitions()
			: ListSessions(Date.Value);

		return Task.FromResult(viewModel);
	}

	private ListSessionDefinitionsViewModel ListSessionDefinitions()
	{
		ListSessionDefinitionsInput input = new(SessionNames);
		ListSessionDefinitionsResult result = listSessionDefinitions.Execute(input);

		return new ListSessionDefinitionsViewModel(result);
	}

	private ListSessionsViewModel ListSessions(DateOnly date)
	{
		ListSessionsInput input = new(date, SessionNames, TimeZone);
		ListSessionsResult result = listSessions.Execute(input);

		return new ListSessionsViewModel(result);
	}
}