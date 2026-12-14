# Ports

A port is an interface the application owns, describing something it needs from outside it; an [adapter](adapters.md) implements it. These are the driven (secondary) ports, the ones the application calls; the driving side is the [UI](ui.md).

Outside is anything another process does, or that is not deterministic: storage, databases, the network and other services, files, the printer, the operating system, configuration and environment variables, the clock, random numbers and new ids, the user's language. The last three are the most often forgotten, and the most common cause of flaky tests.

**Named after the need, not the resource.** A port is shaped from the application's point of view, in its words, not after the technology that fulfills it. Two needs are two ports even when one technology meets both: in a browser app, the user's settings and the user's workspace may both be kept in local storage, but they are two ports (say `SettingsAccess` and `WorkspaceAccess`), not one `LocalStorageAccess`, because they hold different data, fail differently (a failed save of the user's work must be reported, one of a setting may be dropped) and may one day be kept apart (the workspace on a server, the settings in the browser). Code their adapters share (reading local storage) is a helper both use, not a port. Likewise, a port for new ids is `IdAccess`, not `RandomAccess`: what the application needs is ids, randomness being one way to make them.

**Small.** A port offers what its users need and no more; one that grows unrelated methods is two needs, to split.

**Self-contained.** A port's module holds its interface and the DTOs it carries, so it depends on no other part of the application (except, where simpler, the domain's simple values, like a date or an id, which need no mapping), and its adapters depend on nothing but it. Its DTOs are plain data, never the domain's entities: the use case maps an entity to the port's DTO and back, with pure functions it can test, so the adapter only maps the DTO to its technology, which keeps it [humble](adapters.md), and a change to an entity never changes, unseen, what is stored or sent.

**Its contract is written down.** The interface's documentation says what it promises: synchronous or not, what missing data reads as, the order of what it returns, its failures. Failures are in the port's words (`notFound`, `quota`, `unavailable`), never the technology's exceptions, and an expected failure is a returned value, not an exception, so the application decides what each means.

**Who decides what.** The adapter owns how and where (which keys, tables or endpoints, the technology's error names); the application owns what and whether (the format and its versions, validation, which records to write and when).
