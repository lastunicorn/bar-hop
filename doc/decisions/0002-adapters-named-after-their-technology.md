# 0002. The adapters of one port are named after their technology

Date: 2026-12-21

Adopted by the blueprint on the same day: its C# chapters now put every port and every adapter in a project of its own, named as this record decides, with the tests of a port's adapters in one project. This record no longer adjusts the blueprint, and stays for its reasons and the alternatives it weighed.

## Context

The [blueprint](../desired%20architecture/csharp/adapters.md) puts an adapter in the namespace `<root>.Adapters.<Name>Access`, named after the port it implements, not after its technology, and, with a project per adapter, names the project after its namespace. That gives one name per port: it fits a port with one adapter, but not one with several, each in a project of its own.

The port for historical data, `HistoricalDataAccess`, has two adapters, `DukascopyBarSource` and `RandomBarSource`, and an adapter for HistData's files is to come. They were in one project, `TradingBacktest.Adapters.HistoricalDataAccess`. They are now in a project each, so that an adapter, and the packages of its technology, reach only those that reference it: the Cli references only the adapter it registers.

## Decisions

### The technology follows the port's name

When a port has several adapters, each one is in the namespace `<root>.Adapters.<Name>Access.<Technology>`, and in the project named after it:

- `TradingBacktest.Adapters.HistoricalDataAccess.Dukascopy` holds `DukascopyBarSource`, which reads the exports of dukascopy-node.
- `TradingBacktest.Adapters.HistoricalDataAccess.Synthetic` holds `RandomBarSource`, which makes bars up.

The namespace still starts with the name of the port, so the adapters of a port are listed together, beside their port in the `/Ports/` solution folder. A port with one adapter keeps the blueprint's `<root>.Adapters.<Name>Access`.

The made-up bars are `Synthetic`, not `Random`: a namespace whose last part is `Random` hides `System.Random` from the code inside it, so the `Random.Shared` of `RandomBarSource` no longer compiles (CS0234). The classes keep their names.

### The adapters of one port share one test project

`TradingBacktest.Adapters.HistoricalDataAccess.Tests` stays as it was, and references the adapters it tests. It runs the port's contract against each adapter, and against the fake, as the blueprint's one suite per port does. Its name is the start of the adapters' names, so it reads as the tests of all of them.

## Alternatives considered

- **The technology before the port's name**, as in `TradingBacktest.Adapters.DukascopyHistoricalDataAccess`. It keeps the blueprint's `<Name>Access`, but its `<Name>` no longer names a port, so that a reader looks for a `Ports.DukascopyHistoricalDataAccess`, and the adapters of one port are listed apart once other ports have adapters.
- **`Random` for the made-up bars**, with `RandomBarSource` writing `System.Random` in full. Every use of the type in the project would need it.
- **One namespace for the adapters of a port**, in several projects. A namespace would no longer match its folder.
- **A test project per adapter**, with the fake's contract run in a `TradingBacktest.Testing.Tests`, since the fake belongs to no adapter. It spreads one suite over a project per adapter, and one more for the fake.

## Consequences

- The Cli references `TradingBacktest.Adapters.HistoricalDataAccess.Dukascopy` only. Nothing references `TradingBacktest.Adapters.HistoricalDataAccess.Synthetic`, which the solution builds: registering `RandomBarSource` again means referencing it from the Cli.
- The adapter for HistData's files is to be `TradingBacktest.Adapters.HistoricalDataAccess.HistData`, with its tests in `TradingBacktest.Adapters.HistoricalDataAccess.Tests`.
- A port that gets a second adapter renames its first one's project and namespace.
