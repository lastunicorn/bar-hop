# Adapters in C#

Completes [Adapters](../adapters.md).

An adapter is in the namespace `<root>.Adapters.<Name>Access`, named after the port it implements, not after its technology. Its class takes whatever name is most useful, such as its technology's: `SqlDocumentStore` in `Documents.Adapters.DocumentAccess`, `SystemClock` in `Shared.Adapters.ClockAccess`.

```csharp
// Shared.Adapters.ClockAccess/SystemClock.cs

using Shared.Ports.ClockAccess;

namespace Shared.Adapters.ClockAccess;

/// <summary>The time of the system clock.</summary>
public sealed class SystemClock : IClock
{
	/// <inheritdoc/>
	public DateTimeOffset Now => DateTimeOffset.Now;
}
```

When a port has several real adapters, each one is in a namespace of its own: the port's, followed by the adapter's technology, `<root>.Adapters.<Name>Access.<Technology>`, such as `Documents.Adapters.DocumentAccess.Sql` and `Documents.Adapters.DocumentAccess.Files`. The port's name still comes first, so the adapters of a port are listed together. The technology is not named like a type or a namespace the adapter uses, such as `Random` or `System`: a namespace hides what has its name from the code inside it, so `Random.Shared` does not compile in a namespace ending in `Random`. A port that gets a second adapter moves its first one into a namespace of its own.

An adapter is a project of its own, named after its namespace, in a folder of the same name. It references its [port](ports.md)'s project and its technology's packages, and nothing else of the application, so a technology's packages are referenced by its adapter only: neither the use cases, which reference only ports, nor the other adapters can reach them. The composition root references the adapters it registers.

The adapters of a port share one test project, `<root>.Adapters.<Name>Access.Tests`, which runs the port's contract tests against each of them and against the fake.

One adapter

```
Documents.Adapters.DocumentAccess/              a project per adapter
	Documents.Adapters.DocumentAccess.csproj
	SqlDocumentStore.cs
Documents.Adapters.DocumentAccess.Tests/        the port's contract tests
	Documents.Adapters.DocumentAccess.Tests.csproj
	FakeDocumentStoreTests.cs
	SqlDocumentStoreTests.cs
```

Several adapters

```
Documents.Adapters.DocumentAccess.Files/        a project per adapter
	Documents.Adapters.DocumentAccess.Files.csproj
	FileDocumentStore.cs
Documents.Adapters.DocumentAccess.Sql/
	Documents.Adapters.DocumentAccess.Sql.csproj
	SqlDocumentStore.cs
Documents.Adapters.DocumentAccess.Tests/        the contract tests of all of them
	Documents.Adapters.DocumentAccess.Tests.csproj
	FakeDocumentStoreTests.cs
	FileDocumentStoreTests.cs
	SqlDocumentStoreTests.cs
```

