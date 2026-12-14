# Glossary

The terms used in this documentation, grouped by topic.

## Structure

| Term              | Meaning                                                                                                                                                                                                                                                                               |
| ----------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Dependency rule   | Source dependencies point only inward, toward the rules: the domain knows nothing of the use cases, the use cases nothing of the UI or the adapters                                                                                                                                   |
| Outside world     | Anything another process does, or that is not deterministic: storage, the network, files, configuration, the clock, random numbers and new ids, the user's language; reached from adapters only                                                                                       |
| Primary, driving  | The side calling the application, through its use cases: the UI, an HTTP API, a command line, a scheduled job, the tests                                                                                                                                                              |
| Secondary, driven | The side the application calls, through its ports: storage, the network, the clock                                                                                                                                                                                                    |
| Port              | An interface the application owns for something it needs from the outside world, implemented by an adapter; in this documentation, _port_ alone means such a secondary (driven) port, the primary (driving) ones being simply the use cases                                           |
| Adapter           | A port implemented with a technology (a database, an HTTP client, the system clock); in this documentation, _adapter_ alone means such a secondary (driven) adapter, the primary (driving) ones being called by name: the UI, an HTTP API, a command line, a scheduled job, the tests |
| Contract          | What a port or a use case promises its callers: its interface and DTOs, and, written in its documentation, its behavior and its failures                                                                                                                                              |
| Composition root  | The one place, where the application starts, picking the adapters and wiring the application; the tests have their own, with fakes                                                                                                                                                    |
| Feature module    | One feature's parts, grouped by layer inside it; the other features reach it only through its entry point, its public use cases and their DTOs                                                                                                                                        |
| Decision record   | Where an application documents an adjustment it makes to this architecture, with its reason                                                                                                                                                                                           |

## Domain

| Term                | Meaning                                                                                                                                                                                                                                              |
| ------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Domain              | The business's data and the rules on it: what the application would still know without a screen or storage                                                                                                                                           |
| Pure                | Giving the same output for the same input, and reaching nothing outside its arguments (no I/O, clock, randomness, global state or logging); the domain is pure, the functional core, and the code reaching the outside world is the imperative shell |
| Entity              | Domain data with an identity that lasts while its data changes (a document, an order)                                                                                                                                                                |
| Value               | Domain data without identity, equal when its data is (a date, an amount of money)                                                                                                                                                                    |
| Rule, business rule | An invariant, a calculation or a decision that would still hold were the application another kind (a command-line tool, a batch job): domain logic, kept in the domain                                                                               |
| Domain service      | A rule spanning several entities: a domain function taking them all                                                                                                                                                                                  |
| Application logic   | How this application carries out an action (the order of the steps, which ports to use, what to do on each failure), kept in a use case                                                                                                              |

## Use cases

| Term                      | Meaning                                                                                                                                             |
| ------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| Use case, interactor      | The logic that handles an action from an actor, from start to end: a command or a query; its entry point is a primary port                          |
| Actor                     | Who or what an action comes from: a user, another system, a schedule, or the application itself (loading the workspace at startup)                  |
| Command                   | A use case changing state, returning little more than its outcome                                                                                   |
| Query                     | A use case returning data, a read model, and changing nothing                                                                                       |
| Read model                | The data one caller needs, shaped for it (a list's rows, a report)                                                                                  |
| Outcome                   | What a use case or a port returns: its result, or one of its expected failures, which the caller has to handle                                      |
| Expected failure          | A failure the application plans for (not found, invalid input, a conflict, storage full), part of an outcome and named in the application's words   |
| Unexpected failure        | A bug: an exception, caught at the top (an error boundary, a global handler) and reported                                                           |
| Shared step, sub use case | A part of several use cases, in its own module, called by use cases only                                                                            |
| DTO                       | Plain data, without behavior, carried across a boundary; its type belongs to the side defining the contract (the use case, the port)                |
| Transition                | In a long-lived client app, a command as a pure function from the current state and its input to the next state, its outcome and the effects to run |

## UI

| Term                         | Meaning                                                                                                                                           |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| UI                           | The primary adapter interacting with the user: it turns what the user does into use case calls, and shows their outcomes                          |
| Presentation state and logic | What is about the screen alone (the open panel, the focus, a field's half-typed text, a value formatted for display): the only logic the UI holds |
| Presenter, view model        | Plain functions beside the UI's components, holding their presentation logic, tested without drawing anything                                     |

## Testing

| Term          | Meaning                                                                                                                                                 |
| ------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Humble object | Code hard to test, made so thin there is little left to test, every decision moved to code easy to test ([examples](#humble-objects-by-example))        |
| Fake          | A working adapter for tests, in memory, recording what it was asked; unlike a mock, it behaves as the real adapter does, which its contract test checks |
| Contract test | One test suite, describing what a port promises, run against every adapter of the port, the fake included                                               |

### Humble objects, by example

Each keeps only the code that needs what is hard to test (a technology, the screen, the running application), and hands every decision to code tested without it:

- **An adapter.** The system clock's adapter only reads the time. A settings file's adapter only reads the file's text, or returns the port's failure when the file is missing; parsing the text (the format and its versions, the defaults for what is missing) is the application's, a pure function tested with plain strings. What is left is checked by the [contract tests](adapters.md).
- **A UI component.** It only draws what its presenter computed (an amount formatted for display, whether the save button is enabled), and passes the user's clicks on to it; the presenter, a plain function, is tested without drawing anything ([UI](ui.md)).
- **The composition root.** It only creates the parts and connects them, with nothing to decide; the end-to-end tests run through it.
- **The shell of a client app.** A command's transition is pure, and returns the effects to run (save the workspace, send a request); the shell only runs them ([Use cases](use-cases.md)).

A use case is not one: it decides (the order of its steps, what each failure means), so it is tested, with fakes in place of its adapters, the humble part.
