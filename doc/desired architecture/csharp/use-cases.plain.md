# Use cases in C#

A use case is a class (see [Use cases](../use-cases.md)):

- The ports, used during its execution, come in through its constructor
- Its input goes to its `Execute` method (`ExecuteAsync` when it waits for a port)
- The `Execute` method returns its outcome.

Examples: [plain examples](use-cases.plain-examples.md), plain classes with no library.

## Naming convention

A use case's `<name>` is the action, a verb and a noun in the domain's words (see [Use cases](../use-cases.md)): `ListDocuments`, `RenameDocument`. Its class is `<name>UseCase`, in the folder `UseCases/<name>/`, together with every type that belongs to it: its input, its outcome, its read models, the enums of its input. Each type is in its own file, named after it; the records of the outcome stay nested in its file, to reach its private constructor.

```
Documents/UseCases/
	DocumentSteps.cs                  a shared step, used by several use cases
	ListDocuments/
		ListDocumentsUseCase.cs
		ListDocumentsInput.cs
		DocumentOrder.cs
		DocumentRow.cs
	RenameDocument/
		RenameDocumentUseCase.cs
		RenameDocumentInput.cs
		RenameDocumentResult.cs
```

The folder is the namespace, `<root>.UseCases.<name>`: `<root>` is the application's root namespace or, in an application split into [modules](../modules.md), the module's. The `UseCase` suffix keeps the class from having its namespace's name, which C# would make the code refer to by its full name.

| Type or member                     | Name                                                                                                                                                                       | Examples                                                                                      |
| ---------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| The use case                       | `<name>UseCase`                                                                                                                                                            | `ListDocumentsUseCase`, `RenameDocumentUseCase`                                               |
| Its method                         | `Execute`, or `ExecuteAsync` when it waits for a port                                                                                                                      |                                                                                               |
| Its input                          | `<name>Input`                                                                                                                                                              | `ListDocumentsInput`, `RenameDocumentInput`                                                   |
| Its outcome, when it can fail      | `<name>Result`, a closed record hierarchy                                                                                                                                  | `RenameDocumentResult`                                                                        |
| The success, nested in the outcome | `SuccessResult`; it carries the output, if any                                                                                                                             | `SuccessResult`                                                                               |
| A failure, nested in the outcome   | What went wrong, in the application's words, followed by `Result`; it carries the domain's or the port's error as `Reason`                                                 | `NotFoundResult`, `InvalidNameResult(NameError Reason)`, `NotSavedResult(SaveFailure Reason)` |
| What creates a nested record       | A static member of the outcome, typed as the outcome and named like the record without `Result`: a method when the record carries data, a read-only field when it does not | `Success`, `NotFound`, `InvalidName(NameError reason)`                                        |
| A read model                       | What it shows, not the use case                                                                                                                                            | `DocumentRow`                                                                                 |
| The namespace                      | `<root>.UseCases.<name>`                                                                                                                                                   | `Documents.UseCases.RenameDocument`                                                           |

The use case creates its outcome through these members (`return RenameDocumentResult.InvalidName(nameError);`), and its caller matches the records (`case RenameDocumentResult.InvalidNameResult invalidName:`). The `Result` suffix leaves the plain name to the member, since C# does not let a type hold a nested type and a member of the same name.

A use case with no expected failure returns its output itself, with no `Result`: `ListDocumentsUseCase` returns `IReadOnlyList<DocumentRow>`.
