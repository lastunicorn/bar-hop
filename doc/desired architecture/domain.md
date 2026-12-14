# Domain

The domain holds the business's data and the rules on it: what the application would still know if it had no screen and no storage.

- **Entities** are things with an identity that lasts while their data changes (a document, an order, a customer).
- **Values** are data without identity, equal when their data is equal (a date, an amount of money, a paper size).
- **Rules** are the invariants an entity keeps (an order is never without lines), the calculations (the total with taxes) and the decisions (whether a reservation overlaps another). A rule spanning several entities is a domain function (a domain service) taking them all.

The domain is pure: the same input always gives the same output, and it reaches nothing outside its arguments. No I/O, no clock, no random numbers, no global state, no logging; what it needs from outside (today's date, a new id, the user's language) it takes as an argument, which the use case got through a port. That makes it the easiest part to test and the safest to change, which is why the rules belong there.

An entity cannot be built, nor changed, into a state its rules forbid: its constructor or factory checks or corrects its data, and it changes only through its own methods or functions.

Data and rules live together, in the way the language favors: a class with its methods (C#, Java), or a record type and the functions on it in one module (TypeScript, F#, Rust).

**Domain logic or application logic?** Ask whether the rule would still hold if the application were a command-line tool or a batch job instead of what it is. If it would, it is domain logic (a reservation cannot overlap another); if it is about how this application carries out an action (read the file, ask before overwriting, save, then notify), it is application logic, and belongs in a use case.

## Example

The document of the [use case examples](use-cases.md#examples):

- **An entity**, `Document`: its identity is its id, a value; its name, content and modification time change.
- **A rule on it**, _rename_: the new name is trimmed of its spaces, and rejected when empty or too long. A rejected name is a returned value, not an exception, which the use case passes on in its outcome.
- **Pure**: renaming also sets the modification time, which the domain takes as an argument instead of reading a clock; the use case reads it through a clock port. So the same document, name and time always give the same result, and its tests need no fake.

In code: [TypeScript](typescript/domain.md), [C#](csharp/domain.md).
