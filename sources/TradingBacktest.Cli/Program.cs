using System.Reflection;
using DustInTheWind.ConsoleTools;
using DustInTheWind.ConsoleTools.Commando;
using DustInTheWind.ConsoleTools.Commando.Setup.Microsoft;
using DustInTheWind.TradingBacktest.Domain.Strategies;
using DustInTheWind.TradingBacktest.Presentation.Commands.RunBacktest;
using DustInTheWind.TradingBacktest.UseCases.RunBacktest;
using Microsoft.Extensions.DependencyInjection;

namespace DustInTheWind.TradingBacktest.Cli;

/// <summary>
/// The composition root: the only place that knows which adapter implements each port.
/// </summary>
internal static class Program
{
	private static async Task Main(string[] args)
	{
		Application application = ApplicationBuilder.Create()
			.RegisterCommandsFrom(typeof(RunBacktestCommand).Assembly)
			.ConfigureServices(ConfigureServices)
			.HandleExceptions(HandleUnexpectedException)
			.Build();

		await application.RunAsync(args);
	}

	private static void ConfigureServices(IServiceCollection services)
	{
		services.AddSingleton(CreateStrategyFactory());

		services.AddTransient<RunBacktestUseCase>();
	}

	// Registers every strategy found in the domain's assembly, under the name its StrategyAttribute gives it.
	private static StrategyFactory CreateStrategyFactory()
	{
		StrategyFactory strategyFactory = new();

		IEnumerable<Type> strategyTypes = typeof(IStrategy).Assembly.GetTypes()
			.Where(x => x is { IsClass: true, IsAbstract: false } && x.IsAssignableTo(typeof(IStrategy)));

		foreach (Type strategyType in strategyTypes)
		{
			StrategyAttribute strategyAttribute = strategyType.GetCustomAttribute<StrategyAttribute>()
				?? throw new InvalidOperationException($"The strategy {strategyType.FullName} has no {nameof(StrategyAttribute)}.");

			strategyFactory.Register(strategyAttribute.Name, () => (IStrategy)Activator.CreateInstance(strategyType)!);
		}

		return strategyFactory;
	}

	private static void HandleUnexpectedException(object? sender, UnhandledApplicationExceptionEventArgs e)
	{
#if DEBUG
		CustomConsole.WriteLineError(e.Exception);
#else
		CustomConsole.WriteLineError(e.Exception.Message);
#endif

		Environment.ExitCode = 1;
		e.IsHandled = true;
	}
}