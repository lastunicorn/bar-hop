# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## State of the repository

This is a fresh start of the C# trading backtest application, built in stages. Besides the architecture blueprint (`doc/desired architecture/`) and its decision records (`doc/decisions/`), it holds one project per layer, port and adapter, and the strategies:

- `sources/TradingBacktest.Domain`: `Bar` (OHLC, with its tick volume, its real volume and its spread, each `null` when the data does not record it), `Position`, `Backtest`, and in `Strategies/` the contract a strategy implements. A strategy (`IStrategy`) only decides: after each bar, it returns a `BarDecision`, the positions to open (`PositionOpening`, with an optional time limit in bars) and those to close. `Backtest` does the bookkeeping: it carries each decision out at the open of the next bar, closes the positions whose time limit is reached, takes its bars over one or several calls, and closes the remaining positions on request, at the last bar's close. In `Sessions/`, a `TradingSession` is the part of each day a session runs, from a `ZonedTime` to another, a time of day on the clock of a time zone, so that daylight saving time is resolved for each day. `GetPeriodStartingOn(date)` gives its `TradingSessionPeriod`, the instants it starts and ends at in UTC, on the day it starts on, a date on the clock of its start's zone; it ends at the first end after its start, the next day when it runs past midnight. `KnownTradingSessions` holds the sessions of the Python version's `trading_session.py`, the exchanges' Tokyo, London and New York, and the FX sessions Asia, Europe and America. `All` lists them, and `Select(names)` picks some by name, ignoring case, returning them with the names no known session has, in a `TradingSessionSelection`. The time zones come from the system's tz database, through `TimeZoneInfo.FindSystemTimeZoneById` and its IANA ids.
- `sources/TradingBacktest.Domain.Tests`: the tests of the domain, so far those of the sessions, which need no fake.
- `sources/TradingBacktest.Strategies`: the strategies, as Switchboard plug-ins. Nothing references the project: the Cli's build copies its output into `plugins/`, beside the executable, and the Cli loads the strategies from there. Each one is named by its `[Plugin("name")]` attribute. `RandomStrategy` (`random`) uses `Random.Shared` directly: a temporary exception, to be changed later. There is no port for randomness.
- `sources/TradingBacktest.Ports.HistoricalDataAccess`: the port for the historical data a backtest runs on, `IBarSource`. `GetBars(location)` returns a `BarsResult`: `SuccessResult`, whose bars are `BarDto`s, plain data that the use case maps to the domain's `Bar`, read as they are enumerated, or `NotReadResult`, whose `BarsFailure` is `NotFound` (nothing at the location) or `UnknownFormat` (nothing there in a format the source reads). The bars come as the data stores them: nothing is sorted, deduplicated or repaired. A volume or a spread the data does not record is `null`, and a spread is in the unit of the prices. Data that turns out to be malformed while it is enumerated throws `InvalidDataException`, which is not an expected failure. The location is where the data is, in the form the adapter understands, a path for the file adapters. How to reach the place holding it, such as a database's connection string, would be the adapter's own configuration, given by the composition root.
- `sources/TradingBacktest.Adapters.HistoricalDataAccess.Dukascopy`: an adapter of that port, the one registered. Each adapter of the port is a project of its own, named after the port and its technology, as the blueprint asks. `DukascopyBarSource` is adapted from the Python version's `ports/dukascopy_file_access` and `libs/dukascopy_csv`. It reads the CSV exports of [dukascopy-node](https://github.com/Leo4815162342/dukascopy-node), named `{instrument}-{timeframe}-{bid|ask}-{start}-{end}.csv` (`DukascopyFile` parses the name): one export, whichever side it holds, or every bid export under a folder, searched recursively and read by instrument, timeframe and start. Each bar's spread is, as in the Python version, the mean of ask − bid over its open, high, low and close, from the export of the other side of the same period: the one in the same folder, of the same instrument, timeframe and start, whatever its end. A bar has no spread where that export has no row at its time, as on the days Dukascopy misses on one side, or when there is no such export (where the Python version fails), and two such exports throw `InvalidDataException`. The `volume` column of dukascopy-node, which the Python version ignores too, is ignored, so the bars have no volumes. An adapter for HistData's files is to come, as `TradingBacktest.Adapters.HistoricalDataAccess.HistData`. `DukascopyBarSource` passes the port's contract tests, whose bars have no volumes and no spread, since not every source records them, and its own tests check the spreads.
- `sources/TradingBacktest.Adapters.HistoricalDataAccess.Synthetic`: the other adapter of that port, kept for a while but neither registered nor referenced by the Cli. Its namespace does not end in `Random`, which would hide `System.Random` from the code inside it. `RandomBarSource` makes up 1000 one-minute bars from `Random.Shared`, without volumes or spread, and ignores the location. It does not run the port's contract tests: it ignores the location, so it never returns `NotFound` or `UnknownFormat`.
- `sources/TradingBacktest.Testing`: what tests share, a class library referencing `xunit.v3.assert` and `xunit.v3.extensibility.core`. `Contracts/BarSourceContract` is the contract test suite of `IBarSource`, an abstract class of `[Fact]`s, which an adapter's tests derive from, arranging the data through its abstract members. `Fakes/FakeBarSource` is the port's fake, in memory, which records the locations it was asked for, for the tests of the use cases.
- `sources/TradingBacktest.Adapters.HistoricalDataAccess.Tests`: the tests of every adapter of the port, in one project, as the blueprint asks. It runs the contract against `DukascopyBarSource`, with real exports in a temporary directory, and against `FakeBarSource`, so that the fake cannot drift from the real adapter.
- `sources/TradingBacktest.UseCases.Tests`: the tests of the use cases, one folder per use case, each checking the outcome of every path and what the bar source was asked, through `FakeBarSource`. `RunBacktest`'s tests build a real `PluginFactory<IStrategy>` from two strategies of their own, `IdleStrategy` (`idle`) and `LongAfterFirstBarStrategy` (`long-after-first-bar`), as decision record 0001 intends. `ListSessions`'s tests run on the domain's known sessions, since that use case has no port.
- `sources/TradingBacktest.UseCases`: `RunBacktest`, which creates the strategy named in its input through `PluginFactory<IStrategy>` and backtests it on the bars the `IBarSource` reads from the data location of its input. An unknown name is returned as `RunBacktestResult.StrategyNotFoundResult`, and bars that could not be read as `BarsNotReadResult`, carrying the port's `BarsFailure`. `ListBars` gives the bars at the data location of its input as `BarRow`s, in a `ListBarsResult`, with the same `BarsNotReadResult`. `ListSessions`, which needs no port, gives the known sessions named in its input, or all of them when it names none, as `SessionRow`s, each one's instants on the day of its input in the order they start, with the hours it is defined by. Names no known session has are returned as `ListSessionsResult.SessionNotFoundResult`, with the known names.
- `sources/TradingBacktest.Presentation`: the UI, as [ConsoleTools.Commando](https://www.nuget.org/packages/ConsoleTools.Commando) commands with their view models and views. Its `backtest --strategy <name> --data <location>` command runs `RunBacktest` and displays the positions as a table. Its `bars --data <location>` command runs `ListBars` and displays the bars as a table, with the columns of the volumes and of the spread only when some bar has a value for them. Its `sessions --date <yyyy-MM-dd> [--sessions <name>,<name>]` command runs `ListSessions` and displays the sessions as a table, in UTC, with their local hours. Commando splits a `List<string>` parameter at its commas and semicolons, and takes only the first of a repeated option, so the names are given once, as `--sessions "London,New York"`. Commando takes an argument starting with `/` for an option name, so an absolute path is given as `--data=/path` or `-d=/path`.
- `sources/TradingBacktest.Cli`: the composition root and the executable. It loads the strategies from `plugins/` with Switchboard's `AddPlugins<IStrategy>`, and registers `DukascopyBarSource` as the `IBarSource`, the only adapter it references.

Switchboard, the plug-in library that loads the strategies, comes from nuget.org, in two packages built in their own repos:

- [`DustInTheWind.Switchboard`](https://www.nuget.org/packages/DustInTheWind.Switchboard): `PluginLoader` finds the public classes implementing an interface in the `.dll` files of a directory, each file loaded in a load context of its own, while the assemblies the application has are shared with the plug-ins. `PluginFactory<T>` creates a plug-in by the name its `[Plugin("name")]` attribute gives it, or by its class's name, ignoring case. Two plug-ins with one name throw `PluginNameConflictException`. The UseCases reference it, and the Strategies too, for compiling only (`ExcludeAssets="runtime"`), so that `plugins/` holds no copy of it.
- [`DustInTheWind.Switchboard.Setup.Microsoft`](https://www.nuget.org/packages/DustInTheWind.Switchboard.Setup.Microsoft): `AddPlugins<T>`, which loads the plug-ins at once and registers their `PluginFactory<T>` in the Microsoft DI container. The Cli references it.

Sibling folders outside this repo:

- `../trading-backtest-csharp.old` is the previous C# attempt, with its own `CLAUDE.md`. Its conventions are not this repo's.
- `../trading-backtest` is the original Python version.
- `../../switchboard` and `../../switchboard-setup-microsoft` are the repos of the two Switchboard packages. The first one's `doc/deploying-plugins.md` explains how the Cli's build copies the strategies into `plugins/`.

## Commands

The default SDK is .NET 10 (10.0.116). There is no `global.json` yet. `.slnx` is the XML solution format, so it needs SDK 9.0.200 or later.

```bash
dotnet build TradingBacktest.slnx
dotnet test TradingBacktest.slnx
dotnet run --project sources/TradingBacktest.Cli -- help
dotnet sln TradingBacktest.slnx add --in-root sources/<Project>/<Project>.csproj
```

Projects live in `sources/<Project>/`, and every new project must be added to the solution, at its root: without `--in-root`, the command puts it in a `/sources/` solution folder. The exception is a port, its adapters and their tests, which go in the `/Ports/` solution folder (`--solution-folder Ports`). CI (`.github/workflows/build-master.yml`) restores with `--configfile ./nuget.config`, which allows nuget.org only, then builds in Release and runs the tests on that build (`--no-build`).

MSBuild settings are shared:

- **`Directory.Build.props`** sets `net10.0`, nullable reference types, implicit usings and the package metadata for every project.
- **`Directory.Packages.props`** holds every package version, through central package management. A `.csproj` lists `<PackageReference Include="..." />` with no version.

Tests use xUnit v3, run through VSTest (`xunit.v3.mtp-off` with `xunit.runner.visualstudio`), so that `dotnet test` takes the solution as above, with no `global.json` opting into Microsoft Testing Platform. A test project is an executable (`<OutputType>Exe</OutputType>`) with a global `using Xunit`, referencing `Microsoft.NET.Test.Sdk`, `xunit.v3.mtp-off` and `xunit.runner.visualstudio`, and `TradingBacktest.Testing` when it uses the fakes or the contracts. The package versions are in `Directory.Packages.props`. Only adapter tests touch the disk, in temporary directories. To run a single test:

```bash
dotnet test sources/<Project>.Tests --filter "FullyQualifiedName~<Class>Tests.<TestMethod>"
```

## Architecture

The blueprint is `doc/desired architecture/`. The language-neutral chapters are at its root, and the C# forms are in `csharp/`. Its links to `typescript/` have no target here. Any change to the blueprint must be recorded, with its reason, in a numbered decision record in `doc/decisions/`. There are two so far. `0001-strategies-as-plug-ins.md` puts the strategies in plug-ins outside the domain, and lets `RunBacktestUseCase` depend on Switchboard's `PluginFactory<T>`, which does no I/O. `0002-adapters-named-after-their-technology.md` gives each adapter of a port that has several a project and a namespace of its own, `<root>.Adapters.<Name>Access.<Technology>`, and keeps their tests in one project, `<root>.Adapters.<Name>Access.Tests`. The blueprint has since adopted it, so it no longer adjusts the blueprint.

The root namespace is `DustInTheWind.TradingBacktest`.

`TradingBacktest.Cli` is the composition root. It builds an executable named `trading-backtest`. Its `Program.cs` builds the Commando application and registers the commands found in `TradingBacktest.Presentation`, the UI. Adapters and use cases are registered with `.ConfigureServices(...)` on the same builder, which uses the Microsoft DI container. So are the strategies: `AddPlugins<IStrategy>` loads them from `plugins/` at once and registers their `PluginFactory<IStrategy>`, so two strategies with one name, a missing `plugins/` directory or a strategy that fails to load stop the application at startup. It also catches unexpected exceptions at the top: those of the commands through Commando's handler, and those of the startup in `Main`, since Commando runs `ConfigureServices` at once, outside its handler. Debug builds print the stack trace, Release builds print only the message, and both exit with code 1.

The parts are the domain, ports, adapters, use cases with their shared steps, the UI (any primary adapter, such as a CLI) and the composition root. Source dependencies point only inward:

- **The domain** depends on nothing and is pure: no I/O, clock, randomness, global state or logging. Values such as the current time or a new id come in as arguments.
- **Ports** depend on nothing except, at most, the domain's simple values.
- **Adapters** depend on their own port and their technology only.
- **Use cases** depend on the domain, ports and shared steps. `RunBacktestUseCase` also depends on Switchboard's `PluginFactory<T>`, as decision record 0001 allows.
- **The UI** depends on use cases only. It never calls the domain, a port or an adapter directly.
- **The composition root** is the only code that imports adapters.

The rules that cut across files:

- **The outside world is reached only through ports.** That means files, configuration, environment variables, the clock, randomness and new ids. Each port has a real adapter and a fake, and one contract test suite runs against both. Tests of the rest of the application use the fakes, never mocks of a library.
- **Port DTOs are plain data, never domain entities.** The use case maps between the two with pure functions, so the adapter decides nothing.
- **A use case's input and output are its own types.** Its output is never a mutable entity: in C# that usually means a separate DTO or read model.
- **Expected failures are returned values** named in the application's words. Exceptions are for bugs only. In the domain, an invalid value from the user is returned as an error, while an invalid constructor argument throws `ArgumentException`. Text meant for the user lives only in the UI.
- **A use case never calls another use case.** Logic shared between use cases goes to the domain if it is a business rule. Otherwise it becomes a shared step, but only when it changes for the same reason in every use case that shares it.
- **The dependency rule is checked automatically**, either by `NetArchTest`/`ArchUnitNET` or by one project per layer. Each port and each adapter is a project in either case, so that a port stays self-contained and a technology's packages are referenced by its adapter only.

### C# naming and placement

| Thing            | Convention                                                                                                                                                                                                                                                                           |
| ---------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Port             | Namespace, folder and project `<root>.Ports.<Name>Access`, one port per namespace. It is named after the need, not the technology. The interface and its DTOs live together, and the interface's XML docs state the contract (sync or async, what missing data reads as, ordering, failures) |
| Adapter          | Namespace, folder and project `<root>.Adapters.<Name>Access`, named after its port, referencing only its port and its technology's packages. When the port has several adapters, each one is in `<root>.Adapters.<Name>Access.<Technology>` (`Adapters.HistoricalDataAccess.Dukascopy`), and their tests share `<root>.Adapters.<Name>Access.Tests`. The class is named after its technology (`SqlDocumentStore`, `SystemClock`) |
| Use case         | Folder and namespace `UseCases/<Name>/`, where `<Name>` is a verb and a noun. The class is `<Name>UseCase`, with its ports in a primary constructor and `Execute`/`ExecuteAsync(<Name>Input)`. Its input, outcome, read models and enums are each in their own file in that folder |
| Outcome          | `<Name>Result`: an abstract record with a private constructor and sealed records nested in it, each named with a `Result` suffix. The success is `SuccessResult`, and each failure is named after what went wrong (`StrategyNotFoundResult`) and carries `Reason`. Each record is created through a static method of the outcome, named like it without the suffix (`Success(...)`, `StrategyNotFound(...)`), which returns the outcome's type, even for a record without data (`NotFound()`). With no expected failure, the use case returns its output directly. Callers `switch`, with `default: throw new UnreachableException()` |
| Shared step      | An `internal static class` of static methods that take the ports they need, placed beside the use cases (`UseCases/DocumentSteps.cs`)                                                                                                                                              |
| Composition root | `Program.cs`, which registers adapters and use cases in the Microsoft DI container                                                                                                                                                                                                  |

## Code style

`.editorconfig` holds the formatting settings. The conventions, with examples, are in `doc/code-conventions.md`, imported here:

@doc/code-conventions.md
