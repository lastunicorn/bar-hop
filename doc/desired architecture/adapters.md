# Adapters

An adapter implements one port with one technology: local storage, a database, an HTTP client, the system clock.

It is a humble object: the code that is hard to test, since it needs the real technology, is made so thin that there is little left to test, every decision moved to code that is easy to test. An adapter translates between its port's DTOs and the technology, and decides nothing: no business rules, no validation beyond what the technology requires, no choice of what to write.

Each port has at least two adapters: the real one, and a fake for tests (an in-memory store, a fixed clock, ids counting up) that records what it was asked. The tests of the rest of the application use the fakes, never mocks of the technology's library.

**Contract tests** keep the fake honest: one test suite describes what the port promises, and runs against both the real adapter (with the real technology, or a local instance of it) and the fake, so a fake drifting from the real adapter fails its suite.

A second real adapter needing more than the port gives (an asynchronous store, a file picker) is the time to revisit the port's shape, not a reason to let its technology leak through.
