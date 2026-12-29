using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;
using DustInTheWind.Switchboard.Setup.Microsoft;
using DustInTheWind.BarHop.Adapters.ClockAccess;
using DustInTheWind.BarHop.Adapters.HistoricalDataAccess.HistData;
using DustInTheWind.BarHop.Domain.Strategies;
using DustInTheWind.BarHop.Ports.ClockAccess;
using DustInTheWind.BarHop.Ports.HistoricalDataAccess;
using DustInTheWind.BarHop.Presentation.Commands.RunBacktest;
using DustInTheWind.BarHop.UseCases.ExportBars;
using DustInTheWind.BarHop.UseCases.ListBars;
using DustInTheWind.BarHop.UseCases.ListSessionBars;
using DustInTheWind.BarHop.UseCases.ListSessionDefinitions;
using DustInTheWind.BarHop.UseCases.ListSessions;
using DustInTheWind.BarHop.UseCases.ListSymbols;
using DustInTheWind.BarHop.UseCases.RunBacktest;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.BarHop.Cli;

/// <summary>
/// The composition root: the only place that knows which adapter implements each port.
/// </summary>
internal static class Program
{
	private static readonly IConsoleOutput ConsoleOutput = new SystemConsoleOutput();

	private static async Task<int> Main(string[] args)
	{
		// RunAsync builds the application under HandleExceptions too: strategies that fail to load reach it.
		return await ApplicationBuilder.Create()
			.RegisterCommandsFrom(typeof(RunBacktestCommand).Assembly)
			.ConfigureServices(ConfigureServices)
			.HandleUnknownArguments(UnknownArgumentHandling.Error)
			.UseConsoleOutput(ConsoleOutput)
			.HandleExceptions(HandleUnexpectedException)
			.RunAsync(args);
	}

	private static void ConfigureServices(IServiceCollection services)
	{
		// The strategies are plug-ins, which the build copies into plugins/, beside the executable.
		services.AddPlugins<IStrategy>(options => options.Directory = "plugins");

		services.AddSingleton<IBarStore, HistDataBarStore>();
		services.AddSingleton<IClock, SystemClock>();

		services.AddTransient<RunBacktestUseCase>();
		services.AddTransient<ListBarsUseCase>();
		services.AddTransient<ExportBarsUseCase>();
		services.AddTransient<ListSessionsUseCase>();
		services.AddTransient<ListSessionDefinitionsUseCase>();
		services.AddTransient<ListSessionBarsUseCase>();
		services.AddTransient<ListSymbolsUseCase>();
	}

	private static void HandleUnexpectedException(object? sender, UnhandledApplicationExceptionEventArgs e)
	{
		// Commando writes the message to stderr, and exits with code 1. Debug builds write the stack trace instead.
#if DEBUG
		ConsoleOutput.Error.WriteLine(e.Exception.ToString(), CustomConsole.ErrorColor);
		e.IsHandled = true;
#endif
	}
}