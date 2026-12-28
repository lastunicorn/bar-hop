using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;
using DustInTheWind.BarHop.UseCases.ListSessions;

namespace DustInTheWind.BarHop.Presentation.Commands.ListSessions;

/// <summary>
/// The <c>sessions</c> command: displays the trading sessions by the hours they are defined by, or, given a day, a date or
/// yesterday, today or tomorrow, those starting on that day, with the instants they start and end at, on the clock of a
/// time zone.
/// </summary>
[NamedCommand(Name, Description = "Displays the trading sessions, or those starting on a day: a date, yesterday, today or tomorrow.")]
public sealed class ListSessionsCommand(ListSessionsUseCase listSessions, ListSessionDefinitionsUseCase listSessionDefinitions)
	: IConsoleCommand<IHasExitCode>
{
	private const string Name = "sessions";

	/// <summary>
	/// The day the sessions start on, or <c>null</c> for a day counted from today, when <see cref="Yesterday"/>,
	/// <see cref="Today"/> or <see cref="Tomorrow"/> is set, or to display them by the hours they are defined by.
	/// </summary>
	[NamedParameter("date", ShortName = 'd', IsMandatory = false,
		Description = "The day the sessions start on, as yyyy-MM-dd, on the clock of each session. Without it, --yesterday, --today or --tomorrow, the sessions are displayed by the hours they are defined by, on the clock of their own time zones.")]
	public DateOnly? Date { get; set; }

	/// <summary>
	/// Whether the sessions start yesterday, the day before <see cref="Today"/>'s.
	/// </summary>
	[NamedParameter("yesterday", IsMandatory = false,
		Description = "Displays the sessions starting yesterday, the day before --today's.")]
	public bool Yesterday { get; set; }

	/// <summary>
	/// Whether the sessions start today, instead of on <see cref="Date"/>: the day it is on the clock of the time zone the
	/// instants are displayed on.
	/// </summary>
	[NamedParameter("today", IsMandatory = false,
		Description = "Displays the sessions starting today, as --date does for the day it is now on the clock of the time zone given by --timezone, UTC by default.")]
	public bool Today { get; set; }

	/// <summary>
	/// Whether the sessions start tomorrow, the day after <see cref="Today"/>'s.
	/// </summary>
	[NamedParameter("tomorrow", IsMandatory = false,
		Description = "Displays the sessions starting tomorrow, the day after --today's.")]
	public bool Tomorrow { get; set; }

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
		Description = "The time zone to display the start and the end of the sessions in, on the day given by --date, --yesterday, --today or --tomorrow, one of which it needs, case ignored: by its IANA id, such as Europe/Bucharest or America/New_York, or as a fixed offset from UTC, such as UTC+2 or UTC-05:30, which does not follow daylight saving time. UTC by default.")]
	public string? TimeZone { get; set; }

	/// <summary>
	/// Lists the sessions on the day given, a date or yesterday, today or tomorrow, or by the hours they are defined by when
	/// no day is.
	/// </summary>
	/// <returns>
	/// A <see cref="ListSessionsViewModel"/> or a <see cref="ListSessionDefinitionsViewModel"/>, each displayed by its own
	/// view, since Commando picks the views by the type of the view model returned.
	/// </returns>
	/// <exception cref="OptionsExcludeEachOtherException">Several days are given.</exception>
	/// <exception cref="OptionNeedsOptionException">A time zone is given without a day.</exception>
	public Task<IHasExitCode> Execute()
	{
		List<string> dayOptionNames = GetDayOptionNames();

		if (dayOptionNames.Count > 1)
			throw new OptionsExcludeEachOtherException(Name, dayOptionNames);

		bool isOnADay = dayOptionNames.Count == 1;

		// The hours a session is defined by are on the clock of its own time zone. On the clock of another, they depend on
		// the day, through daylight saving time.
		if (!isOnADay && TimeZone is not null)
			throw new OptionNeedsOptionException(Name, "--timezone", "--date", "--yesterday", "--today", "--tomorrow");

		IHasExitCode viewModel = isOnADay
			? ListSessions(GetStartDay())
			: ListSessionDefinitions();

		return Task.FromResult(viewModel);
	}

	/// <summary>
	/// The names of the options given that say which day the sessions start on, in the order of the help.
	/// </summary>
	private List<string> GetDayOptionNames()
	{
		List<string> optionNames = [];

		if (Date is not null)
			optionNames.Add("--date");

		if (Yesterday)
			optionNames.Add("--yesterday");

		if (Today)
			optionNames.Add("--today");

		if (Tomorrow)
			optionNames.Add("--tomorrow");

		return optionNames;
	}

	/// <summary>
	/// The day given by the one option of the day that is given.
	/// </summary>
	private StartDay GetStartDay()
	{
		if (Date is not null)
			return StartDay.OnDate(Date.Value);

		if (Yesterday)
			return StartDay.FromToday(-1);

		if (Tomorrow)
			return StartDay.FromToday(1);

		return StartDay.FromToday(0);
	}

	private ListSessionsViewModel ListSessions(StartDay day)
	{
		ListSessionsInput input = new(day, SessionNames, TimeZone);
		ListSessionsResult result = listSessions.Execute(input);

		return new ListSessionsViewModel(result);
	}

	private ListSessionDefinitionsViewModel ListSessionDefinitions()
	{
		ListSessionDefinitionsInput input = new(SessionNames);
		ListSessionDefinitionsResult result = listSessionDefinitions.Execute(input);

		return new ListSessionDefinitionsViewModel(result);
	}
}