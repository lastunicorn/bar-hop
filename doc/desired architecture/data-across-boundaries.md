# Data across boundaries

A DTO (data transfer object) is plain data, without behavior, carried across a boundary: between the UI and a use case, or a use case and a port. Its type belongs to the side defining the contract: a use case's DTOs to the use case, in its module (a shape several use cases return, like a document's summary, in a module beside them), a port's to the port.

- **A use case's input is always its own DTO.** It is cheap, and keeps the caller from building, or even knowing, the domain's entities.
- **A port's DTOs are always its own**, as in [Ports](ports.md).
- **A use case's output is its own type, never an entity the caller could change or call rules on.** The aim is that the caller changes nothing but through a use case, and that the domain can change without breaking its callers. That takes a separate DTO, and the mapping to it, when:
  - the entity is mutable or has behavior (most classes; an ORM's entities, which also bring their lazy loading and change tracking);
  - the caller needs another shape: a read model (a list's rows, a page's plan, a report);
  - the output crosses a process boundary (an HTTP API, a message, a file), the DTO then being a published contract, with its versions.
- **Otherwise, own the name and defer the copy.** When the domain's data is immutable and the caller needs it as is, a DTO copying it field by field doubles every change (the entity, the DTO, the mapping, the UI) without removing the coupling, and a mapping is one more place to forget a field. The use case then exports its own type for it, an alias of the domain's read-only type (`type DocumentView = Readonly<Document>`), and the caller imports that type, never the domain's. The day they need to differ, the alias becomes a DTO with its mapping, in one place, and the callers don't change. (In C#, whose entities usually carry behavior, the previous case mostly applies.)
