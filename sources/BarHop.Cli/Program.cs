using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Output;
using DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;
using DustInTheWind.Switchboard;
using DustInTheWind.Switchboard.Setup.Microsoft;
using DustInTheWind.BarHop.Adapters.ClockAccess;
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

	/// <summary>
	/// The name of the bar store every command reads its data with, until a command names the format of its data.
	/// </summary>
	private const string DefaultBarStoreName = "histdata";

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
		// The strategies and the bar stores are plug-ins, which the build copies beside the executable, each kind into a
		// directory of its own.
		services.AddPlugins<IStrategy>(options => options.Directory = "strategies");
		services.AddPlugins<IBarStore>(options => options.Directory = "bar-stores");

		services.AddSingleton<IBarStore>(CreateDefaultBarStore);
		services.AddSingleton<IClock, SystemClock>();

		services.AddTransient<RunBacktestUseCase>();
		services.AddTransient<ListBarsUseCase>();
		services.AddTransient<ExportBarsUseCase>();
		services.AddTransient<ListSessionsUseCase>();
		services.AddTransient<ListSessionDefinitionsUseCase>();
		services.AddTransient<ListSessionBarsUseCase>();
		services.AddTransient<ListSymbolsUseCase>();
	}

	// Found when a command first needs it, so that the commands reading no bars run without it.
	private static IBarStore CreateDefaultBarStore(IServiceProvider serviceProvider)
	{
		PluginFactory<IBarStore> barStoreFactory = serviceProvider.GetRequiredService<PluginFactory<IBarStore>>();

		return barStoreFactory.Create(DefaultBarStoreName)
			?? throw new InvalidOperationException($"No bar store is named {DefaultBarStoreName} in bar-stores/.");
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