# Keeping the rules

A rule nothing checks decays. An automated test or tool, run in CI, checks:

- the dependency rule (a test over the imports, an architecture-testing tool, or one project or package per layer, whose references the compiler or build checks);
- that the outside world (storage, network, clock, randomness, the page) is reached from adapters only, by looking for its APIs in the code outside them;
- that there is no import cycle.

The tools, per language: [TypeScript](typescript/keeping-the-rules.md), [C#](csharp/keeping-the-rules.md).
