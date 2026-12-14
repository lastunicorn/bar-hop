# Adapters in C#

Completes [Adapters](../adapters.md).

An adapter is in the namespace `<root>.Adapters.<Name>Access`, named after the port it implements, not after its technology. Its class takes whatever name is most useful, such as its technology's: `SqlDocumentStore` in `Documents.Adapters.DocumentAccess`, `SystemClock` in `Shared.Adapters.ClockAccess`.

```csharp
// Shared/Adapters/ClockAccess/SystemClock.cs

using Shared.Ports.ClockAccess;

namespace Shared.Adapters.ClockAccess;

/// <summary>The time of the system clock.</summary>
public sealed class SystemClock : IClock
{
	/// <inheritdoc/>
	public DateTimeOffset Now => DateTimeOffset.Now;
}
```

It is laid out like its [port](ports.md): the namespace is a folder, `Adapters/<Name>Access/`, and may be a project too:

- **A project per adapter**, named after its namespace. It alone references its technology's packages, beside its port, so the use cases, which reference only ports, cannot reach them.
- **In a monolith**, the adapters may stay in the application's project, each in its folder. An architecture test then checks that the technology's packages, like the rest of the outside world, are used from the adapters only ([Keeping the rules](keeping-the-rules.md)).

Separate project per port

```
Documents.Adapters.DocumentAccess/         a project per adapter
	Documents.Adapters.DocumentAccess.csproj
	SqlDocumentStore.cs
```

Monolith

```
Documents/                                 or a folder of the application's project
	Adapters/
		DocumentAccess/
			SqlDocumentStore.cs
```

