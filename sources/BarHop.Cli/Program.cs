using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;
using DustInTheWind.Switchboard.Setup.Microsoft;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.Dukascopy;
using DustInTheWind.BarHop.Domain.Strategies;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Presentation.Commands.RunBacktest;
using DustInTheWind.BarHop.UseCases.ListBars;
using DustInTheWind.BarHop.UseCases.ListSessions;
using DustInTheWind.BarHop.UseCases.RunBacktest;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.BarHop.Cli;

/// <summary>
/// The composition root: the only place that knows which adapter implements each port.
/// </summary>
internal static class Program
{
	private static async Task Main(string[] args)
	{
		try
		{
			Application application = ApplicationBuilder.Create()
				.RegisterCommandsFrom(typeof(RunBacktestCommand).Assembly)
				.ConfigureServices(ConfigureServices)
				.HandleExceptions(HandleUnexpectedException)
				.Build();

			await application.RunAsync(args);
		}
		catch (Exception exception)
		{
			// ConfigureServices runs at once, outside HandleExceptions: strategies that fail to load land here.
			ReportUnexpectedException(exception);
		}
	}

	private static void ConfigureServices(IServiceCollection services)
	{
		// The strategies are plug-ins, which the build copies into plugins/, beside the executable.
		services.AddPlugins<IStrategy>(options => options.Directory = "plugins");

		services.AddSingleton<IBarSource, DukascopyBarSource>();

		services.AddTransient<RunBacktestUseCase>();
		services.AddTransient<ListBarsUseCase>();
		services.AddTransient<ListSessionsUseCase>();
	}

	private static void HandleUnexpectedException(object? sender, UnhandledApplicationExceptionEventArgs e)
	{
		ReportUnexpectedException(e.Exception);
		e.IsHandled = true;
	}

	private static void ReportUnexpectedException(Exception exception)
	{
#if DEBUG
		CustomConsole.WriteLineError(exception);
#else
		CustomConsole.WriteLineError(exception.Message);
#endif

		Environment.ExitCode = 1;
	}
}