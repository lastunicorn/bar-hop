# Ports in C#

Completes [Ports](../ports.md).

A port is in the namespace `<root>.Ports.<Name>Access`, named after the need: `Documents.Ports.DocumentAccess`, `Shared.Ports.ClockAccess`. `<root>` is the application's root namespace or, in an application split into [modules](../modules.md), the module's. A namespace holds one port, so the `using` directives of a use case list the ports it needs.

The namespace holds the port's interface and the DTOs it carries, which take whatever names are most useful: `Access` is the namespace's suffix, not theirs. The clock's interface is `IClock`, in `Shared.Ports.ClockAccess`.

A port is a project of its own, named after its namespace, in a folder of the same name. It references nothing of the application but the domain, when it carries the domain's simple values, the domain then being a project of its own too. So the compiler keeps the port self-contained, each project references only the ports it uses, and the port's [adapters](adapters.md), projects too, reference it without the rest of the application.

```
Documents.Ports.DocumentAccess/            a project per port
	Documents.Ports.DocumentAccess.csproj
	IDocumentStore.cs
```

