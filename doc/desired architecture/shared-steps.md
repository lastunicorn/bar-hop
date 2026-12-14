# Shared steps

A shared step (also: a sub use case) is a part of a use case extracted into its own module, so that several use cases can use it without repeating it: loading and checking a stored document, saving one with its backup. Only use cases call it: never the UI, and it calls no use case.

Before extracting one, check where the shared logic belongs:

- **A business rule goes to the domain**, not to a shared step; most logic repeated across use cases turns out to be one.
- **Extract only the same knowledge**: steps that change for the same reason. Two use cases whose code only looks alike today, and will change for different reasons, are better left with their own copy: a step shared by accident couples them, so a change for one breaks the other, the very problem this architecture is meant to avoid. Duplication is cheaper than the wrong abstraction; when unsure, wait for the third repetition.

## Example

_Rename document_ ([use case example 3](use-cases.md#examples)) loads a document through the port and maps it to the entity, then maps it back and saves it through the port. A second use case, _open document_, a query whose outcome is the document or _not found_, loads it the same way.

The loading and the saving become two shared steps, _load document_ and _save document_, in one module with the two mappings between the port's DTO and the entity. This is the same knowledge, not code that only looks alike: all four change for one reason, the way a document is kept. So two users are enough, without waiting for a third.

- **Load document** returns the entity, or nothing when no document has the id.
- **Save document** returns nothing when saved, or the port's failure.

What a missing document or a failed save means stays with each use case: _not found_ and _not saved_ are their outcomes, not the steps'. Both use cases call the steps; the UI does not, and the steps call no use case. They are tested through the use cases, with the same fake ports.

In code: [TypeScript](typescript/shared-steps.md), [C#](csharp/shared-steps.md).
