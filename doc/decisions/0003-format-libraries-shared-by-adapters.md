# 0003. A file format several adapters read is a library of its own

Date: 2026-12-21

## Context

The [blueprint](../desired%20architecture/csharp/adapters.md) has an adapter reference "its port's project and its technology's packages, and nothing else of the application". Its [Ports](../desired%20architecture/ports.md) chapter allows code that adapters share, as "a helper both use, not a port", but does not say where such a helper lives in C#.

HistData's downloads are in the format of MetaTrader's exports, which an adapter of their own is to read too. The two adapters are kept apart, since each source has particularities of its own: for HistData, the names of its downloads, its clock and a volume always 0; for MetaTrader, a broker's clock and spreads in points. What they share is the format: how a file's lines are split into bars. The Python version keeps it in `libs/metatrader_csv`, a library depending on nothing else of the application, which its ports use.

This record fills the blueprint's silence, without changing its rule.

## Decisions

### The format is a library, referencing nothing of the application

`BarHop.Formats.MetaTraderCsv`, in the namespace `DustInTheWind.BarHop.Formats.MetaTraderCsv`, reads MetaTrader's exports: their delimiters, their header or the columns of an export without one, the dates, times, prices, volumes and spreads. It gives `MetaTraderRecord`s, records of its own rather than the port's DTOs, and references nothing of the application, not even the port. An adapter uses it the way it uses a technology's package, so the blueprint's rule stands, a format library counting among the technology's packages.

It does no I/O: it reads the `TextReader` the adapter gives it, the adapter opening the file. It throws `InvalidDataException` for malformed data, which is what the port asks of its adapters, so they let it through.

A format becomes a library only when several adapters read it. Dukascopy's exports, which one adapter reads, keep their format in it.

### Its tests are a project of their own, without files

`BarHop.Formats.MetaTraderCsv.Tests` checks the format from text, so only the adapter tests touch the disk. The adapters' own tests check what they add: the names of the files, the clock, the columns they ignore.

### The library is listed with the ports

The library is in the `/Ports/` solution folder, beside the adapters that use it, and its tests in `/Tests/Ports/`, beside theirs.

## Alternatives considered

- **`BarHop.Adapters.HistoricalDataAccess.MetaTraderCsv`**, beside the adapters. By [0002](0002-adapters-named-after-their-technology.md), that is the name of an adapter of the port whose technology is MetaTrader's CSV files, so it reads as a third adapter, beside the `BarHop.Adapters.HistoricalDataAccess.MetaTrader` to come.
- **A base adapter, referencing the port**, from which both adapters derive, each overriding what is particular to it. It ties the format to one port, and spreads the particularities, which are where the two differ, over the overrides.
- **`BarHop.Libraries.MetaTraderCsv`**, a category for any code that adapters share. Nothing but a format has needed sharing so far.
- **The format in the HistData adapter, extracted when the MetaTrader adapter comes.** The format is known now, and its code and tests would move later.
- **The library reading a file from its path**, as the Python version's does. Its tests would touch the disk, and the library would reach the outside world, which only adapters do.

## Consequences

- `BarHop.Adapters.HistoricalDataAccess.HistData` references `BarHop.Formats.MetaTraderCsv`, and so will `BarHop.Adapters.HistoricalDataAccess.MetaTrader`.
- The library reads every shape of MetaTrader's exports, although HistData's downloads have only one, without a header and of seven columns, so that the MetaTrader adapter finds what it needs. Which field the eighth column of an export of eight columns without a header holds, the real volume or the spread, is for the caller to tell.
- A format that several adapters read, of this port or another, is a library `BarHop.Formats.<Format>`.
