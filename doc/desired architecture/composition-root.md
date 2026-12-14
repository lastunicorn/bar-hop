# Composition root

One place, where the application starts (its entry point), creates the adapters, hands them to the use cases, and starts the UI with the use cases. It is the only code knowing which adapter implements each port, and the only one importing adapters. Tests have their own, with fakes.

How it hands the adapters to the use cases depends on the language: a dependency injection container, or plain functions binding each use case to its ports.

In code: [TypeScript](typescript/composition-root.md), [C#](csharp/composition-root.md).
