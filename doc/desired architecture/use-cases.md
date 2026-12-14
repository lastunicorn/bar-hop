# Use cases

A use case is one thing the application does for an actor, from start to end. Each is its own unit at the application level, a module in a language with modules (TypeScript), a class in one with classes (C#), exporting it and its DTOs.

**One per intent.** An actor is a user, but also another system calling the application, a schedule (a nightly import) or the application itself (loading the workspace at startup): each thing any of them does is a use case. A use case is one intent, not one button or one field: several buttons may start the same use case, and a form of thirty fields edits through one _update settings_ use case taking a partial change, not thirty. A use case branching on a "mode" into unrelated things is two; one only wrapping a setter is probably part of another.

**It orchestrates.** Its steps: check the input, load what it needs through ports, let the domain apply its rules, keep the result through ports, return the outcome. It holds the application logic (the order of the steps, which ports to use, what to do on each failure), never a business rule, which it asks the domain for: a use case reads like the description of its action, the domain holding the hard parts. In an application with a database, the use case is also the transaction: everything it changes is kept, or nothing.

**Its input and output are its own.** The DTOs passed to it and returned by it are defined in its module ([Data across boundaries](data-across-boundaries.md)). Its outcome names the expected failures, so the caller has to handle each: a union or result type, or, in a language where exceptions are idiomatic for this, specific exception types documented on the use case. An unexpected failure, a bug, stays an exception, caught and reported at the top.

**Named after the action**, a verb and a noun in the domain's words (`ImportDocumentFile`, `RenameDocument`), so the folder of use cases says what the application does.

**It calls no other use case.** Each use case is a unit with its own input, outcome and transaction; one calling another couples them, the outer one having to translate the inner one's outcome. What two use cases share is a [shared step](shared-steps.md).

**Commands and queries.** A use case either changes state (a command, returning little more than its outcome) or returns data (a query, changing nothing), not both. A query returns a read model: the data one screen or one caller needs, shaped for it (a list's rows, a report). When the state is already in memory, as in a client app, a query is often a pure function from that state to its read model, which the UI calls while drawing; it needs no port, but it is still the application's, with its own output type.

**A flow waiting for the user** is split at the question. Opening a file whose document already exists asks before overwriting it: the first use case reads and checks the file, and returns either the outcome or the question, with an opaque value standing for the pending import (one the UI can hold and give back, but not look into); confirming is a second use case, taking that value. The UI holds the pending value while its dialog shows; every decision stays in the use cases.

**State in a long-lived client app.** On a server, a use case loads the state it needs, changes it and keeps it, on every request. In a client app (browser, desktop, mobile), the state stays in memory between actions, and a command is a transition from the current state and its input to the next state, its outcome and the effects to run (save what changed, send a request). The reducer of the Elm architecture or of Redux is one form of it: the transition pure, its effects run by a thin shell. Either shape works; an application picks one and documents it.

**No interface by default.** A use case's public function or class is already its entry point; an interface in front of it is worth having only when the UI's tests need a fake use case, or there are several implementations.

## Examples

Three examples from a documents feature, each adding one thing to the previous one:

1. **The shape.** _List documents_ is a query in a client app, where the workspace is in memory. Its input is the order of the list (by name or by date); its output is a read model, one row per document with its id, name and date. It is a pure function of the workspace and its input: it needs no port, and has no failure.
2. **Ports.** The same query on a server, where the documents are kept in storage. It gets them through a port, `DocumentAccess`, whose DTO is the stored document, not the domain's entity. Its input and output do not change, so its callers do not notice where the data comes from.
3. **Errors.** _Rename document_ is a command. Its input is the document's id and the new name. Its outcome is one of: _renamed_; _not found_; _invalid name_ (empty or too long, a rule of the domain); _not saved_, with the port's failure (unavailable, quota). It loads the document through the port, renames it with the domain at the time read from a clock port, and saves it through the port. Being a command, its outcome carries no data.

The tests of each give it fake ports (the first, a workspace), and check the outcome and what the fakes were asked; none needs a UI.

In code: [TypeScript](typescript/use-cases.md), [C#](csharp/use-cases.plain.md).
