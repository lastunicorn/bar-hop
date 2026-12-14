# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## State of the repository

This is a fresh start of the C# trading backtest application, built in stages. Besides the architecture blueprint (`doc/desired architecture/`), it holds one project per layer:

- `sources/TradingBacktest.Domain`: `Bar` (OHLC), `Position`, `Backtest`, and the strategies in `Strategies/`. A strategy (`IStrategy`) only decides: after each bar, it returns a `BarDecision`, the positions to open (`PositionOpening`, with an optional time limit in bars) and those to close. `Backtest` does the bookkeeping: it carries each decision out at the open of the next bar, closes the positions whose time limit is reached, takes its bars over one or several calls, and closes the remaining positions on request, at the last bar's close. Each strategy is named by its `[Strategy("name")]` attribute, and `StrategyFactory` creates one by its name, ignoring case. `RandomStrategy` uses `Random.Shared` directly: a temporary exception to the domain's purity, to be changed later. There is no port for randomness.
- `sources/TradingBacktest.UseCases`: `RunBacktest`, which creates the strategy named in its input through `StrategyFactory` and, for now, backtests it on 1000 random bars it makes up itself. A port for the bars will replace them. An unknown name is returned as `RunBacktestResult.StrategyNotFound`.
- `sources/TradingBacktest.Presentation`: the UI, as [ConsoleTools.Commando](https://www.nuget.org/packages/ConsoleTools.Commando) commands with their view models and views. Its `backtest --strategy <name>` command runs `RunBacktest` and displays the positions as a table.
- `sources/TradingBacktest.Cli`: the composition root and the executable. It registers the strategies in `StrategyFactory` by reflection.

Sibling folders outside this repo:

- `../trading-backtest-csharp.old` is the previous C# attempt, with its own `CLAUDE.md`. Its conventions are not this repo's.
- `../trading-backtest` is the original Python version.

## Commands

The default SDK is .NET 10 (10.0.116). There is no `global.json` yet. `.slnx` is the XML solution format, so it needs SDK 9.0.200 or later.

```bash
dotnet build TradingBacktest.slnx
dotnet test TradingBacktest.slnx
dotnet run --project sources/TradingBacktest.Cli -- help
dotnet sln TradingBacktest.slnx add sources/<Project>/<Project>.csproj
```

Projects live in `sources/<Project>/`, and every new project must be added to the solution. CI (`.github/workflows/build-master.yml`) restores with `--configfile ./nuget.config`, which allows nuget.org only.

MSBuild settings are shared:

- **`Directory.Build.props`** sets `net10.0`, nullable reference types, implicit usings and the package metadata for every project.
- **`Directory.Packages.props`** holds every package version, through central package management. A `.csproj` lists `<PackageReference Include="..." />` with no version.

No test framework or test runner has been chosen yet, so fill in how to run a single test once the first test project exists.

## Architecture

The blueprint is `doc/desired architecture/`. The language-neutral chapters are at its root, and the C# forms are in `csharp/`. Its links to `typescript/` have no target here. Any change to the blueprint must be recorded, with its reason, in a decision record. None exist yet.

The root namespace is `DustInTheWind.TradingBacktest`.

`TradingBacktest.Cli` is the composition root. It builds an executable named `trading-backtest`. Its `Program.cs` builds the Commando application and registers the commands found in `TradingBacktest.Presentation`, the UI. Adapters and use cases are registered with `.ConfigureServices(...)` on the same builder, which uses the Microsoft DI container. So is the `StrategyFactory`, filled by reflection with every concrete `IStrategy` of the domain's assembly; one without a `StrategyAttribute` stops the application at startup. It also catches unexpected exceptions at the top: Debug builds print the stack trace, Release builds print only the message, and both exit with code 1.

The parts are the domain, ports, adapters, use cases with their shared steps, the UI (any primary adapter, such as a CLI) and the composition root. Source dependencies point only inward:

- **The domain** depends on nothing and is pure: no I/O, clock, randomness, global state or logging. Values such as the current time or a new id come in as arguments.
- **Ports** depend on nothing except, at most, the domain's simple values.
- **Adapters** depend on their own port and their technology only.
- **Use cases** depend on the domain, ports and shared steps.
- **The UI** depends on use cases only. It never calls the domain, a port or an adapter directly.
- **The composition root** is the only code that imports adapters.

The rules that cut across files:

- **The outside world is reached only through ports.** That means files, configuration, environment variables, the clock, randomness and new ids. Each port has a real adapter and a fake, and one contract test suite runs against both. Tests of the rest of the application use the fakes, never mocks of a library.
- **Port DTOs are plain data, never domain entities.** The use case maps between the two with pure functions, so the adapter decides nothing.
- **A use case's input and output are its own types.** Its output is never a mutable entity: in C# that usually means a separate DTO or read model.
- **Expected failures are returned values** named in the application's words. Exceptions are for bugs only. In the domain, an invalid value from the user is returned as an error, while an invalid constructor argument throws `ArgumentException`. Text meant for the user lives only in the UI.
- **A use case never calls another use case.** Logic shared between use cases goes to the domain if it is a business rule. Otherwise it becomes a shared step, but only when it changes for the same reason in every use case that shares it.
- **The dependency rule is checked automatically**, either by `NetArchTest`/`ArchUnitNET` or by one project per layer, port and adapter.

### C# naming and placement

| Thing            | Convention                                                                                                                                                                                                                                                                           |
| ---------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Port             | Namespace and folder `<root>.Ports.<Name>Access`, one port per namespace. It is named after the need, not the technology. The interface and its DTOs live together, and the interface's XML docs state the contract (sync or async, what missing data reads as, ordering, failures) |
| Adapter          | `<root>.Adapters.<Name>Access`, named after its port. The class is named after its technology (`SqlDocumentStore`, `SystemClock`)                                                                                                                                                    |
| Use case         | Folder and namespace `UseCases/<Name>/`, where `<Name>` is a verb and a noun. The class is `<Name>UseCase`, with its ports in a primary constructor and `Execute`/`ExecuteAsync(<Name>Input)`. Its input, outcome, read models and enums are each in their own file in that folder |
| Outcome          | `<Name>Result`: an abstract record with a private constructor and sealed records nested in it. The success is named in the past participle (`Renamed`) and each failure carries `Reason`. With no expected failure, the use case returns its output directly. Callers `switch`, with `default: throw new UnreachableException()` |
| Shared step      | An `internal static class` of static methods that take the ports they need, placed beside the use cases (`UseCases/DocumentSteps.cs`)                                                                                                                                              |
| Composition root | `Program.cs`, which registers adapters and use cases in the Microsoft DI container                                                                                                                                                                                                  |

## Code style

`.editorconfig` governs, and `doc/code-conventions.md` adds the conventions it does not hold, with examples. The ones that matter most:

- Indent with tabs. `.cs` files use CRLF line endings and no final newline.
- Namespaces are file-scoped and match the folder.
- `using` directives go outside the namespace, `System` first.
- Use explicit types, never `var`.
- Braces go on their own line. Leave them out around a body of a single statement on one line; keep them when that statement spans several lines.
- Name the single parameter of a LINQ lambda `x` when it stands for the item being processed.
- Prefer primary constructors.
- Use expression bodies for properties, accessors and lambdas, but not for methods or constructors.
- Put one type per file, named after it. Nested outcome records stay in their parent's file.
- Public types and members carry an XML `<summary>`, as every example in the blueprint does.
