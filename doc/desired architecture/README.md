# My Desired Architecture

version: 2026-12-13

This document describes the architecture I find most useful for an application, whatever its kind (browser, server, desktop, mobile, command line) and its language. It is a default: an application may adjust it, and documents each adjustment with its reason in its own decision records.

It combines three known ideas: ports and adapters (hexagonal architecture), one module per use case (clean architecture), and a pure domain (functional core, imperative shell).

## Goals

An application made of small parts, each with one reason to change, so that one can be refactored or replaced without breaking the others, rather than a mass of code where changing one thing breaks ten other behaviors:

- **A change touches few places.** A new storage technology changes an adapter, a new business rule the domain, a new screen the UI, a new user action adds a use case.
- **The rules are tested without the outside world.** No UI, network, storage, clock or randomness in the tests of the rules, so they are fast and never flaky.
- **The code says what the application does.** The list of use cases is the list of what its users, and the systems around it, can do with it.
- **A technology can be replaced** (a storage, a UI framework, a third-party service) without touching the rules.
- **The structure holds by itself.** Who may depend on whom is checked by a test or a tool, not kept by memory and reviews.

## The parts

```
 ┌──────────────────────────────────────────┐
 │ UI and other primary adapters            │  screens, HTTP API, CLI, scheduled jobs, tests
 └────────────────────┬─────────────────────┘
                      │ call
 ┌────────────────────▼─────────────────────┐
 │ Use cases and shared steps               │  each with its input and output DTOs
 └──────────┬──────────────────────┬────────┘
            │ use                  │ call through
 ┌──────────▼─────────┐  ┌─────────▼────────┐
 │ Domain             │  │ Ports            │  interfaces and their DTOs
 └────────────────────┘  └─────────▲────────┘
                                   │ implement
                         ┌─────────┴────────┐
                         │ Adapters         │  storage, network, files, clock, ids…
                         └──────────────────┘
```

Each arrow is a source dependency: the part at its tail imports the part at its head. Users and other systems drive the primary adapters; the adapters drive the external resources. The [composition root](composition-root.md), outside the picture, creates the adapters and hands them to the use cases.

| Part             | Holds                                                           | May depend on                                | Tested by                                  |
| ---------------- | --------------------------------------------------------------- | -------------------------------------------- | ------------------------------------------ |
| Domain           | The business's data and the rules on it                         | Nothing (the language, pure libraries)       | Unit tests: most of the tests              |
| Ports            | What the application needs from outside it: interfaces and DTOs | Nothing (at most the domain's simple values) | Nothing: a port is a contract              |
| Adapters         | A port implemented with a technology                            | Its port, the technology                     | Contract tests                             |
| Use cases        | Each thing the application does, step by step                   | Domain, ports, shared steps                  | Tests with fake ports                      |
| Shared steps     | Steps several use cases share                                   | Domain, ports                                | Through the use cases                      |
| UI               | The interaction with the user                                   | Use cases                                    | Few component tests, a few end-to-end ones |
| Composition root | The wiring: adapters into use cases, use cases into the UI      | Everything                                   | End-to-end tests                           |

### The dependency rule

Source dependencies point only inward, toward the rules: the domain knows nothing of the use cases, the use cases nothing of the UI or of any adapter, a port nothing of the adapters implementing it. So:

- the domain and the use cases compile, and their tests run, without any technology;
- replacing an adapter or the UI changes nothing inside;
- a change inside reaches outside only through a contract changed on purpose (a use case's DTOs, a port's interface).

## Chapters

The parts, one chapter each:

- [Domain](domain.md): entities, values and rules; the domain is pure.
- [Ports](ports.md): what the application needs from outside it.
- [Adapters](adapters.md): a port implemented with a technology; fakes and contract tests.
- [Use cases](use-cases.md): each thing the application does, with an example.
- [Shared steps](shared-steps.md): steps several use cases share, and when not to share them.
- [UI](ui.md): the interaction with the user, and the business logic kept out of it.
- [Composition root](composition-root.md): the wiring.

Across the parts:

- [Data across boundaries](data-across-boundaries.md): DTOs, and when an output needs one.
- [Modules: features across, layers inside](modules.md): grouping by feature.
- [Errors](errors.md): expected and unexpected failures, part by part.
- [Keeping the rules](keeping-the-rules.md): checking the structure automatically.
- [Testing](testing.md): how each part is tested, and how much.
- [When it pays, and when not](when-it-pays.md): the cost, and lighter versions.
- [Glossary](glossary.md): the terms used.

Per language, the parts that need code or name tools:

- [TypeScript](typescript/README.md)
- [C#](csharp/README.md)

## Further reading

- Alistair Cockburn, _Hexagonal Architecture_ (2005): ports and adapters, the driving and driven sides.
- Robert C. Martin, _Clean Architecture_ (2017): the dependency rule, use cases as interactors.
- Gary Bernhardt, _Functional Core, Imperative Shell_ and _Boundaries_ (2012): the pure domain.
- Gerard Meszaros, _xUnit Test Patterns_ (2007): the humble object.
- Sandi Metz, _The Wrong Abstraction_ (2016): when not to share code.
- Jimmy Bogard, _Vertical Slice Architecture_ (2018): grouping by feature.
- The React documentation, _You Might Not Need an Effect_: effects for synchronizing, not for logic.
