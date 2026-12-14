# Ports in C#

Completes [Ports](../ports.md).

A port is in the namespace `<root>.Ports.<Name>Access`, named after the need: `Documents.Ports.DocumentAccess`, `Shared.Ports.ClockAccess`. `<root>` is the application's root namespace or, in an application split into [modules](../modules.md), the module's. A namespace holds one port, so the `using` directives of a use case list the ports it needs.

The namespace holds the port's interface and the DTOs it carries, which take whatever names are most useful: `Access` is the namespace's suffix, not theirs. The clock's interface is `IClock`, in `Shared.Ports.ClockAccess`.

The namespace is a folder, `Ports/<Name>Access/`, and may be a project too:

- **A project per port**, named after its namespace. It references nothing of the application but the domain, when it carries the domain's simple values: the compiler keeps the port self-contained, and each project references only the ports it uses.
- **In a monolith**, the ports may stay in the application's project, each in its folder. An architecture test then keeps them self-contained ([Keeping the rules](keeping-the-rules.md)).

Separate project per port

```
Documents.Ports.DocumentAccess/            a project per port
	Documents.Ports.DocumentAccess.csproj
	IDocumentStore.cs
```

Monolith

```
Documents/                                 or a folder of the application's project
	Ports/
		DocumentAccess/
			IDocumentStore.cs
```

