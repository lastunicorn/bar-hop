# 0004. Bar stores are plug-ins

Date: 2026-12-29

## Context

The Cli registered one adapter of the port for historical data, `HistDataBarStore`, which it referenced. Reading Dukascopy's exports meant referencing and registering `DukascopyBarStore` instead, and rebuilding. A command is to name the format of its data (`--format dukascopy`), as the Python version's `data_source.format` does, so the application is to hold every adapter of the port at once, and find each one by a name.

The strategies are found by name already, as plug-ins ([0001](0001-strategies-as-plug-ins.md)). The adapters of the port can be too, which adjusts the [blueprint](../desired%20architecture/csharp/adapters.md) in two places.

## Decisions

### The adapters of the historical data are plug-ins

`HistDataBarStore` and `DukascopyBarStore` are plug-ins, loaded by the Cli from `bar-stores/`, beside the executable, through Switchboard's `AddPlugins<IBarStore>`, as the strategies are. Each one is named by its `[Plugin("name")]` attribute, after its format, as the Python version names the formats: `histdata` and `dukascopy`. The Cli builds them first, without referencing them, and copies their outputs into `bar-stores/`, with their dependencies: the format libraries ([0003](0003-format-libraries-shared-by-adapters.md)), which the loader skips, since they implement nothing.

A format is added, such as a broker's own CSV, by putting its adapter in `bar-stores/`, without rebuilding the application, as a strategy is.

Until a command names the format of its data, the Cli registers the bar store named `histdata` as the `IBarStore`, so that every command line works as before. It is created when a command first needs it, so that the commands reading no bars run without it.

### An adapter references Switchboard

The blueprint has an adapter reference its port and its technology's packages only. A bar store references `DustInTheWind.Switchboard` too, for its `PluginAttribute`, which names it. It does so for compiling only (`ExcludeAssets="runtime"`), as the strategies do, and references its port the same way (`Private="false"`), so that `bar-stores/` holds no copy of either: the plug-ins get the application's.

### The composition root references no bar store

The blueprint has the composition root reference the adapters it registers. The Cli references none of the bar stores: it loads them, and finds the one it registers by its name, which it cannot check when it compiles. The adapters' tests reference them, as before, and check their names.

### Each kind of plug-in has a directory of its own

The strategies move from `plugins/` to `strategies/`, beside `bar-stores/`, each directory named after the interface its plug-ins implement. Whoever adds a plug-in sees where it goes, and the dependencies of a strategy and of a bar store cannot overwrite each other's files.

The directory is not named `formats/`, after the option that chooses a bar store, since a bar store need not read a file format, as one reading a database would not, and since the format libraries, which it holds as dependencies, are named `BarHop.Formats.*` without being plug-ins.

## Alternatives considered

- **The adapters referenced by the Cli**, which would list them, each with its name, in a catalog it builds. Adding a format would mean changing the Cli and rebuilding, which the plug-ins avoid, for the price of a reference to Switchboard's attribute.
- **The use cases depending on `PluginFactory<IBarStore>`**, as `RunBacktestUseCase` depends on `PluginFactory<IStrategy>`. The factory creates a plug-in from its type, through its parameterless constructor, so a test could not give a use case the `FakeBarStore` it arranges, holding its bars and recording what it was asked. The use cases keep depending on the port, the Cli turning the plug-ins into what they take.
- **`plugins/strategies/` and `plugins/bar-stores/`**: one directory for every plug-in, a level deeper, for two directories.
- **One directory for both kinds.** Switchboard would find each kind among the files of the other, but which file is what would not show, and two dependencies of one name would collide.

## Consequences

- `BarHop.Cli` references neither `BarHop.Adapters.HistoricalDataAccess.HistData` nor `BarHop.Adapters.HistoricalDataAccess.Dukascopy`, which it builds first, and `BarHop.Formats.MetaTraderCsv` is no longer beside the executable, but in `bar-stores/`.
- A bar store needs a public parameterless constructor, as a strategy does. What it needs for each request comes through the port's methods. An adapter that needs a configuration of its own, such as a database's connection string, which the blueprint has the composition root give it, needs Switchboard to create plug-ins otherwise first.
- Two bar stores with one name, a missing `bar-stores/` directory or a bar store that fails to load stop the application at startup. A missing `histdata` fails the first command that reads bars, with exit code 1.
- `RandomBarStore`, which has no name and is not copied, is no plug-in.
- The contract tests run against the bar stores of this repo only: one put in `bar-stores/` from elsewhere runs untested, as a strategy does.
- A bar store built against a newer version of the port than the application's gets the application's.
