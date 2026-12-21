# Use cases in C#: plain examples

The [examples of use cases](../use-cases.md#examples), written as plain classes, with no library, following [Use cases in C#](use-cases.plain.md).

## 1. The shape: input, output, method

A query in a client app, where the workspace is in memory.

```csharp
// Documents/UseCases/ListDocuments/DocumentOrder.cs

namespace Documents.UseCases.ListDocuments;

/// <summary>The order of the documents list.</summary>
public enum DocumentOrder
{
	/// <summary>By name.</summary>
	Name,

	/// <summary>By the time of the last change.</summary>
	Modified,
}
```

```csharp
// Documents/UseCases/ListDocuments/ListDocumentsInput.cs

namespace Documents.UseCases.ListDocuments;

/// <summary>The input of <see cref="ListDocumentsUseCase"/>.</summary>
public sealed record ListDocumentsInput(DocumentOrder SortBy);
```

```csharp
// Documents/UseCases/ListDocuments/DocumentRow.cs

namespace Documents.UseCases.ListDocuments;

/// <summary>One row of the documents list: a read model, shaped for the list.</summary>
public sealed record DocumentRow(DocumentId Id, string Name, DateTimeOffset ModifiedAt);
```

```csharp
// Documents/UseCases/ListDocuments/ListDocumentsUseCase.cs

namespace Documents.UseCases.ListDocuments;

/// <summary>Lists the documents of the workspace.</summary>
public sealed class ListDocumentsUseCase(Workspace workspace)
{
	/// <summary>Lists the documents in the order asked.</summary>
	public IReadOnlyList<DocumentRow> Execute(ListDocumentsInput input)
	{
		IEnumerable<Document> sorted = input.SortBy == DocumentOrder.Name
			? workspace.Documents.OrderBy(document => document.Name)
			: workspace.Documents.OrderBy(document => document.ModifiedAt);
		return sorted.Select(document => new DocumentRow(document.Id, document.Name, document.ModifiedAt)).ToList();
	}
}
```

The input and output are the use case's own records, and the name is the action, a verb and a noun, followed by `UseCase`. It needs no port: the state is already in memory, in the workspace it is given.

## 2. Ports: the same query, with the documents kept outside

The same query on a server, where the documents are kept in storage.

```csharp
// Documents/Ports/DocumentAccess/IDocumentStore.cs

namespace Documents.Ports.DocumentAccess;

/// <summary>A document as kept: plain data, not the domain's entity.</summary>
public sealed record StoredDocument(DocumentId Id, string Name, string Content, DateTimeOffset ModifiedAt);

/// <summary>Where the documents are kept.</summary>
public interface IDocumentStore
{
	/// <summary>Lists every document kept, in no particular order.</summary>
	Task<IReadOnlyList<StoredDocument>> ListAsync();
}
```

```csharp
// Documents/UseCases/ListDocuments/ListDocumentsUseCase.cs

/// <summary>Lists the documents kept.</summary>
public sealed class ListDocumentsUseCase(IDocumentStore documents)
{
	/// <summary>Lists the documents in the order asked.</summary>
	public async Task<IReadOnlyList<DocumentRow>> ExecuteAsync(ListDocumentsInput input)
	{
		IReadOnlyList<StoredDocument> stored = await documents.ListAsync(); // a port
		IEnumerable<StoredDocument> sorted = input.SortBy == DocumentOrder.Name
			? stored.OrderBy(document => document.Name)
			: stored.OrderBy(document => document.ModifiedAt);
		return sorted.Select(document => new DocumentRow(document.Id, document.Name, document.ModifiedAt)).ToList();
	}
}
```

Only the source of the data changes: the port comes in through the constructor, and the method becomes asynchronous. The input and output records stay the same.

## 3. Errors: a command whose outcome names its failures

The port gains `LoadAsync` and `SaveAsync`, and their failures; the time of the change comes from a clock port:

```csharp
// Documents/Ports/DocumentAccess/IDocumentStore.cs

/// <summary>Why a document could not be saved.</summary>
public enum SaveFailure
{
	/// <summary>The storage cannot be reached.</summary>
	Unavailable,

	/// <summary>The storage is full.</summary>
	Quota,
}

/// <summary>Where the documents are kept.</summary>
public interface IDocumentStore
{
	/// <summary>Lists every document kept, in no particular order.</summary>
	Task<IReadOnlyList<StoredDocument>> ListAsync();

	/// <summary>Loads a document.</summary>
	/// <returns>The document, or <c>null</c> when none has the id.</returns>
	Task<StoredDocument?> LoadAsync(DocumentId id);

	/// <summary>Saves a document, replacing the one with the same id.</summary>
	/// <returns><c>null</c> when saved; otherwise why it was not.</returns>
	Task<SaveFailure?> SaveAsync(StoredDocument document);
}
```

```csharp
// Shared/Ports/ClockAccess/IClock.cs

namespace Shared.Ports.ClockAccess;

/// <summary>The current time.</summary>
public interface IClock
{
	/// <summary>The current time.</summary>
	DateTimeOffset Now { get; }
}
```

The outcome is a closed record hierarchy: an abstract record whose constructor is private, so that only the records nested in it can derive from it. Beside each record, a static member of the outcome creates it: a method when the record carries data, a read-only field, one instance shared, when it does not.

```csharp
// Documents/UseCases/RenameDocument/RenameDocumentInput.cs

namespace Documents.UseCases.RenameDocument;

/// <summary>The input of <see cref="RenameDocumentUseCase"/>.</summary>
public sealed record RenameDocumentInput(DocumentId DocumentId, string NewName);
```

```csharp
// Documents/UseCases/RenameDocument/RenameDocumentResult.cs

namespace Documents.UseCases.RenameDocument;

/// <summary>The outcome of <see cref="RenameDocumentUseCase"/>: one of the records nested in it.</summary>
public abstract record RenameDocumentResult
{
	private RenameDocumentResult()
	{
	}

	/// <summary>The document was renamed.</summary>
	public sealed record SuccessResult : RenameDocumentResult;

	/// <summary>The <see cref="SuccessResult"/>, shared, as it carries no data.</summary>
	public static readonly RenameDocumentResult Success = new SuccessResult();

	/// <summary>No document has the id.</summary>
	public sealed record NotFoundResult : RenameDocumentResult;

	/// <summary>The <see cref="NotFoundResult"/>, shared, as it carries no data.</summary>
	public static readonly RenameDocumentResult NotFound = new NotFoundResult();

	/// <summary>The new name breaks the domain's rule.</summary>
	public sealed record InvalidNameResult(NameError Reason) : RenameDocumentResult;

	/// <summary>Creates an <see cref="InvalidNameResult"/>.</summary>
	public static RenameDocumentResult InvalidName(NameError reason)
	{
		return new InvalidNameResult(reason);
	}

	/// <summary>The renamed document could not be saved.</summary>
	public sealed record NotSavedResult(SaveFailure Reason) : RenameDocumentResult;

	/// <summary>Creates a <see cref="NotSavedResult"/>.</summary>
	public static RenameDocumentResult NotSaved(SaveFailure reason)
	{
		return new NotSavedResult(reason);
	}
}
```

```csharp
// Documents/UseCases/RenameDocument/RenameDocumentUseCase.cs

namespace Documents.UseCases.RenameDocument;

/// <summary>Renames a document.</summary>
public sealed class RenameDocumentUseCase(IDocumentStore documents, IClock clock)
{
	/// <summary>Renames the document, and saves it.</summary>
	public async Task<RenameDocumentResult> ExecuteAsync(RenameDocumentInput input)
	{
		StoredDocument? stored = await documents.LoadAsync(input.DocumentId);
		if (stored is null)
		{
			return RenameDocumentResult.NotFound;
		}

		Document document = DocumentMapping.FromStored(stored);
		if (document.Rename(input.NewName, clock.Now) is NameError nameError) // the domain
		{
			return RenameDocumentResult.InvalidName(nameError);
		}

		if (await documents.SaveAsync(DocumentMapping.ToStored(document)) is SaveFailure saveFailure)
		{
			return RenameDocumentResult.NotSaved(saveFailure);
		}

		return RenameDocumentResult.Success;
	}
}
```

Each failure comes from a different source: missing data (`NotFoundResult`), a rule of the domain (`InvalidNameResult`), the port (`NotSavedResult`). `DocumentMapping.FromStored` and `ToStored` are the pure mappings between the port's DTO and the entity.

The caller handles each outcome with a `switch`:

```csharp
switch (await renameDocument.ExecuteAsync(new RenameDocumentInput(id, newName)))
{
	case RenameDocumentResult.SuccessResult:
		CloseRenameDialog();
		break;
	case RenameDocumentResult.NotFoundResult:
		ShowDocumentGone();
		break;
	case RenameDocumentResult.InvalidNameResult invalidName:
		ShowNameError(invalidName.Reason);
		break;
	case RenameDocumentResult.NotSavedResult notSaved:
		ShowSaveError(notSaved.Reason);
		break;
	default:
		throw new UnreachableException();
}
```

The compiler does not know the hierarchy is closed, so it does not check that every outcome is handled: an outcome added later falls into the `default` at run time instead of failing the build, and only a test of the caller with that outcome catches it.
