# Composition root in C#

Completes [Composition root](../composition-root.md).

In `Program.cs`. It registers the ports, adapters and use cases in the dependency injection container, which hands each use case its ports through its constructor:

```csharp
// Program.cs

services.AddSingleton<IDocumentStore, SqlDocumentStore>();
services.AddSingleton<IClock, SystemClock>();
services.AddTransient<ListDocumentsUseCase>();
services.AddTransient<RenameDocumentUseCase>();
```
