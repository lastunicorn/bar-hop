# 0001. Strategies are plug-ins

Date: 2026-12-18

Since [0004](0004-bar-stores-as-plug-ins.md), the strategies are loaded from `strategies/`, beside the `bar-stores/` of the adapters of the port for historical data, rather than from `plugins/`.

## Context

The strategies were classes of the domain, found by reflection in the domain's assembly and created by name through the domain's `StrategyFactory`. Adding a strategy meant changing the domain and rebuilding the application, and `RandomStrategy`, which draws its numbers from `Random.Shared`, was an exception to the domain's purity.

The strategies are now plug-ins, loaded from the `.dll` files of `plugins/`, beside the executable, through Switchboard: a plug-in library kept in this repo until it moves to its own. That adjusts the [blueprint](../desired%20architecture/README.md) in two places.

## Decisions

### The strategies are plug-ins, outside the domain

The domain keeps the contract a strategy implements: `IStrategy`, `BarDecision` and `PositionOpening`. The strategies themselves are in `BarHop.Strategies`, a project that nothing references at compile time: the Cli builds it first and copies its output into `plugins/`. It depends on the domain's contract, and on Switchboard's `PluginAttribute`, which names each strategy.

The blueprint has no part for plug-ins. A strategy is business logic, since it decides trades from bars, but it lives outside the domain so that it can be added, replaced or removed without rebuilding the application. The domain is pure again, as the `Random.Shared` exception left with `RandomStrategy`. It stays a temporary exception in the strategies project, until a strategy is given its randomness, by its constructor or otherwise.

### A use case depends on `PluginFactory<T>`

The blueprint lets a use case depend on the domain, ports and shared steps only. `RunBacktestUseCase` depends on `PluginFactory<IStrategy>`, from Switchboard, which is none of them.

It may, because the factory does no I/O: it looks names up among types already loaded, and creates instances. All the I/O, reading the directory and loading the assemblies, is in `PluginLoader`, which only the composition root calls, through `AddPlugins<IStrategy>`. A test builds the factory from the types it gives it, so the factory needs no fake, and using it is not mocking a library.

## Alternatives considered

- **A `StrategyAccess` port**, with an adapter over the factory, a fake and a contract test suite. The port would carry `IStrategy`, a behavior of the domain, while a port carries plain data, so it would adjust the blueprint as well, and add four parts for a lookup by name.
- **The strategies kept in the domain**, created through Switchboard. Switchboard loads plug-ins from a directory only, and the domain would depend on its attribute.

## Consequences

- `BarHop.UseCases` references `Switchboard`. Nothing checks yet that only the composition root calls `PluginLoader`. An architecture test can, once there is one.
- A strategy is named by its `[Plugin("name")]` attribute, or after its class without one. Two strategies with one name, a missing `plugins/` directory, or a strategy that fails to load stop the application at startup, with exit code 1.
- A strategy built against a newer version of the domain than the application's gets the application's version.
- Building or publishing the Cli copies the strategies into `plugins/`, so `dotnet run` works as before.
